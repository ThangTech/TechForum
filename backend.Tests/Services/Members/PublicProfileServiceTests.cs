using TechForum.Api.Data.Repositories;
using TechForum.Api.Dtos;
using TechForum.Api.Enums;
using TechForum.Api.Models;
using TechForum.Api.Services;
using TechForum.Api.Tests.Fakes;
using Xunit;

namespace TechForum.Api.Tests.Services;

public sealed class PublicProfileServiceTests
{
    [Theory]
    [InlineData(-12, 0)]
    [InlineData(0, 0)]
    [InlineData(35, 35)]
    public async Task GetByUserIdAsync_NeverShowsAReputationBelowZero(int realReputation, int shown)
    {
        var user = CreateUser();
        user.Reputation = realReputation;
        var service = new PublicProfileService(new FakePublicProfileRepository
        {
            Profile = new PublicProfileData(user, 0, 0, 0, 0, 0, false, [], [])
        }, TimeProvider.System, FixedLanguageText.Vietnamese);

        var result = await service.GetByUserIdAsync(user.Id, null, CancellationToken.None);

        Assert.Equal(shown, result!.Reputation);
    }

    [Fact]
    public async Task GetByUserIdAsync_MapsPublicFieldsWithoutEmail()
    {
        var user = CreateUser();
        var repository = new FakePublicProfileRepository
        {
            Profile = new PublicProfileData(user, 3, 5, 12, 2, 1, true,
                [new ProfileSkillData(TestIds.Id(1), "React", "react", 3, true), new ProfileSkillData(TestIds.Id(2), "SQL Server", "sql-server", 1)],
                [CreateTopic(user)])
        };
        var service = new PublicProfileService(repository, TimeProvider.System, FixedLanguageText.Vietnamese);

        var result = await service.GetByUserIdAsync(user.Id, "viewer", CancellationToken.None);

        Assert.NotNull(result);
        Assert.Equal(user.Id, result.Id);
        Assert.Equal("Thành viên kiểm thử", result.DisplayName);
        Assert.Equal("Lập trình viên frontend", result.Bio);
        Assert.Equal(3, result.PublishedTopicCount);
        Assert.Equal(3, result.Badges.Count);
        Assert.True(result.IsFollowedByViewer);
        Assert.Equal(2, result.Skills.Count);
        // Kỹ năng tự chọn được đánh dấu; kỹ năng suy ra từ nội dung thì không.
        Assert.True(result.Skills[0].IsChosen);
        Assert.False(result.Skills[1].IsChosen);
        Assert.Single(result.RecentTopics);
        Assert.Equal("article", result.RecentTopics[0].Type);
        Assert.DoesNotContain("email", System.Text.Json.JsonSerializer.Serialize(result).ToLowerInvariant());
    }

    [Fact]
    public async Task GetByUserIdAsync_WhenMissing_ReturnsNull()
    {
        var service = new PublicProfileService(new FakePublicProfileRepository(), TimeProvider.System, FixedLanguageText.Vietnamese);

        var result = await service.GetByUserIdAsync("missing", null, CancellationToken.None);

        Assert.Null(result);
    }

    private static ApplicationUser CreateUser() => new()
    {
        Id = "member-profile",
        UserName = "profile@techforum.local",
        Email = "profile@techforum.local",
        DisplayName = "Thành viên kiểm thử",
        Bio = "Lập trình viên frontend",
        CreatedAtUtc = new DateTimeOffset(2026, 10, 3, 0, 0, 0, TimeSpan.Zero)
    };

    private static Topic CreateTopic(ApplicationUser user)
    {
        var tag = new Tag { Id = TestIds.Id(1), Name = "React", Slug = "react" };
        return new Topic
        {
            Id = TestIds.Id(1),
            Title = "Bài viết kiểm thử",
            Slug = "bai-viet-kiem-thu",
            Summary = "Tóm tắt",
            BodyHtml = "<p>Nội dung</p>",
            Type = TopicType.Article,
            Status = TopicStatus.Published,
            Category = new Category { Id = TestIds.Id(1), Name = "Frontend", Slug = "frontend" },
            AuthorId = user.Id,
            Author = user,
            CreatedAtUtc = DateTimeOffset.UtcNow,
            PublishedAtUtc = DateTimeOffset.UtcNow,
            TopicTags = [new TopicTag { TagId = tag.Id, Tag = tag }]
        };
    }

    [Fact]
    public async Task GetByUserIdAsync_GivesTheCountsByTypeAndTheTotalViews()
    {
        var user = CreateUser();
        var service = new PublicProfileService(new FakePublicProfileRepository
        {
            Profile = new PublicProfileData(user, 5, 0, 0, 0, 0, false, [], [], ArticleCount: 3, QuestionCount: 2, TotalViewCount: 124_779)
        }, TimeProvider.System, FixedLanguageText.Vietnamese);

        var result = await service.GetByUserIdAsync(user.Id, null, CancellationToken.None);

        Assert.Equal(3, result!.ArticleCount);
        Assert.Equal(2, result.QuestionCount);
        Assert.Equal(124_779, result.TotalViewCount);
    }

    [Fact]
    public async Task GetAnswersAsync_WhenTheMemberIsMissing_ReturnsNull()
    {
        var service = new PublicProfileService(new FakePublicProfileRepository(), TimeProvider.System, FixedLanguageText.Vietnamese);

        Assert.Null(await service.GetAnswersAsync("missing", new MemberAnswerQuery(), CancellationToken.None));
    }

    [Fact]
    public async Task GetAnswersAsync_GivesAnExcerptAndHidesTheScoreOfANewAnswer()
    {
        var now = DateTimeOffset.UtcNow;
        var repository = new FakePublicProfileRepository
        {
            Answers = ([
                new MemberAnswerData(TestIds.Id(20), TestIds.Id(1), "Lỗi build Docker", "<p>Xóa <strong>node_modules</strong> rồi cài lại.</p>",
                    now.AddMinutes(-10), 4, false, false),
                new MemberAnswerData(TestIds.Id(21), TestIds.Id(2), "Hỏi về EF Core", "<p><img src=\"x.png\"></p>",
                    now.AddDays(-2), 7, true, true),
            ], 12)
        };
        var service = new PublicProfileService(repository, TimeProvider.System, FixedLanguageText.Vietnamese);

        var result = await service.GetAnswersAsync("member", new MemberAnswerQuery { Sort = "top" }, CancellationToken.None);

        Assert.NotNull(result);
        Assert.True(repository.LastByScore);
        Assert.Equal(12, result.TotalItems);
        Assert.Equal(2, result.TotalPages);
        Assert.Equal("Xóa node_modules rồi cài lại.", result.Items[0].Excerpt);
        Assert.True(result.Items[0].ScoreHidden);
        Assert.Equal(0, result.Items[0].Score);
        Assert.Equal("[Ảnh]", result.Items[1].Excerpt);
        Assert.Equal(7, result.Items[1].Score);
        Assert.True(result.Items[1].IsAccepted);
        Assert.True(result.Items[1].IsReply);
    }

    private sealed class FakePublicProfileRepository : IPublicProfileRepository
    {
        public PublicProfileData? Profile { get; init; }
        public (IReadOnlyList<MemberAnswerData> Items, int TotalItems)? Answers { get; init; }
        public bool LastByScore { get; private set; }

        public Task<PublicProfileData?> GetByUserIdAsync(
            string userId,
            string? viewerId,
            CancellationToken cancellationToken) => Task.FromResult(Profile);

        public Task<(IReadOnlyList<MemberAnswerData> Items, int TotalItems)?> GetPublicAnswersPageAsync(
            string userId, int page, int pageSize, bool byScore, CancellationToken cancellationToken)
        {
            LastByScore = byScore;
            return Task.FromResult(Answers);
        }
    }
}
