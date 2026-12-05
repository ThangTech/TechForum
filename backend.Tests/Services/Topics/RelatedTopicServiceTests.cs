using Microsoft.AspNetCore.Mvc;
using TechForum.Api.Controllers;
using TechForum.Api.Data.Repositories;
using TechForum.Api.Dtos;
using TechForum.Api.Enums;
using TechForum.Api.Services;
using Xunit;

namespace TechForum.Api.Tests.Services;

public sealed class RelatedTopicServiceTests
{
    [Fact]
    public async Task GetPublicRelatedAsync_WhenSourceUnavailable_ReturnsNull()
    {
        var service = new RelatedTopicService(new FakeRepository(), TimeProvider.System);

        Assert.Null(await service.GetPublicRelatedAsync(TestIds.Id(1), CancellationToken.None));
    }

    [Fact]
    public async Task GetPublicRelatedAsync_WithNoMatches_ReturnsEmptyList()
    {
        var service = new RelatedTopicService(new FakeRepository { Items = [] }, TimeProvider.System);

        Assert.Empty((await service.GetPublicRelatedAsync(TestIds.Id(1), CancellationToken.None))!);
    }

    [Theory]
    [InlineData(TopicType.Article, "article")]
    [InlineData(TopicType.Question, "question")]
    public async Task GetPublicRelatedAsync_MapsPublicPreviewAndRequestsFiveItems(TopicType type, string expectedType)
    {
        var publishedAt = new DateTimeOffset(2026, 10, 21, 1, 0, 0, TimeSpan.Zero);
        var repository = new FakeRepository
        {
            Items = [new RelatedTopicData(TestIds.Id(2), "Nội dung liên quan", "Tóm tắt công khai", type,
                TestIds.Id(3), "Frontend", "frontend", "member", "Thành viên", publishedAt, 2, true, 120, 7)]
        };
        var service = new RelatedTopicService(repository, TimeProvider.System);

        var result = Assert.Single((await service.GetPublicRelatedAsync(TestIds.Id(1), CancellationToken.None))!);

        Assert.Equal(5, repository.RequestedLimit);
        Assert.Equal(TestIds.Id(1), repository.RequestedTopicId);
        Assert.Equal(expectedType, result.Type);
        Assert.Equal(new TopicCategoryDto(TestIds.Id(3), "Frontend", "frontend"), result.Category);
        Assert.Equal(new TopicAuthorDto("member", "Thành viên"), result.Author);
        Assert.Equal(publishedAt, result.PublishedAtUtc);
        Assert.Equal(2, result.SharedTagCount);
        Assert.True(result.IsSameCategory);
        Assert.Equal(120, result.ViewCount);
        Assert.Equal(7, result.Score);
        Assert.False(result.ScoreHidden);
    }

    [Fact]
    public async Task GetPublicRelatedAsync_HidesTheScoreOfANewPost()
    {
        var publishedAt = new DateTimeOffset(2026, 12, 5, 8, 0, 0, TimeSpan.Zero);
        var repository = new FakeRepository
        {
            Items = [new RelatedTopicData(TestIds.Id(2), "Bài mới", "Tóm tắt", TopicType.Article,
                TestIds.Id(3), "Frontend", "frontend", "member", "Thành viên", publishedAt, 1, true, 3, 4)]
        };
        var service = new RelatedTopicService(repository, new FixedTimeProvider(publishedAt.AddHours(1)));

        var result = Assert.Single((await service.GetPublicRelatedAsync(TestIds.Id(1), CancellationToken.None))!);

        Assert.Equal(0, result.Score);
        Assert.True(result.ScoreHidden);
    }

    [Fact]
    public async Task Controller_WhenSourceUnavailable_ReturnsNotFoundProblem()
    {
        var controller = new RelatedTopicsController(new RelatedTopicService(new FakeRepository(), TimeProvider.System));

        var response = await controller.Get(TestIds.Id(1), CancellationToken.None);

        var result = Assert.IsType<NotFoundObjectResult>(response.Result);
        Assert.Equal(404, Assert.IsType<ProblemDetails>(result.Value).Status);
    }

    private sealed class FakeRepository : IRelatedTopicRepository
    {
        public IReadOnlyList<RelatedTopicData>? Items { get; init; }
        public Guid RequestedTopicId { get; private set; }
        public int RequestedLimit { get; private set; }

        public Task<IReadOnlyList<RelatedTopicData>?> GetPublicRelatedAsync(
            Guid topicId, int limit, CancellationToken cancellationToken)
        {
            RequestedTopicId = topicId;
            RequestedLimit = limit;
            return Task.FromResult(Items);
        }
    }

    private sealed class FixedTimeProvider(DateTimeOffset now) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => now;
    }
}
