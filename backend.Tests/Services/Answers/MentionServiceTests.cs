using TechForum.Api.Data.Repositories;
using TechForum.Api.Dtos;
using TechForum.Api.Models;
using TechForum.Api.Services;
using Xunit;

namespace TechForum.Api.Tests.Services;

public sealed class MentionServiceTests
{
    [Fact]
    public void FindUserIds_TakesOnlyMentionLinks_AndEachMemberOnce()
    {
        var html = Mention("mai") + Mention("hoang") + Mention("mai") +
            "<a href=\"/members/an\">@An</a><a href=\"https://example.com\" data-type=\"mention\">@x</a>";

        Assert.Equal(["mai", "hoang"], MentionParser.FindUserIds(html));
    }

    [Fact]
    public async Task NotifyAsync_SkipsTheAuthorTheSkippedAndUnknownMembers()
    {
        var notifications = new RecordingNotificationService();
        var service = new MentionService(new FakeMentionRepository("author", "mai", "hoang"), notifications);

        await service.NotifyAsync(
            CreateAnswer(Mention("author") + Mention("mai") + Mention("hoang") + Mention("khong-co")),
            "Chủ đề", ["hoang"], CancellationToken.None);

        Assert.Equal(["mai"], notifications.MentionedIds);
    }

    [Fact]
    public async Task NotifyAsync_TellsAtMostTenMembers()
    {
        var ids = Enumerable.Range(1, 15).Select(number => $"member-{number}").ToArray();
        var notifications = new RecordingNotificationService();
        var service = new MentionService(new FakeMentionRepository(ids), notifications);

        await service.NotifyAsync(CreateAnswer(string.Concat(ids.Select(Mention))), "Chủ đề", [], CancellationToken.None);

        Assert.Equal(10, notifications.MentionedIds.Count);
    }

    private static string Mention(string userId)
    {
        return $"<a href=\"/members/{userId}\" data-type=\"mention\">@{userId}</a>";
    }

    private static Answer CreateAnswer(string bodyHtml)
    {
        return new Answer
        {
            Id = TestIds.Id(2),
            TopicId = TestIds.Id(1),
            AuthorId = "author",
            Author = new ApplicationUser { Id = "author", DisplayName = "Tác giả" },
            BodyHtml = bodyHtml
        };
    }

    private sealed class FakeMentionRepository(params string[] existingIds) : IMentionRepository
    {
        public Task<IReadOnlyList<MentionCandidateDto>> SearchAsync(Guid topicId, string viewerId, string keyword, int limit, CancellationToken cancellationToken) =>
            Task.FromResult<IReadOnlyList<MentionCandidateDto>>([]);

        public Task<IReadOnlyList<string>> GetExistingUserIdsAsync(IReadOnlyCollection<string> userIds, CancellationToken cancellationToken) =>
            Task.FromResult<IReadOnlyList<string>>(userIds.Where(existingIds.Contains).ToList());
    }

    private sealed class RecordingNotificationService : INotificationService
    {
        public List<string> MentionedIds { get; } = [];

        public Task AddMentionAsync(string recipientId, Guid topicId, Guid answerId, string authorName, string topicTitle, CancellationToken cancellationToken)
        {
            MentionedIds.Add(recipientId);
            return Task.CompletedTask;
        }

        public Task AddMediaReviewedAsync(string recipientId, Guid topicId, string topicTitle, MediaReviewOutcome outcome, bool isVideo, string? reason, CancellationToken cancellationToken) => Task.CompletedTask;
        public Task AddNewAnswerAsync(string recipientId, Guid topicId, Guid answerId, string answerAuthorId, string answerAuthorName, string topicTitle, CancellationToken cancellationToken) => Task.CompletedTask;
        public Task AddAcceptedAnswerAsync(string recipientId, Guid topicId, Guid answerId, string topicTitle, CancellationToken cancellationToken) => Task.CompletedTask;
        public Task AddUpvoteAsync(string recipientId, string voterId, string voterName, Guid topicId, Guid? answerId, string topicTitle, CancellationToken cancellationToken) => Task.CompletedTask;
        public Task AddNewFollowerAsync(string recipientId, string followerId, string followerName, CancellationToken cancellationToken) => Task.CompletedTask;
        public Task<NotificationPageDto> GetPageAsync(string userId, bool unreadOnly, int page, int pageSize, CancellationToken cancellationToken) => Task.FromResult(new NotificationPageDto([], page, pageSize, 0, 0, 0));
        public Task MarkAllReadAsync(string userId, CancellationToken cancellationToken) => Task.CompletedTask;
        public Task<bool> MarkReadAsync(Guid id, string userId, CancellationToken cancellationToken) => Task.FromResult(false);
    }
}
