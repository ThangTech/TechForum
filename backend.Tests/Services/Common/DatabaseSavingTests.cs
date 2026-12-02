using Microsoft.AspNetCore.Http;
using TechForum.Api.Data;
using TechForum.Api.Services;
using Xunit;

namespace TechForum.Api.Tests.Services;

// Những phần giúp Azure SQL được ngủ: việc nền chờ database thức sẵn, lượt xem gom lại, bộ nhớ đệm bị xóa khi có ghi.
public sealed class DatabaseSavingTests
{
    private readonly ManualClock clock = new(DateTimeOffset.Parse("2026-12-02T00:00:00Z"));

    [Fact]
    public void Job_WaitsWhileTheDatabaseIsAsleep()
    {
        var job = new CountingJob(new DatabaseActivity(clock), clock);

        Assert.False(job.ShouldRun(clock.GetUtcNow()));
    }

    [Fact]
    public void Job_RunsWhenARequestJustUsedTheDatabase()
    {
        var activity = new DatabaseActivity(clock);
        var job = new CountingJob(activity, clock);

        activity.Touch();
        clock.Advance(TimeSpan.FromMinutes(5));

        Assert.True(job.ShouldRun(clock.GetUtcNow()));
    }

    [Fact]
    public void Job_TreatsTheDatabaseAsAsleepHalfAnHourAfterTheLastQuery()
    {
        var activity = new DatabaseActivity(clock);
        var job = new CountingJob(activity, clock);

        activity.Touch();
        clock.Advance(TimeSpan.FromMinutes(31));

        Assert.False(job.ShouldRun(clock.GetUtcNow()));
    }

    [Fact]
    public void Job_WakesTheDatabaseOnlyAfterWaitingTooLong()
    {
        var job = new CountingJob(new DatabaseActivity(clock), clock);

        clock.Advance(TimeSpan.FromDays(7));

        Assert.True(job.ShouldRun(clock.GetUtcNow()));
    }

    [Fact]
    public void ViewBuffer_CountsAVisitorOncePerDayAndTopic()
    {
        var buffer = new TopicViewBuffer();
        var topic = Guid.NewGuid();
        var day = DateOnly.FromDateTime(clock.GetUtcNow().UtcDateTime);

        buffer.Add(new PendingTopicView(topic, "visitor", day, clock.GetUtcNow()));
        buffer.Add(new PendingTopicView(topic, "visitor", day, clock.GetUtcNow().AddMinutes(5)));
        buffer.Add(new PendingTopicView(topic, "other", day, clock.GetUtcNow()));

        Assert.Equal(2, buffer.Count);
        Assert.Equal(2, buffer.TakeAll().Count);
        Assert.Equal(0, buffer.Count);
    }

    [Fact]
    public void ViewBuffer_KeepsViewsThatCouldNotBeSaved()
    {
        var buffer = new TopicViewBuffer();
        buffer.Add(new PendingTopicView(Guid.NewGuid(), "visitor", DateOnly.MinValue, clock.GetUtcNow()));

        var taken = buffer.TakeAll();
        buffer.Restore(taken);

        Assert.Equal(1, buffer.Count);
    }

    [Fact]
    public void RecordView_DoesNotTouchTheDatabase()
    {
        var buffer = new TopicViewBuffer();
        // Repository null: nếu service chạm database thì test này sẽ lỗi.
        var service = new TopicEngagementService(null!, buffer, clock);

        service.RecordView(Guid.NewGuid(), "guest:abc");

        Assert.Equal(1, buffer.Count);
    }

    [Theory]
    [InlineData("POST", "/api/topics/1/answers", 201, true)]
    [InlineData("PUT", "/api/topics/1/vote", 200, true)]
    [InlineData("DELETE", "/api/topics/1", 204, true)]
    [InlineData("GET", "/api/topics", 200, false)]
    [InlineData("POST", "/api/topics/1/answers", 400, false)]
    [InlineData("POST", "/api/auth/refresh", 200, false)]
    [InlineData("POST", "/api/topics/1/view", 202, false)]
    [InlineData("POST", "/api/media/images", 201, false)]
    public async Task Eviction_FollowsWritesThatChangePublicContent(string method, string path, int status, bool evicts)
    {
        var cache = new CountingCache();
        var middleware = new PublicCacheEvictionMiddleware(context =>
        {
            context.Response.StatusCode = status;
            return Task.CompletedTask;
        });
        var context = new DefaultHttpContext();
        context.Request.Method = method;
        context.Request.Path = path;

        await middleware.InvokeAsync(context, cache);

        Assert.Equal(evicts ? 1 : 0, cache.Evictions);
    }

    private sealed class CountingJob(DatabaseActivity activity, TimeProvider clock) : DatabaseFriendlyJob(activity, clock)
    {
        protected override TimeSpan Interval => TimeSpan.FromDays(1);
        protected override Task RunOnceAsync(CancellationToken cancellationToken) => Task.CompletedTask;
    }

    private sealed class CountingCache : IPublicCache
    {
        public int Evictions { get; private set; }

        public Task EvictAsync(CancellationToken cancellationToken)
        {
            Evictions++;
            return Task.CompletedTask;
        }
    }

    private sealed class ManualClock(DateTimeOffset now) : TimeProvider
    {
        private DateTimeOffset current = now;

        public override DateTimeOffset GetUtcNow() => current;

        public void Advance(TimeSpan by) => current += by;
    }
}
