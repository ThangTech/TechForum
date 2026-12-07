using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Routing;
using TechForum.Api.Filters;
using TechForum.Api.Localization;
using Xunit;

namespace TechForum.Api.Tests.Localization;

public sealed class EnglishTextTests
{
    [Theory]
    [InlineData(null, "vi")]
    [InlineData("", "vi")]
    [InlineData("en", "en")]
    [InlineData("en-US,en;q=0.9,vi;q=0.8", "en")]
    [InlineData("vi-VN,vi;q=0.9,en;q=0.8", "vi")]
    [InlineData("fr;q=1,en;q=0.5", "en")]
    [InlineData("en;q=0,vi", "vi")]
    [InlineData("de", "vi")]
    public void Parse_PicksTheSupportedLanguageWithTheHighestWeight(string? header, string expected)
    {
        Assert.Equal(expected, RequestLanguage.Parse(header));
    }

    [Fact]
    public void Translate_UsesTheExactSentence()
    {
        Assert.Equal("Answer not found", EnglishText.Translate("Không tìm thấy câu trả lời"));
    }

    [Fact]
    public void Translate_KeepsUserTextAndChoosesSingularOrPlural()
    {
        Assert.Equal("Your answer in “Học React” was accepted.",
            EnglishText.Translate("Câu trả lời của bạn trong “Học React” đã được chấp nhận."));
        Assert.Equal("1 minute", EnglishText.Translate("1 phút"));
        Assert.Equal("5 minutes", EnglishText.Translate("5 phút"));
    }

    [Fact]
    public void Translate_TranslatesTheNestedWaitTime()
    {
        Assert.Equal("Please wait 30 seconds before sending another answer.",
            EnglishText.Translate("Vui lòng chờ 30 giây rồi gửi câu trả lời tiếp."));
    }

    [Fact]
    public void Translate_BuildsTheDailyLimitSentenceFromItsParts()
    {
        var vietnamese = "Tài khoản mới được tối đa 3 bài trong 24 giờ. Bạn có thể đăng tiếp sau khoảng 2 giờ. " +
            "Giới hạn được nới khi tài khoản đủ 7 ngày hoặc có 50 điểm danh tiếng.";

        Assert.Equal(
            "New accounts are allowed at most 3 posts in 24 hours. You can post more in about 2 hours. " +
            "The limit is raised once the account is 7 days old or has 50 reputation points.",
            EnglishText.Translate(vietnamese));
    }

    [Fact]
    public void Translate_LowercasesAKindInsideASentence()
    {
        Assert.Equal("Your answer has been hidden", EnglishText.Translate("Câu trả lời của bạn đã bị ẩn"));
        Assert.Equal("An administrator reviewed the reports about your post in \"Học SQL\" and showed it again.",
            EnglishText.Translate("Quản trị viên đã xem xét báo cáo về bài viết trong \"Học SQL\" và hiển thị lại nội dung."));
    }

    [Fact]
    public void Translate_LeavesUnknownTextAsItIs()
    {
        Assert.Equal("Lý do quản trị viên tự viết", EnglishText.Translate("Lý do quản trị viên tự viết"));
        Assert.Equal("Hello", EnglishText.Translate("Hello"));
    }

    [Fact]
    public void Filter_TranslatesAProblemWhenTheRequestAsksForEnglish()
    {
        var problem = new ValidationProblemDetails(new Dictionary<string, string[]> { ["email"] = ["Vui lòng nhập email."] });
        var context = CreateContext(new BadRequestObjectResult(problem), "en-US,en;q=0.9");

        new ProblemMessageFilter().OnResultExecuting(context);

        Assert.Equal("Invalid data", problem.Title);
        Assert.Equal("Please enter your email.", problem.Detail);
        Assert.Equal(["Please enter your email."], problem.Errors["email"]);
    }

    [Fact]
    public void Filter_KeepsVietnameseByDefault()
    {
        var problem = new ProblemDetails { Title = "Không tìm thấy câu trả lời" };
        var context = CreateContext(new NotFoundObjectResult(problem), acceptLanguage: null);

        new ProblemMessageFilter().OnResultExecuting(context);

        Assert.Equal("Không tìm thấy câu trả lời", problem.Title);
    }

    private static ResultExecutingContext CreateContext(IActionResult result, string? acceptLanguage)
    {
        var httpContext = new DefaultHttpContext();
        if (acceptLanguage is not null)
        {
            httpContext.Request.Headers.AcceptLanguage = acceptLanguage;
        }
        return new ResultExecutingContext(
            new ActionContext(httpContext, new RouteData(), new ActionDescriptor()),
            new List<IFilterMetadata>(),
            result,
            controller: new object());
    }
}
