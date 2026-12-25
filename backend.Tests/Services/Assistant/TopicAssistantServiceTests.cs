using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using TechForum.Api.Configuration;
using TechForum.Api.Dtos;
using TechForum.Api.Enums;
using TechForum.Api.Models;
using TechForum.Api.Services;
using TechForum.Api.Tests.Fakes;
using Xunit;

namespace TechForum.Api.Tests.Services;

public sealed class TopicAssistantServiceTests
{
    private readonly FakeModel model = new();
    private readonly Topic topic = new()
    {
        Id = Guid.NewGuid(), Title = "Lỗi N+1", Slug = "n-1", Summary = "Vì sao chậm", AuthorId = "author",
        BodyHtml = "<p>Dùng Include.</p><video src=\"https://cdn.example/cho-duyet.mp4\"></video>",
        Status = TopicStatus.Published, PublishedAtUtc = DateTimeOffset.UtcNow
    };

    [Fact]
    public async Task AskAsync_SendsThePostAndTheLastTurns_ButNoMediaAddress()
    {
        var history = Enumerable.Range(1, 5).Select(number => new AssistantTurnDto($"hỏi {number}", $"đáp {number}")).ToList();

        var result = await Create().AskAsync(topic.Id, "mai", new AskAssistantRequest(" Include là gì? ", history), default);

        Assert.True(result.Succeeded);
        Assert.Equal("Include là gì?", model.Question);
        Assert.Equal(["hỏi 3", "hỏi 4", "hỏi 5"], model.History.Select(turn => turn.Question));
        Assert.Contains("Dùng Include.", model.Instructions);
        Assert.DoesNotContain("cho-duyet.mp4", model.Instructions);
    }

    [Fact]
    public async Task AskAsync_CleansTheAnswerBeforeItIsShown()
    {
        model.Answer = "# Tóm lại\n\nDùng `Include` <script>alert(1)</script> [bấm](javascript:alert(1)) ![x](https://evil.example/a.png)";

        var reply = (await Create().AskAsync(topic.Id, "mai", new AskAssistantRequest("?"), default)).Value!;

        Assert.Contains("<h4>Tóm lại</h4>", reply.Html);
        Assert.Contains("<code>Include</code>", reply.Html);
        Assert.DoesNotContain("<script", reply.Html);
        Assert.DoesNotContain("javascript:", reply.Html);
        Assert.DoesNotContain("evil.example", reply.Html);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("   ")]
    public async Task AskAsync_RefusesAnEmptyQuestion_WithoutCallingTheModel(string? question)
    {
        var result = await Create().AskAsync(topic.Id, "mai", new AskAssistantRequest(question), default);

        Assert.Equal(ErrorType.Validation, result.Error);
        Assert.Equal(0, model.Calls);
    }

    [Fact]
    public async Task AskAsync_RefusesATooLongQuestion()
    {
        var result = await Create().AskAsync(topic.Id, "mai", new AskAssistantRequest(new string('a', 2_001)), default);

        Assert.Equal(ErrorType.Validation, result.Error);
    }

    [Fact]
    public async Task AskAsync_WhenTheModelCannotAnswer_SaysTryAgainLater()
    {
        model.Answer = null;

        var result = await Create().AskAsync(topic.Id, "mai", new AskAssistantRequest("Include là gì?"), default);

        Assert.Equal(ErrorType.Unavailable, result.Error);
    }

    [Fact]
    public async Task AskAsync_StopsOneMember_ThenTheWholeSite()
    {
        var service = Create(perDay: 2, sitePerDay: 3);
        var request = new AskAssistantRequest("Include là gì?");

        Assert.True((await service.AskAsync(topic.Id, "mai", request, default)).Succeeded);
        Assert.True((await service.AskAsync(topic.Id, "mai", request, default)).Succeeded);
        Assert.Equal(ErrorType.TooManyRequests, (await service.AskAsync(topic.Id, "mai", request, default)).Error);
        // Lần bị từ chối của Mai không được trừ vào lượt chung, nên trang vẫn còn đúng một lượt.
        Assert.True((await service.AskAsync(topic.Id, "hoang", request, default)).Succeeded);
        Assert.Equal(ErrorType.TooManyRequests, (await service.AskAsync(topic.Id, "lan", request, default)).Error);
        Assert.Equal(3, model.Calls);
    }

    [Fact]
    public async Task SummarizeAsync_CallsTheModelOnce_UntilThePostIsEdited()
    {
        var service = Create();

        await service.SummarizeAsync(topic.Id, "mai", false, default);
        await service.SummarizeAsync(topic.Id, "hoang", false, default);
        Assert.Equal(1, model.Calls);

        await service.SummarizeAsync(topic.Id, "hoang", true, default);
        Assert.Equal(2, model.Calls);

        topic.UpdatedAtUtc = DateTimeOffset.UtcNow;
        await service.SummarizeAsync(topic.Id, "mai", false, default);
        Assert.Equal(3, model.Calls);
    }

    [Fact]
    public async Task SummarizeAsync_DoesNotKeepAFailure()
    {
        var service = Create();
        model.Answer = null;
        Assert.False((await service.SummarizeAsync(topic.Id, "mai", false, default)).Succeeded);

        model.Answer = "- Dùng Include";
        Assert.True((await service.SummarizeAsync(topic.Id, "mai", false, default)).Succeeded);
    }

    [Fact]
    public async Task BothActions_RefuseAPostThatIsNotPublic()
    {
        var other = Guid.NewGuid();

        Assert.Equal(ErrorType.NotFound, (await Create().AskAsync(other, "mai", new AskAssistantRequest("?"), default)).Error);
        Assert.Equal(ErrorType.NotFound, (await Create().SummarizeAsync(other, "mai", false, default)).Error);
        Assert.Equal(0, model.Calls);
    }

    private TopicAssistantService Create(int perDay = 100, int sitePerDay = 100)
    {
        var limits = Options.Create(new AssistantOptions { PerMinute = 100, PerDay = perDay, SitePerDay = sitePerDay });
        return new TopicAssistantService(
            new OneTopic(topic), model, new AssistantRateLimiter(limits), TestMediaRules.CreateSanitizer(), new MemoryCache(new MemoryCacheOptions()));
    }

    private sealed class FakeModel : IAssistantModel
    {
        public bool IsConfigured => true;
        public string? Answer { get; set; } = "Là cách nạp dữ liệu liên quan.";
        public int Calls { get; private set; }
        public string Instructions { get; private set; } = string.Empty;
        public string Question { get; private set; } = string.Empty;
        public IReadOnlyList<AssistantTurnDto> History { get; private set; } = [];

        public Task<string?> AskAsync(string instructions, IReadOnlyList<AssistantTurnDto> history, string question, CancellationToken cancellationToken)
        {
            Calls++;
            Instructions = instructions;
            History = history;
            Question = question;
            return Task.FromResult(Answer);
        }
    }
}
