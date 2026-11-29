using TechForum.Api.Services;
using Xunit;

namespace TechForum.Api.Tests.Services;

public sealed class MediaVerdictTests
{
    [Theory]
    [InlineData(MediaVerdictKind.Safe, 0.95, true, false)]
    [InlineData(MediaVerdictKind.Safe, 0.6, false, false)] // an toàn nhưng chưa đủ chắc: người duyệt
    [InlineData(MediaVerdictKind.Unsafe, 0.9, false, true)]
    [InlineData(MediaVerdictKind.Unsafe, 0.7, false, false)] // nghi vi phạm: người duyệt, không tự gỡ
    [InlineData(MediaVerdictKind.Uncertain, 0.9, false, false)]
    [InlineData(MediaVerdictKind.Unavailable, 0, false, false)]
    public void VideoRules_ActOnlyWhenTheMachineIsSure(MediaVerdictKind kind, double confidence, bool approves, bool removes)
    {
        var verdict = new MediaVerdict(kind, confidence, [], "");

        Assert.Equal(approves, verdict.ApprovesVideo);
        Assert.Equal(removes, verdict.RemovesVideo);
    }

    [Theory]
    [InlineData(MediaVerdictKind.Safe, 0.6, true)]
    [InlineData(MediaVerdictKind.Uncertain, 0.9, false)]
    [InlineData(MediaVerdictKind.Unsafe, 0.6, false)]
    public void AllowsImage_OnlyWhenTheMachineSaysItIsSafe(MediaVerdictKind kind, double confidence, bool allowed)
    {
        Assert.Equal(allowed, new MediaVerdict(kind, confidence, [], "").AllowsImage);
    }

    [Fact]
    public void Describe_GivesTheAdministratorAShortVietnameseNote()
    {
        var note = new MediaVerdict(MediaVerdictKind.Uncertain, 0.6, ["violence"], "Có cảnh đánh nhau.").Describe();

        Assert.Contains("không chắc", note);
        Assert.Contains("bạo lực", note);
        Assert.Contains("Có cảnh đánh nhau.", note);
    }
}
