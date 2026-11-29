using TechForum.Api.Services;
using Xunit;

namespace TechForum.Api.Tests.Services;

public sealed class GeminiVerdictParserTests
{
    private static string Answer(string verdictJson) =>
        "{\"candidates\":[{\"content\":{\"parts\":[{\"text\":" + System.Text.Json.JsonSerializer.Serialize(verdictJson) + "}]},\"finishReason\":\"STOP\"}]}";

    [Fact]
    public void Parse_ReadsTheVerdictTheCategoriesAndTheReason()
    {
        var verdict = GeminiVerdictParser.Parse(Answer(
            "{\"verdict\":\"unsafe\",\"categories\":[\"violence\",\"none\"],\"confidence\":0.92,\"reason\":\"Có cảnh máu me.\"}"));

        Assert.Equal(MediaVerdictKind.Unsafe, verdict.Kind);
        Assert.Equal(0.92, verdict.Confidence);
        Assert.Equal(["violence"], verdict.Categories);
        Assert.Equal("Có cảnh máu me.", verdict.Reason);
    }

    [Fact]
    public void Parse_WhenTheServiceBlocksThePrompt_TreatsTheFileAsSuspicious()
    {
        var verdict = GeminiVerdictParser.Parse("{\"promptFeedback\":{\"blockReason\":\"PROHIBITED_CONTENT\"}}");

        Assert.Equal(MediaVerdictKind.Uncertain, verdict.Kind);
    }

    [Fact]
    public void Parse_AnEmptyAnswerStoppedForSafety_IsSuspicious()
    {
        var verdict = GeminiVerdictParser.Parse("{\"candidates\":[{\"finishReason\":\"SAFETY\"}]}");

        Assert.Equal(MediaVerdictKind.Uncertain, verdict.Kind);
    }

    [Theory]
    [InlineData("not json")]
    [InlineData("{\"candidates\":[]}")]
    public void Parse_ABrokenAnswer_IsUnavailable(string body)
    {
        Assert.Equal(MediaVerdictKind.Unavailable, GeminiVerdictParser.Parse(body).Kind);
    }

    [Fact]
    public void Parse_AVerdictWithoutAKnownValue_IsUnavailable()
    {
        var verdict = GeminiVerdictParser.Parse(Answer("{\"verdict\":\"maybe\",\"categories\":[],\"confidence\":1,\"reason\":\"\"}"));

        Assert.Equal(MediaVerdictKind.Unavailable, verdict.Kind);
    }
}
