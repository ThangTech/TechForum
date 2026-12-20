using TechForum.Api.Data.Repositories;
using TechForum.Api.Dtos;
using TechForum.Api.Enums;
using TechForum.Api.Models;
using TechForum.Api.Services;
using TechForum.Api.Tests.Fakes;
using Xunit;

namespace TechForum.Api.Tests.Services;

public sealed class AnswerServiceTests
{
    [Fact]
    public async Task GetPublicPageAsync_ArticleWithLegacySolution_DoesNotMarkReplyAccepted()
    {
        var topic = CreateTopic();
        topic.Type = TopicType.Article;
        topic.AcceptedAnswerId = TestIds.Id(10);
        var answerRepository = new FakeAnswerRepository
        {
            PageResult = new AnswerPage([CreateAnswer(TestIds.Id(10), "member-a")], 1, 1)
        };
        var service = new AnswerService(answerRepository,
            new FakeTopicRepository(topic), new FakeNotificationService(),
            new PlainTextSanitizer(), TimeProvider.System, new UnlimitedPostingRateLimiter(), NoImages(), new FakeMentionService());

        var result = await service.GetPublicPageAsync(TestIds.Id(1), new AnswerQuery(), CancellationToken.None);

        Assert.NotNull(result);
        Assert.False(Assert.Single(result.Items).IsAccepted);
    }

    [Fact]
    public async Task GetPublicPageAsync_UsesPageContainingLinkedAnswer()
    {
        var answerRepository = new FakeAnswerRepository
        {
            PageResult = new AnswerPage([CreateAnswer(TestIds.Id(41), "member-a")], 41, 3)
        };
        var service = new AnswerService(answerRepository,
            new FakeTopicRepository(CreateTopic()), new FakeNotificationService(),
            new PlainTextSanitizer(), TimeProvider.System, new UnlimitedPostingRateLimiter(), NoImages(), new FakeMentionService());

        var result = await service.GetPublicPageAsync(TestIds.Id(1),
            new AnswerQuery { Page = 1, PageSize = 20, AroundAnswerId = TestIds.Id(41) }, CancellationToken.None);

        Assert.NotNull(result);
        Assert.Equal(TestIds.Id(41), answerRepository.LastAroundAnswerId);
        Assert.Equal(3, result.Page);
        Assert.Equal(3, result.TotalPages);
        Assert.Equal(TestIds.Id(41), Assert.Single(result.Items).Id);
    }

    [Theory]
    // số phút từ lúc viết, điểm thật, điểm hiển thị, có bị ẩn không
    [InlineData(20, 7, 0, true)]
    [InlineData(300, 7, 7, false)]
    [InlineData(300, -3, 0, false)]
    public async Task GetPublicPageAsync_HidesTheScoreOfANewAnswer(int minutesAgo, int score, int shown, bool hidden)
    {
        var answer = CreateAnswer(TestIds.Id(10), "member-a");
        answer.CreatedAtUtc = DateTimeOffset.UtcNow.AddMinutes(-minutesAgo);
        answer.Score = score;
        var repository = new FakeAnswerRepository(answer) { PageResult = new AnswerPage([answer], 1, 1) };
        var service = new AnswerService(repository, new FakeTopicRepository(CreateTopic()), new FakeNotificationService(),
            new PlainTextSanitizer(), TimeProvider.System, new UnlimitedPostingRateLimiter(), NoImages(), new FakeMentionService());

        var item = Assert.Single((await service.GetPublicPageAsync(TestIds.Id(1), new AnswerQuery(), CancellationToken.None))!.Items);

        Assert.Equal(shown, item.Score);
        Assert.Equal(hidden, item.ScoreHidden);
    }

    [Fact]
    public async Task GetPublicPageAsync_WhenLinkedAnswerUnavailable_ReturnsNotFound()
    {
        var answerRepository = new FakeAnswerRepository { PageResult = null };
        var service = new AnswerService(answerRepository,
            new FakeTopicRepository(CreateTopic()), new FakeNotificationService(),
            new PlainTextSanitizer(), TimeProvider.System, new UnlimitedPostingRateLimiter(), NoImages(), new FakeMentionService());

        var result = await service.GetPublicPageAsync(TestIds.Id(1),
            new AnswerQuery { AroundAnswerId = TestIds.Id(41) }, CancellationToken.None);

        Assert.Null(result);
        Assert.Equal(1, answerRepository.PageCallCount);
    }

    [Theory]
    [InlineData(true, false, false)]
    [InlineData(false, true, false)]
    [InlineData(false, false, true)]
    public async Task GetPublicPageAsync_WhenTopicNotPublic_DoesNotLocateAnswer(bool draft, bool hidden, bool deleted)
    {
        var topic = CreateTopic();
        topic.Status = draft ? TopicStatus.Draft : TopicStatus.Published;
        topic.IsHiddenByModerator = hidden;
        topic.IsDeleted = deleted;
        var answerRepository = new FakeAnswerRepository();
        var service = new AnswerService(answerRepository,
            new FakeTopicRepository(topic), new FakeNotificationService(),
            new PlainTextSanitizer(), TimeProvider.System, new UnlimitedPostingRateLimiter(), NoImages(), new FakeMentionService());

        var result = await service.GetPublicPageAsync(TestIds.Id(1),
            new AnswerQuery { AroundAnswerId = TestIds.Id(41) }, CancellationToken.None);

        Assert.Null(result);
        Assert.Equal(0, answerRepository.PageCallCount);
    }

    [Fact]
    public async Task AcceptAsync_GivesTheBonusToTheAuthorOfTheChosenAnswer()
    {
        var topic = CreateTopic();
        var repository = new FakeAnswerRepository(CreateAnswer(TestIds.Id(10), "member-a"));
        var service = new AnswerService(repository, new FakeTopicRepository(topic), new FakeNotificationService(),
            new PlainTextSanitizer(), TimeProvider.System, new UnlimitedPostingRateLimiter(), NoImages(), new FakeMentionService());

        var result = await service.AcceptAsync(TestIds.Id(1), TestIds.Id(10), topic.AuthorId, CancellationToken.None);

        Assert.True(result.Succeeded);
        Assert.Equal(("member-a", ReputationRules.AcceptedAnswer), Assert.Single(repository.ReputationChanges));
    }

    [Fact]
    public async Task AcceptAsync_MovesTheBonusWhenTheChosenAnswerChanges()
    {
        var topic = CreateTopic();
        topic.AcceptedAnswerId = TestIds.Id(9);
        var repository = new FakeAnswerRepository(CreateAnswer(TestIds.Id(9), "member-b"), CreateAnswer(TestIds.Id(10), "member-a"));
        var service = new AnswerService(repository, new FakeTopicRepository(topic), new FakeNotificationService(),
            new PlainTextSanitizer(), TimeProvider.System, new UnlimitedPostingRateLimiter(), NoImages(), new FakeMentionService());

        await service.AcceptAsync(TestIds.Id(1), TestIds.Id(10), topic.AuthorId, CancellationToken.None);

        Assert.Equal(
            [("member-a", ReputationRules.AcceptedAnswer), ("member-b", -ReputationRules.AcceptedAnswer)],
            repository.ReputationChanges);
    }

    [Fact]
    public async Task AcceptAsync_ChoosingTheSameAnswerAgainChangesNothing()
    {
        var topic = CreateTopic();
        topic.AcceptedAnswerId = TestIds.Id(10);
        var repository = new FakeAnswerRepository(CreateAnswer(TestIds.Id(10), "member-a"));
        var service = new AnswerService(repository, new FakeTopicRepository(topic), new FakeNotificationService(),
            new PlainTextSanitizer(), TimeProvider.System, new UnlimitedPostingRateLimiter(), NoImages(), new FakeMentionService());

        await service.AcceptAsync(TestIds.Id(1), TestIds.Id(10), topic.AuthorId, CancellationToken.None);

        Assert.Empty(repository.ReputationChanges);
    }

    [Fact]
    public async Task AcceptAsync_GivesNoBonusForTheOwnAnswerOfTheQuestionAuthor()
    {
        var topic = CreateTopic();
        var repository = new FakeAnswerRepository(CreateAnswer(TestIds.Id(10), topic.AuthorId));
        var service = new AnswerService(repository, new FakeTopicRepository(topic), new FakeNotificationService(),
            new PlainTextSanitizer(), TimeProvider.System, new UnlimitedPostingRateLimiter(), NoImages(), new FakeMentionService());

        await service.AcceptAsync(TestIds.Id(1), TestIds.Id(10), topic.AuthorId, CancellationToken.None);

        Assert.Empty(repository.ReputationChanges);
    }

    [Fact]
    public async Task AcceptAsync_RejectsAnotherMemberWithoutChangingSolution()
    {
        var topic = CreateTopic();
        topic.AcceptedAnswerId = TestIds.Id(9);
        var service = new AnswerService(new FakeAnswerRepository(CreateAnswer(TestIds.Id(10), "member-a")),
            new FakeTopicRepository(topic), new FakeNotificationService(),
            new PlainTextSanitizer(), TimeProvider.System, new UnlimitedPostingRateLimiter(), NoImages(), new FakeMentionService());

        var result = await service.AcceptAsync(TestIds.Id(1), TestIds.Id(10), "another-member", CancellationToken.None);

        Assert.Equal(ErrorType.NotFound, result.Error);
        Assert.Equal(TestIds.Id(9), topic.AcceptedAnswerId);
    }

    [Fact]
    public async Task AcceptAsync_OwnerCanReplaceSolution()
    {
        var topic = CreateTopic();
        topic.AcceptedAnswerId = TestIds.Id(9);
        var service = new AnswerService(new FakeAnswerRepository(CreateAnswer(TestIds.Id(10), "member-a")),
            new FakeTopicRepository(topic), new FakeNotificationService(),
            new PlainTextSanitizer(), TimeProvider.System, new UnlimitedPostingRateLimiter(), NoImages(), new FakeMentionService());

        var result = await service.AcceptAsync(TestIds.Id(1), TestIds.Id(10), topic.AuthorId, CancellationToken.None);

        Assert.True(result.Succeeded);
        Assert.Equal(TestIds.Id(10), topic.AcceptedAnswerId);
    }

    [Theory]
    [InlineData(true, false)]
    [InlineData(false, true)]
    public async Task AcceptAsync_RejectsDraftOrHiddenQuestion(bool draft, bool hidden)
    {
        var topic = CreateTopic();
        topic.Status = draft ? TopicStatus.Draft : TopicStatus.Published;
        topic.IsHiddenByModerator = hidden;
        var service = new AnswerService(new FakeAnswerRepository(CreateAnswer(TestIds.Id(10), "member-a")),
            new FakeTopicRepository(topic), new FakeNotificationService(),
            new PlainTextSanitizer(), TimeProvider.System, new UnlimitedPostingRateLimiter(), NoImages(), new FakeMentionService());

        var result = await service.AcceptAsync(TestIds.Id(1), TestIds.Id(10), topic.AuthorId, CancellationToken.None);

        Assert.Equal(ErrorType.NotFound, result.Error);
        Assert.Null(topic.AcceptedAnswerId);
    }

    [Fact]
    public async Task AcceptAsync_RejectsNestedReply()
    {
        var topic = CreateTopic();
        var reply = CreateAnswer(TestIds.Id(11), "member-a");
        reply.ParentAnswerId = TestIds.Id(10);
        var service = new AnswerService(new FakeAnswerRepository(reply),
            new FakeTopicRepository(topic), new FakeNotificationService(),
            new PlainTextSanitizer(), TimeProvider.System, new UnlimitedPostingRateLimiter(), NoImages(), new FakeMentionService());

        var result = await service.AcceptAsync(TestIds.Id(1), TestIds.Id(11), topic.AuthorId, CancellationToken.None);

        Assert.Equal(ErrorType.NotFound, result.Error);
        Assert.Null(topic.AcceptedAnswerId);
    }

    [Fact]
    public async Task CreateAsync_WhenThePostingLimitIsUsed_RefusesWithTheWaitAndSavesNothing()
    {
        var answerRepository = new FakeAnswerRepository();
        var service = new AnswerService(
            answerRepository,
            new FakeTopicRepository(CreateTopic()),
            new FakeNotificationService(),
            new PlainTextSanitizer(),
            TimeProvider.System, new RefusingPostingRateLimiter(TimeSpan.FromSeconds(42)), NoImages(), new FakeMentionService());

        var result = await service.CreateAsync(
            TestIds.Id(1), "member", new CreateAnswerRequest("<p>Câu trả lời</p>", null), CancellationToken.None);

        Assert.Equal(ErrorType.TooManyRequests, result.Error);
        Assert.Equal(42, result.RetryAfterSeconds);
        Assert.Null(answerRepository.Added);
    }

    [Fact]
    public async Task CreateAsync_WhenTheAnswerIsInvalid_DoesNotUseThePostingLimit()
    {
        var limiter = new RefusingPostingRateLimiter(TimeSpan.FromSeconds(42));
        var service = new AnswerService(
            new FakeAnswerRepository(),
            new FakeTopicRepository(CreateTopic()),
            new FakeNotificationService(),
            new PlainTextSanitizer(),
            TimeProvider.System, limiter, NoImages(), new FakeMentionService());

        var result = await service.CreateAsync(
            TestIds.Id(1), "member", new CreateAnswerRequest("   ", null), CancellationToken.None);

        Assert.Equal(ErrorType.Validation, result.Error);
        Assert.Equal(0, limiter.Calls);
    }

    // Giới hạn 20.000 ký tự tính trên chữ, không tính thẻ định dạng (đậm, code, danh sách).
    [Theory]
    [InlineData(20_000, true)]
    [InlineData(20_001, false)]
    public async Task CreateAsync_CountsTheLimitOnTextNotOnFormattingTags(int letters, bool accepted)
    {
        var service = new AnswerService(
            new FakeAnswerRepository(),
            new FakeTopicRepository(CreateTopic()),
            new FakeNotificationService(),
            new PlainTextSanitizer(),
            TimeProvider.System, new UnlimitedPostingRateLimiter(), NoImages(), new FakeMentionService());
        var formatted = "<p><strong>" + new string('a', letters / 2) + "</strong><code>" + new string('b', letters - letters / 2) + "</code></p>";

        var result = await service.CreateAsync(
            TestIds.Id(1), "member", new CreateAnswerRequest(formatted, null), CancellationToken.None);

        Assert.Equal(accepted, result.Succeeded);
    }

    [Fact]
    public async Task CreateAsync_WhenReplyingToReply_NormalizesToRootAnswer()
    {
        var root = CreateAnswer(TestIds.Id(10), "member-root");
        var child = CreateAnswer(TestIds.Id(11), "member-child");
        child.ParentAnswerId = root.Id;
        child.ParentAnswer = root;
        var answerRepository = new FakeAnswerRepository(root, child);
        var notificationService = new FakeNotificationService();
        var service = new AnswerService(
            answerRepository,
            new FakeTopicRepository(CreateTopic()),
            notificationService,
            new PlainTextSanitizer(),
            TimeProvider.System, new UnlimitedPostingRateLimiter(), NoImages(), new FakeMentionService());

        var result = await service.CreateAsync(
            TestIds.Id(1),
            "member-reply",
            new CreateAnswerRequest("<p>Phản hồi</p>", child.Id),
            CancellationToken.None);

        Assert.True(result.Succeeded);
        Assert.Equal(root.Id, result.Value?.ParentAnswerId);
        Assert.Equal("member-root", result.Value?.ReplyingTo?.Id);
        Assert.Equal("member-root", notificationService.RecipientId);
    }

    [Fact]
    public async Task GetPublicPageAsync_ScoreSortAndViewer_AreForwardedWithoutChangingLinkedPage()
    {
        var answer = CreateAnswer(TestIds.Id(12), "answer-author");
        var repository = new FakeAnswerRepository(answer)
        {
            PageResult = new AnswerPage([answer], 21, 2)
        };
        repository.Votes.Add((TestIds.Id(12), "viewer"));
        repository.Votes.Add((TestIds.Id(12), "other-member"));
        var service = CreateService(repository);

        var page = await service.GetPublicPageAsync(TestIds.Id(1),
            new AnswerQuery { Sort = "score", AroundAnswerId = TestIds.Id(12) }, CancellationToken.None, "viewer");

        Assert.NotNull(page);
        Assert.Equal("score", repository.LastSort);
        Assert.Equal(TestIds.Id(12), repository.LastAroundAnswerId);
        Assert.Equal(2, page.Page);
        Assert.Equal(1, Assert.Single(page.Items).MyVote);
    }

    [Fact]
    public async Task GetPublicPageAsync_GuestAndOtherMember_DoNotReceiveAnotherMembersVoteState()
    {
        var answer = CreateAnswer(TestIds.Id(12), "answer-author");
        var repository = new FakeAnswerRepository(answer) { PageResult = new AnswerPage([answer], 1, 1) };
        repository.Votes.Add((TestIds.Id(12), "voter"));
        var service = CreateService(repository);

        var guestPage = await service.GetPublicPageAsync(TestIds.Id(1), new AnswerQuery(), CancellationToken.None);
        var memberPage = await service.GetPublicPageAsync(TestIds.Id(1), new AnswerQuery(), CancellationToken.None, "another-member");

        Assert.Equal(0, Assert.Single(guestPage!.Items).MyVote);
        Assert.Equal(0, Assert.Single(memberPage!.Items).MyVote);
    }

    [Fact]
    public async Task AcceptAsync_ReturnsTheOwnersVote()
    {
        var topic = CreateTopic();
        var repository = new FakeAnswerRepository(CreateAnswer(TestIds.Id(12), "answer-author"));
        repository.Votes.Add((TestIds.Id(12), topic.AuthorId));

        var result = await CreateService(repository, topic).AcceptAsync(
            TestIds.Id(1), TestIds.Id(12), topic.AuthorId, CancellationToken.None);

        Assert.True(result.Value!.IsAccepted);
        Assert.Equal(1, result.Value.MyVote);
    }

    [Fact]
    public async Task UpdateAsync_PreservesVotesWhileEditingAnswer()
    {
        var topic = CreateTopic();
        var answer = CreateAnswer(TestIds.Id(12), "answer-author");
        answer.Topic = topic;
        var repository = new FakeAnswerRepository(answer);
        repository.Votes.Add((TestIds.Id(12), "voter"));

        var result = await CreateService(repository, topic).UpdateAsync(
            TestIds.Id(1), TestIds.Id(12), "answer-author", new CreateAnswerRequest("<p>Đã sửa</p>"), CancellationToken.None);

        Assert.True(result.Succeeded);
        Assert.Equal(0, result.Value!.MyVote);
        Assert.Equal("<p>Đã sửa</p>", result.Value.BodyHtml);
    }

    [Fact]
    public async Task CreateAsync_WithOnlyAnImage_SavesTheAnswerAndAttachesTheImage()
    {
        var image = AnswerImageServiceTests.CreateImage(1);
        var answerRepository = new FakeAnswerRepository();
        var service = CreateServiceWithImages(answerRepository, new InMemoryMediaAssetRepository(image));

        var result = await service.CreateAsync(TestIds.Id(1), "member-a",
            new CreateAnswerRequest($"<p><img src=\"{image.PublicUrl}\" alt=\"\"></p>", null), CancellationToken.None);

        Assert.True(result.Succeeded);
        Assert.Same(answerRepository.Added, image.Answer);
    }

    [Fact]
    public async Task CreateAsync_WithAnImageOfAnotherMember_RefusesAndSavesNothing()
    {
        var image = AnswerImageServiceTests.CreateImage(1);
        image.UploaderId = "member-b";
        var answerRepository = new FakeAnswerRepository();
        var service = CreateServiceWithImages(answerRepository, new InMemoryMediaAssetRepository(image));

        var result = await service.CreateAsync(TestIds.Id(1), "member-a",
            new CreateAnswerRequest($"<p>Xem ảnh</p><p><img src=\"{image.PublicUrl}\" alt=\"\"></p>", null), CancellationToken.None);

        Assert.Equal(ErrorType.Validation, result.Error);
        Assert.Null(answerRepository.Added);
        Assert.Null(image.AnswerId);
    }

    [Fact]
    public async Task UpdateAsync_RemovingAnImage_DetachesIt()
    {
        var answer = CreateAnswer(TestIds.Id(10), "member-a");
        answer.Topic = CreateTopic();
        var image = AnswerImageServiceTests.CreateImage(1);
        image.UploaderId = "member-a";
        image.AnswerId = answer.Id;
        var service = CreateServiceWithImages(new FakeAnswerRepository(answer), new InMemoryMediaAssetRepository(image));

        var result = await service.UpdateAsync(TestIds.Id(1), answer.Id, "member-a",
            new CreateAnswerRequest("<p>Bỏ ảnh đi</p>", null), CancellationToken.None);

        Assert.True(result.Succeeded);
        Assert.Null(image.AnswerId);
    }

    private static AnswerService CreateServiceWithImages(FakeAnswerRepository repository, InMemoryMediaAssetRepository media) =>
        new(repository, new FakeTopicRepository(CreateTopic()), new FakeNotificationService(), new PlainTextSanitizer(),
            TimeProvider.System, new UnlimitedPostingRateLimiter(),
            new AnswerImageService(media, new FakeContentLimitService(), TestMediaRules.Create()), new FakeMentionService());

    private static AnswerImageService NoImages() =>
        new(new InMemoryMediaAssetRepository(), new FakeContentLimitService(), TestMediaRules.Create());

    private static AnswerService CreateService(FakeAnswerRepository repository, Topic? topic = null) =>
        new(repository, new FakeTopicRepository(topic ?? CreateTopic()), new FakeNotificationService(),
            new PlainTextSanitizer(), TimeProvider.System, new UnlimitedPostingRateLimiter(), NoImages(), new FakeMentionService());

    private static Topic CreateTopic()
    {
        var author = CreateUser("topic-author");
        return new Topic
        {
            Id = TestIds.Id(1),
            Title = "Chủ đề kiểm thử",
            Slug = "chu-de-kiem-thu",
            Summary = "Tóm tắt",
            BodyHtml = "<p>Nội dung</p>",
            Type = TopicType.Question,
            Status = TopicStatus.Published,
            CategoryId = TestIds.Id(1),
            AuthorId = author.Id,
            Author = author,
            CreatedAtUtc = DateTimeOffset.UtcNow,
            PublishedAtUtc = DateTimeOffset.UtcNow
        };
    }

    private static Answer CreateAnswer(Guid id, string authorId) => new()
    {
        Id = id,
        TopicId = TestIds.Id(1),
        AuthorId = authorId,
        Author = CreateUser(authorId),
        BodyHtml = "<p>Nội dung</p>",
        CreatedAtUtc = DateTimeOffset.UtcNow
    };

    private static ApplicationUser CreateUser(string id) => new()
    {
        Id = id,
        UserName = $"{id}@techforum.local",
        Email = $"{id}@techforum.local",
        DisplayName = id,
        CreatedAtUtc = DateTimeOffset.UtcNow
    };

    private sealed class PlainTextSanitizer : IContentSanitizer
    {
        public string Sanitize(string html) => html;
    }

    private sealed class FakeAnswerRepository(params Answer[] answers) : IAnswerRepository
    {
        private readonly Dictionary<Guid, Answer> items = answers.ToDictionary(answer => answer.Id);
        public AnswerPage? PageResult { get; init; } = new([], 0, 1);
        public Guid? LastAroundAnswerId { get; private set; }
        public int PageCallCount { get; private set; }
        public string? LastSort { get; private set; }
        public int VisibleCallCount { get; private set; }
        // Những người đã bình chọn tốt cho từng câu trả lời.
        public HashSet<(Guid AnswerId, string UserId)> Votes { get; } = [];
        public List<(string UserId, int Delta)> ReputationChanges { get; } = [];

        public Task AdjustReputationAsync(string userId, int delta, CancellationToken cancellationToken)
        {
            ReputationChanges.Add((userId, delta));
            return Task.CompletedTask;
        }

        public Task<Answer?> GetVisibleByIdAsync(Guid topicId, Guid answerId, CancellationToken cancellationToken)
        {
            VisibleCallCount++;
            var answer = items.GetValueOrDefault(answerId);
            return Task.FromResult(answer is { IsDeleted: false, IsHiddenByModerator: false } && answer.TopicId == topicId
                ? answer : null);
        }

        public Answer? Added { get; private set; }

        public Task AddAsync(Answer answer, CancellationToken cancellationToken)
        {
            Added = answer;
            answer.Id = TestIds.Id(20);
            answer.Author = CreateUser(answer.AuthorId);
            return Task.CompletedTask;
        }

        public Task<AnswerPage?> GetPublicPageAsync(Guid topicId, int page, int pageSize, Guid? aroundAnswerId, string sort, CancellationToken cancellationToken)
        {
            PageCallCount++;
            LastAroundAnswerId = aroundAnswerId;
            LastSort = sort;
            return Task.FromResult(PageResult);
        }
        public Task<IReadOnlyList<AnswerVoteState>> GetVoteStatesAsync(IReadOnlyCollection<Guid> answerIds, string? viewerId, CancellationToken cancellationToken) =>
            Task.FromResult<IReadOnlyList<AnswerVoteState>>(answerIds.Select(answerId => new AnswerVoteState(
                answerId,
                items.TryGetValue(answerId, out var answer) ? answer.Score : 0,
                viewerId != null && Votes.Contains((answerId, viewerId)) ? 1 : 0)).ToList());
        public Task<Answer?> GetOwnedByIdAsync(Guid topicId, Guid answerId, string authorId, CancellationToken cancellationToken)
        {
            var answer = items.GetValueOrDefault(answerId);
            return Task.FromResult(answer?.TopicId == topicId && answer.AuthorId == authorId && !answer.IsDeleted ? answer : null);
        }
        public Task SaveChangesAsync(CancellationToken cancellationToken) => Task.CompletedTask;
    }

    private sealed class FakeTopicRepository(Topic topic) : ITopicRepository
    {
        public Task<Topic?> GetAwaitingReviewForAuthorAsync(Guid id, string authorId, CancellationToken cancellationToken) =>
            Task.FromResult<Topic?>(null);

        public Task<Topic?> GetPublicByIdAsync(Guid id, CancellationToken cancellationToken) =>
            Task.FromResult(id == topic.Id && topic.Status == TopicStatus.Published &&
                topic.PublishedAtUtc is not null && !topic.IsDeleted && !topic.IsHiddenByModerator ? topic : null);
        public Task<Topic?> GetOwnedByIdAsync(Guid id, string authorId, CancellationToken cancellationToken) =>
            Task.FromResult(id == topic.Id && authorId == topic.AuthorId && !topic.IsDeleted ? topic : null);
        public Task<TopicPage> GetPublicPageAsync(TopicQuery query, CancellationToken cancellationToken) => Task.FromResult(new TopicPage([], 0));
        public Task<TopicPage> GetFollowingPageAsync(string followerId, TopicQuery query, CancellationToken cancellationToken) => Task.FromResult(new TopicPage([], 0));
        public Task<TopicPage> GetOwnedPageAsync(string authorId, TopicQuery query, CancellationToken cancellationToken) => Task.FromResult(new TopicPage([], 0));
        public Task<Category?> GetCategoryByIdAsync(Guid id, CancellationToken cancellationToken) => Task.FromResult<Category?>(null);
        public Task<IReadOnlyList<Tag>> GetActiveTagsByIdsAsync(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken) => Task.FromResult<IReadOnlyList<Tag>>([]);
        public Task<bool> SlugExistsAsync(string slug, CancellationToken cancellationToken) => Task.FromResult(false);
        public Task<bool> HasPublicAnswersAsync(Guid topicId, CancellationToken cancellationToken) => Task.FromResult(false);
        public Task<bool> TryAddAsync(Topic topic, CancellationToken cancellationToken) => Task.FromResult(true);
        public Task SaveChangesAsync(CancellationToken cancellationToken) => Task.CompletedTask;
    }

    private sealed class FakeMentionService : IMentionService
    {
        public Task<IReadOnlyList<MentionCandidateDto>> SearchAsync(Guid topicId, string viewerId, string? keyword, CancellationToken cancellationToken) =>
            Task.FromResult<IReadOnlyList<MentionCandidateDto>>([]);

        public Task NotifyAsync(Answer answer, string topicTitle, IReadOnlyCollection<string> skippedUserIds, CancellationToken cancellationToken) =>
            Task.CompletedTask;
    }

    private sealed class FakeNotificationService : INotificationService
    {

        public Task AddMediaReviewedAsync(string recipientId, Guid topicId, string topicTitle, MediaReviewOutcome outcome, bool isVideo, string? reason, CancellationToken cancellationToken) =>
            Task.CompletedTask;
        public string? RecipientId { get; private set; }
        public Task AddNewAnswerAsync(string recipientId, Guid topicId, Guid answerId, string answerAuthorId, string answerAuthorName, string topicTitle, CancellationToken cancellationToken)
        {
            RecipientId = recipientId;
            return Task.CompletedTask;
        }
        public Task AddAcceptedAnswerAsync(string recipientId, Guid topicId, Guid answerId, string topicTitle, CancellationToken cancellationToken) => Task.CompletedTask;
        public Task<NotificationPageDto> GetPageAsync(string userId, bool unreadOnly, int page, int pageSize, CancellationToken cancellationToken) => Task.FromResult(new NotificationPageDto([], page, pageSize, 0, 0, 0));
        public Task AddUpvoteAsync(string recipientId, string voterId, string voterName, Guid topicId, Guid? answerId, string topicTitle, CancellationToken cancellationToken) => Task.CompletedTask;
        public Task MarkAllReadAsync(string userId, CancellationToken cancellationToken) => Task.CompletedTask;
        public Task<bool> MarkReadAsync(Guid id, string userId, CancellationToken cancellationToken) => Task.FromResult(false);
        public Task AddMentionAsync(string recipientId, Guid topicId, Guid answerId, string authorName, string topicTitle, CancellationToken cancellationToken) => Task.CompletedTask;
        public Task AddNewFollowerAsync(string recipientId, string followerId, string followerName, CancellationToken cancellationToken) => Task.CompletedTask;
    }
}
