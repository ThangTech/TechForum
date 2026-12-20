using TechForum.Api.Data.Repositories;
using TechForum.Api.Models;
using TechForum.Api.Services;
using TechForum.Api.Tests.Fakes;
using Xunit;

namespace TechForum.Api.Tests.Services;

public sealed class NotificationServiceTests
{
    private static readonly DateTimeOffset CurrentTime =
        new(2026, 10, 4, 5, 0, 0, TimeSpan.Zero);

    [Fact]
    public async Task AddNewAnswerAsync_CreatesStableNotificationAndSaves()
    {
        var repository = new FakeNotificationRepository();
        var service = new NotificationService(repository, new FixedTimeProvider(CurrentTime), FixedLanguageText.Vietnamese);

        await service.AddNewAnswerAsync(
            "topic-author",
            TestIds.Id(12),
            TestIds.Id(35),
            "member-b",
            "Thành viên B",
            "Cách tối ưu React",
            CancellationToken.None);

        var notification = Assert.Single(repository.Added);
        Assert.Equal("topic-author", notification.UserId);
        Assert.Equal("new-answer", notification.Type);
        Assert.Equal("Thành viên B đã trả lời trong “Cách tối ưu React”.", notification.Message);
        Assert.Equal($"/topics/{TestIds.Id(12)}#answer-{TestIds.Id(35)}", notification.Link);
        Assert.Equal($"new-answer:{TestIds.Id(12)}:{TestIds.Id(35)}", notification.SourceKey);
        Assert.Equal(CurrentTime, notification.CreatedAtUtc);
        Assert.Equal(1, repository.SaveCount);
    }

    [Fact]
    public async Task AddNewAnswerAsync_WhenSourceExists_DoesNotSaveAgain()
    {
        var repository = new FakeNotificationRepository { ShouldAdd = false };
        var service = new NotificationService(repository, new FixedTimeProvider(CurrentTime), FixedLanguageText.Vietnamese);

        await service.AddNewAnswerAsync(
            "topic-author", TestIds.Id(12), TestIds.Id(35), "member-b", "Thành viên B", "Chủ đề", CancellationToken.None);

        Assert.Empty(repository.Added);
        Assert.Equal(0, repository.SaveCount);
    }

    [Fact]
    public async Task GetPageAsync_InEnglish_TranslatesTheSavedVietnameseText()
    {
        var repository = new FakeNotificationRepository();
        var service = new NotificationService(repository, new FixedTimeProvider(CurrentTime), FixedLanguageText.English);
        await service.AddNewFollowerAsync("member", "follower", "Một thành viên", CancellationToken.None);
        repository.Page = repository.Added;

        var page = await service.GetPageAsync("member", false, 1, 20, CancellationToken.None);

        var notification = Assert.Single(page.Items);
        Assert.Equal("New follower", notification.Title);
        Assert.Equal("A member followed you.", notification.Message);
    }

    [Fact]
    public async Task AddUpvoteAsync_GroupsUnreadVotesAndCountsEachPersonOnce()
    {
        var repository = new FakeNotificationRepository();
        var service = new NotificationService(repository, new FixedTimeProvider(CurrentTime), FixedLanguageText.English);

        await UpvoteAsync(service, "a", "An");
        await UpvoteAsync(service, "b", "Bình");
        await UpvoteAsync(service, "c", "Chi");
        await UpvoteAsync(service, "a", "An");

        var notification = Assert.Single(repository.Added);
        Assert.Equal("Chi và 2 người khác đã bình chọn tốt cho “Học SQL”.", notification.Message);
        repository.Page = repository.Added;
        var page = await service.GetPageAsync("author", false, 1, 20, CancellationToken.None);
        Assert.Equal("Chi and 2 others upvoted “Học SQL”.", page.Items[0].Message);
    }

    [Fact]
    public async Task AddUpvoteAsync_AfterReading_StartsANewGroupWithoutRepeatingOldVoters()
    {
        var repository = new FakeNotificationRepository();
        var service = new NotificationService(repository, new FixedTimeProvider(CurrentTime), FixedLanguageText.Vietnamese);
        await UpvoteAsync(service, "a", "An");
        repository.Added[0].ReadAtUtc = CurrentTime;

        await UpvoteAsync(service, "a", "An");
        await UpvoteAsync(service, "b", "Bình");

        Assert.Equal(2, repository.Added.Count);
        Assert.Equal("Bình đã bình chọn tốt cho “Học SQL”.", repository.Added[1].Message);
    }

    [Fact]
    public async Task AddNewAnswerAsync_GroupLinksToTheNewestAnswer()
    {
        var repository = new FakeNotificationRepository();
        var service = new NotificationService(repository, new FixedTimeProvider(CurrentTime), FixedLanguageText.Vietnamese);

        await service.AddNewAnswerAsync("author", TestIds.Id(1), TestIds.Id(2), "a", "An", "Học SQL", CancellationToken.None);
        await service.AddNewAnswerAsync("author", TestIds.Id(1), TestIds.Id(3), "b", "Bình", "Học SQL", CancellationToken.None);

        var notification = Assert.Single(repository.Added);
        Assert.Equal("Bình và 1 người khác đã trả lời trong “Học SQL”.", notification.Message);
        Assert.Equal($"/topics/{TestIds.Id(1)}#answer-{TestIds.Id(3)}", notification.Link);
    }

    private static Task UpvoteAsync(NotificationService service, string voterId, string voterName)
    {
        return service.AddUpvoteAsync("author", voterId, voterName, TestIds.Id(1), null, "Học SQL", CancellationToken.None);
    }

    private sealed class FixedTimeProvider(DateTimeOffset currentTime) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => currentTime;
    }

    private sealed class FakeNotificationRepository : INotificationRepository
    {
        public bool ShouldAdd { get; init; } = true;
        public List<Notification> Added { get; } = [];
        public int SaveCount { get; private set; }
        public List<Notification> Page { get; set; } = [];

        public Task<NotificationPage> GetPageAsync(
            string userId,
            bool unreadOnly,
            int page,
            int pageSize,
            CancellationToken cancellationToken) =>
            Task.FromResult(new NotificationPage(Page, Page.Count, 0));

        public Task<bool> AddIfMissingAsync(
            Notification notification,
            CancellationToken cancellationToken)
        {
            if (ShouldAdd) Added.Add(notification);
            return Task.FromResult(ShouldAdd);
        }

        public Task<Notification?> GetUnreadGroupAsync(string userId, string groupKey, CancellationToken cancellationToken) =>
            Task.FromResult(Added.LastOrDefault(item => item.UserId == userId && item.GroupKey == groupKey && item.ReadAtUtc is null));

        public Task<bool> HasActorAsync(string userId, string groupKey, string actorId, CancellationToken cancellationToken) =>
            Task.FromResult(Added.Any(item => item.UserId == userId && item.GroupKey == groupKey &&
                item.Actors.Any(actor => actor.UserId == actorId)));

        public Task MarkAllReadAsync(string userId, DateTimeOffset now, CancellationToken cancellationToken) => Task.CompletedTask;

        public Task<Notification?> GetUnreadAsync(
            Guid id,
            string userId,
            CancellationToken cancellationToken) =>
            Task.FromResult<Notification?>(null);

        public Task SaveChangesAsync(CancellationToken cancellationToken)
        {
            SaveCount++;
            return Task.CompletedTask;
        }
    }
}
