using System.ComponentModel.DataAnnotations;
using TechForum.Api.Dtos;
using Xunit;

namespace TechForum.Api.Tests.Services;

// [ApiController] trả 400 khi query sai; các test này gọi đúng bộ kiểm tra mà ASP.NET Core dùng.
public sealed class QueryValidationTests
{
    [Fact]
    public void PageQuery_AcceptsOneToFiftyItemsFromPageOne()
    {
        Assert.True(IsValid(new PageQuery()));
        Assert.False(IsValid(new PageQuery { Page = 0 }));
        Assert.False(IsValid(new PageQuery { PageSize = 0 }));
        Assert.False(IsValid(new PageQuery { PageSize = 51 }));
    }

    [Fact]
    public void Queries_KeepTheirOwnDefaultPageSize()
    {
        Assert.Equal(10, new BookmarkQuery().PageSize);
        Assert.Equal(10, new NotificationQuery().PageSize);
        Assert.Equal(10, new MyReportQuery().PageSize);
        Assert.Equal(20, new AdminReportQuery().PageSize);
        Assert.Equal("pending", new AdminReportQuery().Status);
    }

    [Theory]
    [InlineData("oldest", true)]
    [InlineData("score", true)]
    [InlineData("newest", false)]
    public void AnswerQuery_ChecksTheSort(string sort, bool valid)
    {
        Assert.Equal(valid, IsValid(new AnswerQuery { Sort = sort }));
    }

    [Fact]
    public void AnswerQuery_RefusesAnEmptyAnswerId()
    {
        Assert.False(IsValid(new AnswerQuery { AroundAnswerId = Guid.Empty }));
    }

    [Theory]
    [InlineData(null, null, true)]
    [InlineData("Locked", "member", true)]
    [InlineData("banned", null, false)]
    [InlineData(null, "owner", false)]
    public void AdminAccountQuery_ChecksStatusAndRole(string? status, string? role, bool valid)
    {
        Assert.Equal(valid, IsValid(new AdminAccountQuery { Status = status, Role = role }));
    }

    [Theory]
    [InlineData("accepted", true)]
    [InlineData("", true)]
    [InlineData("closed", false)]
    public void ReportQueries_CheckTheStatus(string status, bool valid)
    {
        Assert.Equal(valid, IsValid(new AdminReportQuery { Status = status }));
        Assert.Equal(valid, IsValid(new MyReportQuery { Status = status }));
    }

    [Theory]
    [InlineData(null, true)]
    [InlineData("latest", true)]
    [InlineData("top", true)]
    [InlineData("hot", false)]
    public void MemberAnswerQuery_ChecksTheSort(string? sort, bool valid)
    {
        Assert.Equal(valid, IsValid(new MemberAnswerQuery { Sort = sort }));
        Assert.Equal(10, new MemberAnswerQuery().PageSize);
    }

    [Theory]
    [InlineData(null, 20, true)]
    [InlineData("week", 1, true)]
    [InlineData("ALL", 50, true)]
    [InlineData("year", 20, false)]
    [InlineData("day", 0, false)]
    [InlineData("day", 51, false)]
    public void RankingQuery_ChecksThePeriodAndTheLimit(string? period, int limit, bool valid)
    {
        Assert.Equal(valid, IsValid(new RankingQuery { Period = period, Limit = limit }));
        Assert.Equal(valid, IsValid(new TopicRankingQuery { Period = period, Limit = limit }));
    }

    [Theory]
    [InlineData(1, true)]
    [InlineData(20, true)]
    [InlineData(0, false)]
    [InlineData(21, false)]
    public void AuthorSuggestionQuery_ChecksTheLimit(int limit, bool valid)
    {
        Assert.Equal(valid, IsValid(new AuthorSuggestionQuery { Limit = limit }));
        Assert.Equal(12, new AuthorSuggestionQuery().Limit);
    }

    [Theory]
    [InlineData(7, true)]
    [InlineData(30, true)]
    [InlineData(90, true)]
    [InlineData(14, false)]
    [InlineData(0, false)]
    public void CreatorRangeQuery_OnlyTakesTheOfferedRanges(int days, bool valid)
    {
        Assert.Equal(valid, IsValid(new CreatorRangeQuery { Days = days }));
        Assert.Equal(valid, IsValid(new CreatorTopicQuery { Days = days }));
        Assert.Equal(30, new CreatorRangeQuery().Days);
    }

    [Theory]
    [InlineData(null, true)]
    [InlineData("Views", true)]
    [InlineData("bookmarks", true)]
    [InlineData("score", false)]
    [InlineData("1", false)]
    public void CreatorTopicQuery_ChecksTheSort(string? sort, bool valid)
    {
        Assert.Equal(valid, IsValid(new CreatorTopicQuery { Sort = sort }));
        Assert.False(IsValid(new CreatorTopicQuery { PageSize = 51 }));
        Assert.Equal(10, new CreatorTopicQuery().PageSize);
    }

    [Fact]
    public void TopicRankingQuery_RefusesAnEmptyCategoryId()
    {
        Assert.False(IsValid(new TopicRankingQuery { CategoryId = Guid.Empty }));
        Assert.True(IsValid(new TopicRankingQuery { CategoryId = Guid.NewGuid() }));
    }

    [Theory]
    [InlineData(null, true)]
    [InlineData("draft", true)]
    [InlineData("published", true)]
    [InlineData("pending", true)]
    [InlineData("deleted", false)]
    [InlineData("Draft", false)]
    public void TopicQuery_ChecksTheStatusOfOwnPosts(string? status, bool valid)
    {
        Assert.Equal(valid, IsValid(new TopicQuery { Status = status }));
    }

    [Theory]
    [InlineData("draft", TechForum.Api.Enums.TopicStatus.Draft)]
    [InlineData("published", TechForum.Api.Enums.TopicStatus.Published)]
    [InlineData("pending", TechForum.Api.Enums.TopicStatus.AwaitingReview)]
    public void TopicStatusNames_ReadsBackWhatTheApiWrites(string name, TechForum.Api.Enums.TopicStatus status)
    {
        Assert.Equal(status, TechForum.Api.Services.TopicStatusNames.FromApi(name));
        Assert.Equal(name, TechForum.Api.Services.TopicStatusNames.ToApi(status));
        Assert.Null(TechForum.Api.Services.TopicStatusNames.FromApi(null));
    }

    [Fact]
    public void QuestionHighlightQuery_ChecksThePeriodAndTheLimit()
    {
        Assert.True(IsValid(new QuestionHighlightQuery()));
        Assert.False(IsValid(new QuestionHighlightQuery { PeriodDays = 6 }));
        Assert.False(IsValid(new QuestionHighlightQuery { Limit = 11 }));
    }

    private static bool IsValid(object query)
    {
        return Validator.TryValidateObject(query, new ValidationContext(query), new List<ValidationResult>(), validateAllProperties: true);
    }
}
