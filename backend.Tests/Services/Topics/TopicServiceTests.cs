using TechForum.Api.Data.Repositories;
using TechForum.Api.Dtos;
using TechForum.Api.Enums;
using TechForum.Api.Models;
using TechForum.Api.Services;
using TechForum.Api.Controllers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TechForum.Api.Tests.Fakes;
using Xunit;

namespace TechForum.Api.Tests.Services;

public sealed class TopicServiceTests
{
    [Fact]
    public async Task GetPublicPageAsync_MapsStableContractAndPagination()
    {
        var repository = new FakeTopicRepository
        {
            Page = new TopicPage([CreateTopic()], 11, new Dictionary<Guid, TopicDiscussionDto>
            {
                [TestIds.Id(10)] = new(3, true, DateTimeOffset.Parse("2026-10-01T10:00:00Z"), 2)
            })
        };
        var service = CreateService(repository);
        var query = new TopicQuery { Page = 2, PageSize = 5, Type = TopicType.Question };

        var result = await service.GetPublicPageAsync(query, CancellationToken.None);

        Assert.Equal(2, result.Page);
        Assert.Equal(5, result.PageSize);
        Assert.Equal(11, result.TotalItems);
        Assert.Equal(3, result.TotalPages);
        var item = Assert.Single(result.Items);
        Assert.Equal("question", item.Type);
        Assert.Equal("ASP.NET Core", item.Tags[0].Name);
        Assert.Equal("TypeScript", item.Tags[1].Name);
        Assert.Same(query, repository.LastQuery);
        Assert.Equal(3, item.Discussion?.AnswerCount);
        Assert.True(item.Discussion?.HasAcceptedAnswer);
        Assert.Equal(2, item.Discussion?.BookmarkCount);
    }

    [Theory]
    // số phút từ lúc xuất bản, điểm thật, điểm hiển thị, có bị ẩn không
    [InlineData(30, 9, 0, true)]
    [InlineData(119, 9, 0, true)]
    [InlineData(121, 9, 9, false)]
    [InlineData(600, -4, 0, false)]
    public async Task GetPublicPageAsync_HidesTheScoreOfANewPost(int minutesAgo, int score, int shown, bool hidden)
    {
        var topic = CreateTopic();
        topic.PublishedAtUtc = DateTimeOffset.UtcNow.AddMinutes(-minutesAgo);
        topic.Score = score;
        var service = CreateService(new FakeTopicRepository { Page = new TopicPage([topic], 1) });

        var item = Assert.Single((await service.GetPublicPageAsync(new TopicQuery(), CancellationToken.None)).Items);

        Assert.Equal(shown, item.Score);
        Assert.Equal(hidden, item.ScoreHidden);
    }

    [Fact]
    public async Task GetPublicByIdAsync_LeavesOutAVideoThatWaitsForReviewExceptForItsAuthor()
    {
        const string pendingUrl = "https://res.cloudinary.com/demo-cloud/video/upload/v1/techforum/videos/a.mp4";
        const string approvedUrl = "https://res.cloudinary.com/demo-cloud/video/upload/v1/techforum/videos/b.mp4";
        var topic = CreateTopic();
        topic.PublishedAtUtc = DateTimeOffset.UtcNow.AddHours(-3);
        topic.BodyHtml = $"<p>Lỗi</p><video controls=\"\" src=\"{pendingUrl}\"></video><video controls=\"\" src=\"{approvedUrl}\"></video>";
        var mediaRepository = new FakeMediaAssetRepository
        {
            Items =
            [
                new MediaAsset { UploaderId = "member-a", RelativePath = "a", PublicUrl = pendingUrl, ContentType = "video/mp4",
                    TopicId = topic.Id, ReviewStatus = TechForum.Api.Enums.MediaReviewStatus.Pending },
                new MediaAsset { UploaderId = "member-a", RelativePath = "b", PublicUrl = approvedUrl, ContentType = "video/mp4",
                    TopicId = topic.Id, ReviewStatus = TechForum.Api.Enums.MediaReviewStatus.Approved },
            ]
        };
        var service = CreateService(new FakeTopicRepository { Page = new TopicPage([topic], 1) }, mediaRepository);

        var reader = await service.GetPublicByIdAsync(topic.Id, CancellationToken.None, "someone-else");
        var author = await service.GetPublicByIdAsync(topic.Id, CancellationToken.None, topic.AuthorId);

        Assert.Equal(1, reader!.PendingMediaCount);
        Assert.Equal($"<p>Lỗi</p><video controls=\"\" src=\"{approvedUrl}\"></video>", reader.BodyHtml);
        Assert.Contains(pendingUrl, author!.BodyHtml);
        // Bản lưu trong DB không đổi.
        Assert.Contains(pendingUrl, topic.BodyHtml);
    }

    [Fact]
    public async Task GetPublicByIdAsync_APostWaitingForItsVideo_OpensOnlyForItsAuthor()
    {
        var topic = CreateTopic();
        topic.Status = TopicStatus.AwaitingReview;
        topic.PublishedAtUtc = null;
        var service = CreateService(new FakeTopicRepository { Page = new TopicPage([topic], 1) });

        var guest = await service.GetPublicByIdAsync(topic.Id, CancellationToken.None);
        var other = await service.GetPublicByIdAsync(topic.Id, CancellationToken.None, "someone-else");
        var author = await service.GetPublicByIdAsync(topic.Id, CancellationToken.None, topic.AuthorId);

        Assert.Null(guest);
        Assert.Null(other);
        Assert.True(author!.IsAwaitingReview);
        Assert.Equal(topic.CreatedAtUtc, author.PublishedAtUtc);
    }

    [Theory]
    [InlineData(TechForum.Api.Enums.MediaReviewStatus.Pending, TopicStatus.AwaitingReview)]
    [InlineData(TechForum.Api.Enums.MediaReviewStatus.Approved, TopicStatus.Published)]
    public async Task CreateAsync_WithAVideo_WaitsForItsReviewBeforeGoingPublic(
        TechForum.Api.Enums.MediaReviewStatus videoStatus, TopicStatus expected)
    {
        var mediaId = Guid.NewGuid();
        var media = new MediaAsset
        {
            Id = mediaId,
            UploaderId = "member-a",
            RelativePath = $"videos/{mediaId:N}.mp4",
            PublicUrl = $"/media/videos/{mediaId:N}.mp4",
            ContentType = "video/mp4",
            Length = 100,
            CreatedAtUtc = DateTimeOffset.UtcNow,
            ReviewStatus = videoStatus
        };
        var repository = new FakeTopicRepository
        {
            Category = new Category { Id = TestIds.Id(2), Name = "Web & Mobile", Slug = "web-mobile" }
        };
        var queue = new FakeMediaReviewQueue();
        var service = CreateService(repository, new FakeMediaAssetRepository { Items = [media] }, reviewQueue: queue);
        var request = new CreateTopicRequest(
            "Lỗi build Docker trên Windows",
            "Tóm tắt hợp lệ có nhiều hơn hai mươi ký tự.",
            $"<p>Video lỗi:</p><video controls src=\"{media.PublicUrl}\"></video>",
            "question",
            TestIds.Id(2),
            [],
            [mediaId],
            true);

        var result = await service.CreateAsync("member-a", request, CancellationToken.None);

        Assert.True(result.Succeeded);
        Assert.Equal(expected, repository.AddedTopic!.Status);
        Assert.Equal(expected == TopicStatus.Published, repository.AddedTopic.PublishedAtUtc is not null);
        Assert.Equal(expected == TopicStatus.Published ? "published" : "pending", result.Value!.Status);
        // Video chờ duyệt được đưa cho máy quét ngay khi bài được bấm đăng.
        Assert.Equal(expected == TopicStatus.AwaitingReview ? [mediaId] : [], queue.Queued);
    }

    [Fact]
    public async Task GetPublicByIdAsync_HidesTheScoreOfANewPostAndShowsItLater()
    {
        var topic = CreateTopic();
        topic.Score = 6;
        topic.PublishedAtUtc = DateTimeOffset.UtcNow.AddMinutes(-45);
        var service = CreateService(new FakeTopicRepository { Page = new TopicPage([topic], 1) });
        var fresh = await service.GetPublicByIdAsync(topic.Id, CancellationToken.None);

        topic.PublishedAtUtc = DateTimeOffset.UtcNow.AddHours(-3);
        var older = await service.GetPublicByIdAsync(topic.Id, CancellationToken.None);

        Assert.Equal((0, true), (fresh!.Score, fresh.ScoreHidden));
        Assert.Equal((6, false), (older!.Score, older.ScoreHidden));
    }

    [Fact]
    public async Task GetPublicPageAsync_WhenEmpty_ReturnsZeroTotalPages()
    {
        var repository = new FakeTopicRepository();
        var service = CreateService(repository);

        var result = await service.GetPublicPageAsync(new TopicQuery(), CancellationToken.None);

        Assert.Empty(result.Items);
        Assert.Equal(0, result.TotalItems);
        Assert.Equal(0, result.TotalPages);
    }

    [Fact]
    public async Task GetFollowingPageAsync_UsesFollowerIdentityAndPreservesFiltersAndDiscussion()
    {
        var repository = new FakeTopicRepository
        {
            Page = new TopicPage([CreateTopic()], 12, new Dictionary<Guid, TopicDiscussionDto>
            {
                [TestIds.Id(10)] = new(3, true, null, 2)
            })
        };
        var query = new TopicQuery { Page = 2, PageSize = 5, CategoryId = TestIds.Id(1), TagId = TestIds.Id(2), Keyword = "kiểm thử", Sort = "weekly" };

        var result = await CreateService(repository).GetFollowingPageAsync("member-b", query, default);

        Assert.Equal("member-b", repository.LastFollowerId);
        Assert.Same(query, repository.LastQuery);
        Assert.Equal(3, result.TotalPages);
        Assert.Equal(2, result.Page);
        Assert.Equal(2, Assert.Single(result.Items).Discussion?.BookmarkCount);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    public async Task GetFollowingPageAsync_RejectsMissingIdentityBeforeRepository(string followerId)
    {
        var repository = new FakeTopicRepository();
        await Assert.ThrowsAsync<ArgumentException>(() =>
            CreateService(repository).GetFollowingPageAsync(followerId, new TopicQuery(), default));
        Assert.Null(repository.LastFollowerId);
    }

    [Fact]
    public async Task FollowingController_WithNoIdentity_Returns401WithoutQuerying()
    {
        var repository = new FakeTopicRepository();
        var controller = CreateController(repository);

        var response = await controller.GetFollowing(new TopicQuery(), default);

        Assert.IsType<UnauthorizedResult>(response.Result);
        Assert.Null(repository.LastFollowerId);
    }

    [Fact]
    public async Task FollowingController_UsesTheServerIdentity()
    {
        var repository = new FakeTopicRepository();
        var controller = CreateController(repository, "signed-in-member");

        var valid = await controller.GetFollowing(new TopicQuery { Sort = "weekly" }, default);

        Assert.IsType<OkObjectResult>(valid.Result);
        Assert.Equal("signed-in-member", repository.LastFollowerId);
    }

    // [ApiController] kiểm tra TopicQuery trước khi vào action; ở đây gọi chính bộ kiểm tra đó.
    [Theory]
    [InlineData("popular", false)]
    [InlineData("weekly", true)]
    [InlineData("WEEKLY", true)]
    [InlineData("discussion", true)]
    public void TopicQuery_ChecksTheSort(string sort, bool valid)
    {
        Assert.Equal(valid, IsValid(new TopicQuery { Sort = sort }));
    }

    [Fact]
    public void TopicQuery_ChecksThePageAndTheFilters()
    {
        Assert.True(IsValid(new TopicQuery()));
        Assert.Equal(10, new TopicQuery().PageSize);
        Assert.False(IsValid(new TopicQuery { PageSize = 51 }));
        Assert.False(IsValid(new TopicQuery { Page = 0 }));
        Assert.False(IsValid(new TopicQuery { CategoryId = Guid.Empty }));
        Assert.False(IsValid(new TopicQuery { Type = TopicType.Article, QuestionStatus = "solved" }));
        Assert.False(IsValid(new TopicQuery { Range = "year" }));
    }

    private static bool IsValid(object query)
    {
        var results = new List<System.ComponentModel.DataAnnotations.ValidationResult>();
        return System.ComponentModel.DataAnnotations.Validator.TryValidateObject(
            query, new System.ComponentModel.DataAnnotations.ValidationContext(query), results, validateAllProperties: true);
    }

    private static TopicsController CreateController(FakeTopicRepository repository, string? userId = null)
    {
        var claims = userId is null ? Array.Empty<Claim>() : [new Claim(ClaimTypes.NameIdentifier, userId)];
        return new TopicsController(CreateService(repository))
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext
                {
                    User = new ClaimsPrincipal(new ClaimsIdentity(claims, userId is null ? null : "test"))
                }
            }
        };
    }

    [Fact]
    public async Task GetOwnedPageAsync_ReturnsDraftAndModerationStateForRequestedAuthor()
    {
        var topic = CreateTopic();
        topic.Status = TopicStatus.Draft;
        topic.PublishedAtUtc = null;
        topic.IsHiddenByModerator = true;
        var repository = new FakeTopicRepository
        {
            OwnedPage = new TopicPage([topic], 1)
        };
        var service = CreateService(repository);

        var result = await service.GetOwnedPageAsync(
            "member-a",
            new TopicQuery(),
            CancellationToken.None);

        var item = Assert.Single(result.Items);
        Assert.Equal("draft", item.Status);
        Assert.True(item.IsHiddenByModerator);
        Assert.Null(item.PublishedAtUtc);
        Assert.Equal("member-a", repository.LastOwnedAuthorId);
    }

    [Fact]
    public async Task CreateAsync_WithValidRequest_SanitizesAndBuildsOwnedContract()
    {
        var repository = new FakeTopicRepository
        {
            Category = new Category { Id = TestIds.Id(2), Name = "Web & Mobile", Slug = "web-mobile" },
            Tags = [new Tag { Id = TestIds.Id(4), Name = "TypeScript", Slug = "typescript", IsActive = true }]
        };
        var service = CreateService(repository);
        var request = new CreateTopicRequest(
            "Bắt đầu TypeScript an toàn",
            "Tóm tắt hợp lệ có nhiều hơn hai mươi ký tự.",
            "<p onclick=\"alert(1)\">Nội dung hữu ích</p><script>alert(1)</script>",
            "article",
            TestIds.Id(2),
            [TestIds.Id(4)],
            [],
            true);

        var result = await service.CreateAsync("member-a", request, CancellationToken.None);

        Assert.True(result.Succeeded);
        Assert.NotNull(result.Value);
        Assert.Equal(TestIds.Id(99), result.Value.Id);
        Assert.Equal("published", result.Value.Status);
        Assert.Equal("bat-dau-typescript-an-toan", result.Value.Slug);
        Assert.DoesNotContain("onclick", result.Value.BodyHtml, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("<script", result.Value.BodyHtml, StringComparison.OrdinalIgnoreCase);
        Assert.Equal("member-a", repository.AddedTopic?.AuthorId);
    }

    [Fact]
    public async Task CreateAsync_WithUnknownCategory_ReturnsFieldErrorWithoutSaving()
    {
        var repository = new FakeTopicRepository();
        var service = CreateService(repository);
        var request = new CreateTopicRequest(
            "Tiêu đề đủ độ dài",
            "Tóm tắt hợp lệ có nhiều hơn hai mươi ký tự.",
            "<p>Nội dung hợp lệ.</p>",
            "question",
            TestIds.Id(999),
            [],
            [],
            false);

        var result = await service.CreateAsync("member-a", request, CancellationToken.None);

        Assert.False(result.Succeeded);
        Assert.Contains("categoryId", new[] { result.Field });
        Assert.Null(repository.AddedTopic);
    }

    private static Topic CreateTopic()
    {
        var aspNet = new Tag { Id = TestIds.Id(1), Name = "ASP.NET Core", Slug = "aspnet-core" };
        var typeScript = new Tag { Id = TestIds.Id(2), Name = "TypeScript", Slug = "typescript" };
        return new Topic
        {
            Id = TestIds.Id(10),
            Title = "Câu hỏi kiểm thử",
            Slug = "cau-hoi-kiem-thu",
            Summary = "Tóm tắt",
            BodyHtml = "<p>Nội dung</p>",
            Type = TopicType.Question,
            Status = TopicStatus.Published,
            CategoryId = TestIds.Id(1),
            Category = new Category { Id = TestIds.Id(1), Name = "Lập trình", Slug = "lap-trinh" },
            AuthorId = "member-a",
            Author = new ApplicationUser
            {
                Id = "member-a",
                DisplayName = "Thành viên A",
                UserName = "member.a@techforum.local",
                CreatedAtUtc = DateTimeOffset.UtcNow
            },
            CreatedAtUtc = DateTimeOffset.UtcNow,
            PublishedAtUtc = DateTimeOffset.UtcNow,
            TopicTags =
            [
                new TopicTag { TagId = typeScript.Id, Tag = typeScript },
                new TopicTag { TagId = aspNet.Id, Tag = aspNet }
            ]
        };
    }

    [Fact]
    public async Task CreateAsync_WithOwnedMedia_AttachesMatchingAsset()
    {
        var mediaId = Guid.NewGuid();
        var media = new MediaAsset
        {
            Id = mediaId,
            UploaderId = "member-a",
            RelativePath = $"images/{mediaId:N}.png",
            PublicUrl = $"/media/images/{mediaId:N}.png",
            ContentType = "image/png",
            Length = 100,
            CreatedAtUtc = DateTimeOffset.UtcNow
        };
        var repository = new FakeTopicRepository
        {
            Category = new Category { Id = TestIds.Id(2), Name = "Web & Mobile", Slug = "web-mobile" }
        };
        var mediaRepository = new FakeMediaAssetRepository { Items = [media] };
        var service = CreateService(repository, mediaRepository);
        var request = new CreateTopicRequest(
            "Bài viết có ảnh hợp lệ",
            "Tóm tắt hợp lệ có nhiều hơn hai mươi ký tự.",
            $"<p>Nội dung có ảnh.</p><img src=\"{media.PublicUrl}\" alt=\"Ảnh\">",
            "article",
            TestIds.Id(2),
            [],
            [mediaId],
            false);

        var result = await service.CreateAsync("member-a", request, CancellationToken.None);

        Assert.True(result.Succeeded);
        Assert.Same(media, Assert.Single(repository.AddedTopic!.MediaAssets));
        Assert.Contains(media.PublicUrl, result.Value!.BodyHtml);
    }

    [Fact]
    public async Task CreateAsync_WithAPicture_UsesTheFirstPictureAsTheCover()
    {
        var mediaId = Guid.NewGuid();
        var media = new MediaAsset
        {
            Id = mediaId,
            UploaderId = "member-a",
            RelativePath = $"images/{mediaId:N}.png",
            PublicUrl = $"/media/images/{mediaId:N}.png",
            ContentType = "image/png",
            Length = 100,
            CreatedAtUtc = DateTimeOffset.UtcNow
        };
        var repository = new FakeTopicRepository
        {
            Category = new Category { Id = TestIds.Id(2), Name = "Web & Mobile", Slug = "web-mobile" }
        };
        var service = CreateService(repository, new FakeMediaAssetRepository { Items = [media] });
        var request = new CreateTopicRequest(
            "Bài viết có ảnh bìa",
            "Tóm tắt hợp lệ có nhiều hơn hai mươi ký tự.",
            $"<p>Nội dung.</p><img src=\"{media.PublicUrl}\" alt=\"Ảnh\">",
            "article",
            TestIds.Id(2),
            [],
            [mediaId],
            true);

        var result = await service.CreateAsync("member-a", request, CancellationToken.None);

        Assert.True(result.Succeeded);
        Assert.Equal(media.PublicUrl, repository.AddedTopic!.CoverImageUrl);
    }

    [Fact]
    public async Task CreateAsync_WithoutAPicture_HasNoCover()
    {
        var repository = new FakeTopicRepository
        {
            Category = new Category { Id = TestIds.Id(2), Name = "Web & Mobile", Slug = "web-mobile" }
        };
        var request = new CreateTopicRequest(
            "Bài viết không có ảnh",
            "Tóm tắt hợp lệ có nhiều hơn hai mươi ký tự.",
            "<p>Chỉ có chữ.</p>",
            "article",
            TestIds.Id(2),
            [],
            [],
            true);

        var result = await CreateService(repository).CreateAsync("member-a", request, CancellationToken.None);

        Assert.True(result.Succeeded);
        Assert.Null(repository.AddedTopic!.CoverImageUrl);
    }

    [Fact]
    public async Task UpdateAsync_RemovingThePictureClearsTheCover()
    {
        var existing = CreateTopic();
        existing.CoverImageUrl = "/media/images/0123456789abcdef0123456789abcdef.png";
        var repository = new FakeTopicRepository { OwnedTopic = existing, Category = existing.Category };
        var request = new UpdateTopicRequest(
            "Tiêu đề đã được cập nhật",
            "Tóm tắt mới hợp lệ có nhiều hơn hai mươi ký tự.",
            "<p>Nội dung không còn ảnh.</p>",
            "article",
            existing.CategoryId,
            [],
            [],
            true);

        var result = await CreateService(repository).UpdateAsync(existing.Id, "member-a", request, CancellationToken.None);

        Assert.True(result!.Succeeded);
        Assert.Null(existing.CoverImageUrl);
    }

    [Fact]
    public async Task CreateAsync_WithMediaFromDifferentOwner_ReturnsFieldError()
    {
        var mediaId = Guid.NewGuid();
        var repository = new FakeTopicRepository
        {
            Category = new Category { Id = TestIds.Id(2), Name = "Web & Mobile", Slug = "web-mobile" }
        };
        var service = CreateService(repository, new FakeMediaAssetRepository());
        var request = new CreateTopicRequest(
            "Bài viết dùng ảnh không hợp lệ",
            "Tóm tắt hợp lệ có nhiều hơn hai mươi ký tự.",
            $"<p>Nội dung.</p><img src=\"/media/images/{mediaId:N}.png\">",
            "article",
            TestIds.Id(2),
            [],
            [mediaId],
            false);

        var result = await service.CreateAsync("member-a", request, CancellationToken.None);

        Assert.False(result.Succeeded);
        Assert.Contains("mediaIds", new[] { result.Field });
        Assert.Null(repository.AddedTopic);
    }

    [Fact]
    public async Task UpdateAsync_WithOwnedTopic_UpdatesContentAndKeepsStableSlug()
    {
        var existing = CreateTopic();
        var repository = new FakeTopicRepository
        {
            OwnedTopic = existing,
            Category = existing.Category
        };
        var service = CreateService(repository);
        var request = new UpdateTopicRequest(
            "Tiêu đề đã được cập nhật",
            "Tóm tắt mới hợp lệ có nhiều hơn hai mươi ký tự.",
            "<p>Nội dung sau khi chỉnh sửa.</p>",
            "article",
            existing.CategoryId,
            [],
            [],
            false);

        var result = await service.UpdateAsync(existing.Id, "member-a", request, CancellationToken.None);

        Assert.NotNull(result);
        Assert.True(result.Succeeded);
        Assert.Equal("Tiêu đề đã được cập nhật", existing.Title);
        Assert.Equal("cau-hoi-kiem-thu", existing.Slug);
        Assert.Equal(TopicStatus.Draft, existing.Status);
        Assert.Null(existing.PublishedAtUtc);
        Assert.True(repository.SavedChanges);
    }

    [Fact]
    public async Task SoftDeleteAsync_LetsGoOfTheMediaSoTheCleanupDeletesTheFiles()
    {
        var topic = CreateTopic();
        topic.MediaAssets.Add(new MediaAsset
        {
            Id = TestIds.Id(70), UploaderId = topic.AuthorId, RelativePath = "techforum/images/a", PublicUrl = "https://res.cloudinary.com/demo/image/upload/a.png",
            ContentType = "image/png", TopicId = topic.Id
        });
        var repository = new FakeTopicRepository { OwnedTopic = topic };

        var result = await CreateService(repository).SoftDeleteAsync(topic.Id, topic.AuthorId, CancellationToken.None);

        Assert.True(result.Succeeded);
        Assert.True(topic.IsDeleted);
        Assert.Empty(topic.MediaAssets);
        Assert.True(repository.SavedChanges);
    }

    [Fact]
    public async Task SoftDeleteAsync_WithDifferentOwner_DoesNotDeleteTopic()
    {
        var repository = new FakeTopicRepository { OwnedTopic = CreateTopic() };
        var service = CreateService(repository);

        var result = await service.SoftDeleteAsync(TestIds.Id(10), "member-b", CancellationToken.None);

        Assert.Equal(ErrorType.NotFound, result.Error);
        Assert.False(repository.OwnedTopic.IsDeleted);
        Assert.False(repository.SavedChanges);
    }

    [Theory]
    [InlineData("article", null)]
    [InlineData("question", true)]
    public async Task UpdateAsync_KeepsAcceptedAnswerOnlyForQuestions(string type, bool keepsAnswer)
    {
        var existing = CreateTopic();
        existing.AcceptedAnswerId = TestIds.Id(42);
        var repository = new FakeTopicRepository { OwnedTopic = existing, Category = existing.Category };
        var request = new UpdateTopicRequest(
            "Tiêu đề kiểm tra loại nội dung",
            "Tóm tắt hợp lệ cho kiểm thử chuyển loại nội dung.",
            "<p>Nội dung kiểm tra.</p>", type, existing.CategoryId, [], [], true);

        var result = await CreateService(repository).UpdateAsync(existing.Id, existing.AuthorId, request, CancellationToken.None);

        Assert.True(result?.Succeeded);
        Assert.Equal(keepsAnswer ? TestIds.Id(42) : (Guid?)null, existing.AcceptedAnswerId);
    }

    [Fact]
    public async Task CreateAsync_WhenThePostingLimitIsUsed_RefusesWithTheWaitAndSavesNothing()
    {
        var repository = new FakeTopicRepository
        {
            Category = new Category { Id = TestIds.Id(1), Name = "Lập trình", Slug = "lap-trinh" }
        };
        var service = CreateService(repository, postingRateLimiter: new RefusingPostingRateLimiter(TimeSpan.FromSeconds(25)));

        var result = await service.CreateAsync("member-a", CreateRequest(), CancellationToken.None);

        Assert.True((result.Error == ErrorType.TooManyRequests));
        Assert.Equal(25, result.RetryAfterSeconds);
        Assert.Null(repository.AddedTopic);
    }

    [Fact]
    public async Task CreateAsync_WhenTheDailyLimitIsUsed_RefusesBeforeUsingTheThirtySecondLimit()
    {
        var repository = new FakeTopicRepository
        {
            Category = new Category { Id = TestIds.Id(1), Name = "Lập trình", Slug = "lap-trinh" }
        };
        var limiter = new RefusingPostingRateLimiter(TimeSpan.FromSeconds(25));
        var limits = new FakeContentLimitService
        {
            PublishRefusal = new LimitRefusal("Bạn đã đăng đủ số bài trong ngày", "Tài khoản mới được tối đa 5 bài trong 24 giờ.", 7200)
        };

        var result = await CreateService(repository, postingRateLimiter: limiter, contentLimits: limits)
            .CreateAsync("member-a", CreateRequest(), CancellationToken.None);

        Assert.Equal(ErrorType.TooManyRequests, result.Error);
        Assert.Equal(7200, result.RetryAfterSeconds);
        Assert.Equal(0, limiter.Calls);
        Assert.Null(repository.AddedTopic);
    }

    [Fact]
    public async Task CreateAsync_WithMoreMediaThanANewMemberMayUse_ReturnsAFieldError()
    {
        var repository = new FakeTopicRepository
        {
            Category = new Category { Id = TestIds.Id(1), Name = "Lập trình", Slug = "lap-trinh" }
        };
        var limits = new FakeContentLimitService { MediaPerTopicRefusal = "Tài khoản mới được chèn tối đa 5 ảnh hoặc video trong một bài." };

        var result = await CreateService(repository, contentLimits: limits).CreateAsync("member-a", CreateRequest(), CancellationToken.None);

        Assert.Equal(ErrorType.Validation, result.Error);
        Assert.Equal("mediaIds", result.Field);
        Assert.Null(repository.AddedTopic);
    }

    [Fact]
    public async Task CreateAsync_SavingADraft_DoesNotUseThePostingLimit()
    {
        var repository = new FakeTopicRepository
        {
            Category = new Category { Id = TestIds.Id(1), Name = "Lập trình", Slug = "lap-trinh" }
        };
        var limiter = new RefusingPostingRateLimiter(TimeSpan.FromSeconds(25));
        var draft = CreateRequest() with { Publish = false };

        var result = await CreateService(repository, postingRateLimiter: limiter).CreateAsync("member-a", draft, CancellationToken.None);

        Assert.True(result.Succeeded);
        Assert.Equal(0, limiter.Calls);
    }

    [Fact]
    public async Task CreateAsync_WhenAnotherRequestTookTheSlugFirst_UsesTheNextFreeNumber()
    {
        var repository = new FakeTopicRepository
        {
            Category = new Category { Id = TestIds.Id(1), Name = "Lập trình", Slug = "lap-trinh" },
            SlugConflicts = 1
        };

        var result = await CreateService(repository).CreateAsync("member-a", CreateRequest(), CancellationToken.None);

        Assert.True(result.Succeeded);
        Assert.Equal(2, repository.TriedSlugs.Count);
        Assert.EndsWith("-2", result.Value!.Slug);
        Assert.Equal(repository.TriedSlugs[^1], result.Value.Slug);
    }

    [Fact]
    public async Task CreateAsync_WhenTheNextNumberIsTakenToo_AddsARandomPartAndStillSucceeds()
    {
        var repository = new FakeTopicRepository
        {
            Category = new Category { Id = TestIds.Id(1), Name = "Lập trình", Slug = "lap-trinh" },
            SlugConflicts = 2
        };

        var result = await CreateService(repository).CreateAsync("member-a", CreateRequest(), CancellationToken.None);

        Assert.True(result.Succeeded);
        Assert.Equal(3, repository.TriedSlugs.Count);
        Assert.Equal(3, repository.TriedSlugs.Distinct().Count());
        Assert.Matches("^tieu-de-kiem-tra-duong-dan-trung-[0-9a-f]{6}$", result.Value!.Slug);
        Assert.Equal(repository.TriedSlugs[^1], result.Value.Slug);
    }

    [Fact]
    public async Task CreateAsync_WhenSlugKeepsConflicting_ReturnsAFieldErrorInsteadOfFailing()
    {
        var repository = new FakeTopicRepository
        {
            Category = new Category { Id = TestIds.Id(1), Name = "Lập trình", Slug = "lap-trinh" },
            SlugConflicts = 100
        };

        var result = await CreateService(repository).CreateAsync("member-a", CreateRequest(), CancellationToken.None);

        Assert.False(result.Succeeded);
        Assert.False((result.Error == ErrorType.Conflict));
        Assert.Contains("title", new[] { result.Field });
        Assert.Equal(5, repository.TriedSlugs.Count);
        Assert.Null(repository.AddedTopic);
    }

    [Fact]
    public async Task CreateAsync_WhenSlugIsFree_SavesOnce()
    {
        var repository = new FakeTopicRepository
        {
            Category = new Category { Id = TestIds.Id(1), Name = "Lập trình", Slug = "lap-trinh" }
        };

        var result = await CreateService(repository).CreateAsync("member-a", CreateRequest(), CancellationToken.None);

        Assert.True(result.Succeeded);
        Assert.Single(repository.TriedSlugs);
    }

    [Fact]
    public async Task UpdateAsync_WhenPublishedTopicHasPublicAnswers_RefusesToMakeItADraft()
    {
        var existing = CreateTopic();
        existing.Status = TopicStatus.Published;
        var repository = new FakeTopicRepository { OwnedTopic = existing, Category = existing.Category, HasPublicAnswers = true };

        var result = await CreateService(repository).UpdateAsync(
            existing.Id, existing.AuthorId, CreateUpdateRequest(existing, publish: false), CancellationToken.None);

        Assert.NotNull(result);
        Assert.True((result.Error == ErrorType.Conflict));
        Assert.False(result.Succeeded);
        Assert.Equal(TopicStatus.Published, existing.Status);
        Assert.False(repository.SavedChanges);
    }

    [Fact]
    public async Task UpdateAsync_WhenPublishedTopicHasNoAnswers_AllowsMakingItADraft()
    {
        var existing = CreateTopic();
        existing.Status = TopicStatus.Published;
        var repository = new FakeTopicRepository { OwnedTopic = existing, Category = existing.Category, HasPublicAnswers = false };

        var result = await CreateService(repository).UpdateAsync(
            existing.Id, existing.AuthorId, CreateUpdateRequest(existing, publish: false), CancellationToken.None);

        Assert.True(result?.Succeeded);
        Assert.Equal(TopicStatus.Draft, existing.Status);
        Assert.True(repository.SavedChanges);
    }

    [Fact]
    public async Task UpdateAsync_WhenPublishedTopicWithAnswersStaysPublished_Succeeds()
    {
        var existing = CreateTopic();
        existing.Status = TopicStatus.Published;
        var repository = new FakeTopicRepository { OwnedTopic = existing, Category = existing.Category, HasPublicAnswers = true };

        var result = await CreateService(repository).UpdateAsync(
            existing.Id, existing.AuthorId, CreateUpdateRequest(existing, publish: true), CancellationToken.None);

        Assert.True(result?.Succeeded);
        Assert.Equal(TopicStatus.Published, existing.Status);
    }

    [Fact]
    public async Task UpdateAsync_WhenDraftHasNoPublicAnswers_CanBeSavedAgainAsDraft()
    {
        var existing = CreateTopic();
        existing.Status = TopicStatus.Draft;
        var repository = new FakeTopicRepository { OwnedTopic = existing, Category = existing.Category, HasPublicAnswers = true };

        var result = await CreateService(repository).UpdateAsync(
            existing.Id, existing.AuthorId, CreateUpdateRequest(existing, publish: false), CancellationToken.None);

        Assert.True(result?.Succeeded);
    }

    [Fact]
    public async Task SoftDeleteAsync_WithPublicAnswers_ReturnsConflictWithoutDeleting()
    {
        var repository = new FakeTopicRepository
        {
            OwnedTopic = CreateTopic(),
            HasPublicAnswers = true
        };
        var service = CreateService(repository);

        var result = await service.SoftDeleteAsync(TestIds.Id(10), "member-a", CancellationToken.None);

        Assert.Equal(ErrorType.Conflict, result.Error);
        Assert.False(repository.OwnedTopic.IsDeleted);
        Assert.False(repository.SavedChanges);
    }

    [Fact]
    public async Task SoftDeleteAsync_WithoutPublicAnswers_SoftDeletesTopic()
    {
        var repository = new FakeTopicRepository { OwnedTopic = CreateTopic() };
        var service = CreateService(repository);

        var result = await service.SoftDeleteAsync(TestIds.Id(10), "member-a", CancellationToken.None);

        Assert.True(result.Succeeded);
        Assert.True(repository.OwnedTopic.IsDeleted);
        Assert.True(repository.SavedChanges);
    }

    [Fact]
    public async Task CreateAsync_RemovesTheAutomaticDraftOfANewTopic()
    {
        var repository = new FakeTopicRepository
        {
            Category = new Category { Id = TestIds.Id(2), Name = "Web & Mobile", Slug = "web-mobile" },
            Tags = []
        };
        var drafts = new FakeDraftRepository();
        drafts.Drafts.Add(new Draft { Id = Guid.NewGuid(), UserId = "member-a", TopicId = null, Title = "Viết dở", Summary = "", BodyHtml = "<p>x</p>" });
        var request = new CreateTopicRequest(
            "Tiêu đề đủ dài để xuất bản", "Tóm tắt hợp lệ có nhiều hơn hai mươi ký tự.", "<p>Nội dung</p>", "article", TestIds.Id(2), [], [], true);

        var result = await CreateService(repository, draftRepository: drafts).CreateAsync("member-a", request, CancellationToken.None);

        Assert.True(result.Succeeded);
        Assert.Equal([("member-a", (Guid?)null)], drafts.DeletedTargets);
        Assert.Empty(drafts.Drafts);
    }

    [Fact]
    public async Task CreateAsync_WhenTheFormIsInvalid_KeepsTheAutomaticDraft()
    {
        var repository = new FakeTopicRepository { Category = null };
        var drafts = new FakeDraftRepository();
        drafts.Drafts.Add(new Draft { Id = Guid.NewGuid(), UserId = "member-a", TopicId = null, Title = "Viết dở", Summary = "", BodyHtml = "<p>x</p>" });
        var request = new CreateTopicRequest("Ngắn", "Ngắn", "<p>x</p>", "article", TestIds.Id(2), [], [], true);

        var result = await CreateService(repository, draftRepository: drafts).CreateAsync("member-a", request, CancellationToken.None);

        Assert.False(result.Succeeded);
        Assert.Empty(drafts.DeletedTargets);
        Assert.Single(drafts.Drafts);
    }

    [Fact]
    public async Task UpdateAsync_RemovesTheAutomaticDraftOfThatTopicOnly()
    {
        var existing = CreateTopic();
        var repository = new FakeTopicRepository { OwnedTopic = existing, Category = existing.Category };
        var drafts = new FakeDraftRepository();
        drafts.Drafts.Add(new Draft { Id = Guid.NewGuid(), UserId = "member-a", TopicId = existing.Id, Title = "Sửa dở", Summary = "", BodyHtml = "<p>x</p>" });
        drafts.Drafts.Add(new Draft { Id = Guid.NewGuid(), UserId = "member-a", TopicId = null, Title = "Bài mới dở", Summary = "", BodyHtml = "<p>y</p>" });
        var request = new UpdateTopicRequest(
            "Tiêu đề đã được cập nhật", "Tóm tắt mới hợp lệ có nhiều hơn hai mươi ký tự.", "<p>Nội dung sau khi chỉnh sửa.</p>", "article", existing.CategoryId, [], [], false);

        var result = await CreateService(repository, draftRepository: drafts).UpdateAsync(existing.Id, "member-a", request, CancellationToken.None);

        Assert.True(result!.Succeeded);
        Assert.Equal([("member-a", (Guid?)existing.Id)], drafts.DeletedTargets);
        Assert.Null(Assert.Single(drafts.Drafts).TopicId);
    }

    [Fact]
    public async Task SoftDeleteAsync_RemovesTheAutomaticDraftOfThatTopic()
    {
        var repository = new FakeTopicRepository { OwnedTopic = CreateTopic() };
        var drafts = new FakeDraftRepository();

        var result = await CreateService(repository, draftRepository: drafts).SoftDeleteAsync(TestIds.Id(10), "member-a", CancellationToken.None);

        Assert.True(result.Succeeded);
        Assert.Equal([("member-a", (Guid?)TestIds.Id(10))], drafts.DeletedTargets);
    }

    private static CreateTopicRequest CreateRequest() => new(
        "Tiêu đề kiểm tra đường dẫn trùng",
        "Tóm tắt hợp lệ cho kiểm thử đường dẫn bị trùng.",
        "<p>Nội dung kiểm tra.</p>", "article", TestIds.Id(1), [], [], true);

    private static UpdateTopicRequest CreateUpdateRequest(Topic existing, bool publish) => new(
        "Tiêu đề kiểm tra chuyển bản nháp",
        "Tóm tắt hợp lệ cho kiểm thử chuyển về bản nháp.",
        "<p>Nội dung kiểm tra.</p>", "article", existing.CategoryId, [], [], publish);

    private static TopicService CreateService(
        FakeTopicRepository repository,
        FakeMediaAssetRepository? mediaRepository = null,
        FakeDraftRepository? draftRepository = null,
        IPostingRateLimiter? postingRateLimiter = null,
        FakeContentLimitService? contentLimits = null,
        FakeMediaReviewQueue? reviewQueue = null) =>
        new(repository, mediaRepository ?? new FakeMediaAssetRepository(), draftRepository ?? new FakeDraftRepository(), TestMediaRules.CreateSanitizer(), TestMediaRules.Create(), TimeProvider.System,
            postingRateLimiter ?? new UnlimitedPostingRateLimiter(), contentLimits ?? new FakeContentLimitService(),
            reviewQueue ?? new FakeMediaReviewQueue());

    private sealed class FakeTopicRepository : ITopicRepository
    {
        public TopicPage Page { get; init; } = new([], 0);
        public TopicPage OwnedPage { get; init; } = new([], 0);
        public TopicQuery? LastQuery { get; private set; }
        public string? LastOwnedAuthorId { get; private set; }
        public string? LastFollowerId { get; private set; }
        public Category? Category { get; init; }
        public IReadOnlyList<Tag> Tags { get; init; } = [];
        public Topic? AddedTopic { get; private set; }
        public Topic? OwnedTopic { get; init; }
        public bool HasPublicAnswers { get; init; }
        public bool SavedChanges { get; private set; }

        public Task<TopicPage> GetPublicPageAsync(
            TopicQuery query,
            CancellationToken cancellationToken)
        {
            LastQuery = query;
            return Task.FromResult(Page);
        }

        public Task<TopicPage> GetFollowingPageAsync(
            string followerId,
            TopicQuery query,
            CancellationToken cancellationToken)
        {
            LastFollowerId = followerId;
            LastQuery = query;
            return Task.FromResult(Page);
        }

        public Task<Topic?> GetPublicByIdAsync(Guid id, CancellationToken cancellationToken) =>
            Task.FromResult(Page.Items.SingleOrDefault(topic => topic.Id == id && topic.Status == TopicStatus.Published));

        public Task<Topic?> GetAwaitingReviewForAuthorAsync(Guid id, string authorId, CancellationToken cancellationToken) =>
            Task.FromResult(Page.Items.SingleOrDefault(topic =>
                topic.Id == id && topic.AuthorId == authorId && topic.Status == TopicStatus.AwaitingReview));

        public Task<Topic?> GetOwnedByIdAsync(
            Guid id,
            string authorId,
            CancellationToken cancellationToken) =>
            Task.FromResult(OwnedTopic is not null &&
                OwnedTopic.Id == id &&
                OwnedTopic.AuthorId == authorId &&
                !OwnedTopic.IsDeleted
                    ? OwnedTopic
                    : null);

        public Task<TopicPage> GetOwnedPageAsync(
            string authorId,
            TopicQuery query,
            CancellationToken cancellationToken)
        {
            LastOwnedAuthorId = authorId;
            return Task.FromResult(OwnedPage);
        }

        public Task<Category?> GetCategoryByIdAsync(Guid id, CancellationToken cancellationToken) =>
            Task.FromResult(Category?.Id == id ? Category : null);

        public Task<IReadOnlyList<Tag>> GetActiveTagsByIdsAsync(
            IReadOnlyCollection<Guid> ids,
            CancellationToken cancellationToken) =>
            Task.FromResult<IReadOnlyList<Tag>>(Tags.Where(tag => ids.Contains(tag.Id)).ToList());

        public Task<bool> SlugExistsAsync(string slug, CancellationToken cancellationToken) =>
            Task.FromResult(TakenSlugs.Contains(slug));

        public Task<bool> HasPublicAnswersAsync(Guid topicId, CancellationToken cancellationToken) =>
            Task.FromResult(HasPublicAnswers);

        // Số lần liên tiếp DB báo slug đã có người dùng, và các slug đã thử.
        public int SlugConflicts { get; init; }
        public List<string> TriedSlugs { get; } = [];
        public HashSet<string> TakenSlugs { get; } = [];

        public Task<bool> TryAddAsync(Topic topic, CancellationToken cancellationToken)
        {
            TriedSlugs.Add(topic.Slug);
            if (TriedSlugs.Count <= SlugConflicts)
            {
                // Yêu cầu kia vừa lưu slug này.
                TakenSlugs.Add(topic.Slug);
                return Task.FromResult(false);
            }

            topic.Id = TestIds.Id(99);
            AddedTopic = topic;
            return Task.FromResult(true);
        }

        public Task SaveChangesAsync(CancellationToken cancellationToken)
        {
            SavedChanges = true;
            return Task.CompletedTask;
        }
    }

    private sealed class FakeMediaAssetRepository : IMediaAssetRepository
    {

        public Task<IReadOnlyList<string>> GetPendingMediaUrlsAsync(Guid topicId, CancellationToken cancellationToken) =>
            Task.FromResult<IReadOnlyList<string>>(Items
                .Where(item => item.TopicId == topicId && item.ReviewStatus == TechForum.Api.Enums.MediaReviewStatus.Pending)
                .Select(item => item.PublicUrl)
                .ToList());
        public IReadOnlyList<MediaAsset> Items { get; init; } = [];

        public Task AddAsync(MediaAsset mediaAsset, CancellationToken cancellationToken) =>
            Task.CompletedTask;

        public Task<MediaAsset?> GetOwnedAsync(
            Guid id,
            string uploaderId,
            CancellationToken cancellationToken) =>
            Task.FromResult(Items.SingleOrDefault(item =>
                item.Id == id && item.UploaderId == uploaderId));

        public Task<IReadOnlyList<MediaAsset>> GetOwnedUnattachedByIdsAsync(
            IReadOnlyCollection<Guid> ids,
            string uploaderId,
            CancellationToken cancellationToken) =>
            Task.FromResult<IReadOnlyList<MediaAsset>>(Items.Where(item =>
                ids.Contains(item.Id) &&
                item.UploaderId == uploaderId &&
                item.TopicId == null).ToList());

        public Task<IReadOnlyList<MediaAsset>> GetOwnedAvailableForTopicByIdsAsync(
            IReadOnlyCollection<Guid> ids,
            string uploaderId,
            Guid topicId,
            CancellationToken cancellationToken) =>
            Task.FromResult<IReadOnlyList<MediaAsset>>(Items.Where(item =>
                ids.Contains(item.Id) &&
                item.UploaderId == uploaderId &&
                (item.TopicId == null || item.TopicId == topicId)).ToList());

        public Task<IReadOnlyList<MediaAsset>> GetOwnedImagesForAnswerAsync(
            IReadOnlyCollection<string> urls, string uploaderId, Guid? answerId, CancellationToken cancellationToken) =>
            Task.FromResult<IReadOnlyList<MediaAsset>>([]);

        public Task<IReadOnlyList<MediaAsset>> GetAttachedToAnswerAsync(Guid answerId, CancellationToken cancellationToken) =>
            Task.FromResult<IReadOnlyList<MediaAsset>>([]);

        public Task<IReadOnlyList<MediaAsset>> GetOrphansOlderThanAsync(
            DateTimeOffset threshold,
            int take,
            CancellationToken cancellationToken) =>
            Task.FromResult<IReadOnlyList<MediaAsset>>([]);

        public Task DeleteAsync(MediaAsset mediaAsset, CancellationToken cancellationToken) =>
            Task.CompletedTask;
    }
}
