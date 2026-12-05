using TechForum.Api.Services;
using Xunit;

namespace TechForum.Api.Tests.Services;

public sealed class HtmlExcerptTests
{
    [Fact]
    public void Create_KeepsOnlyTheTextWithSpacesBetweenBlocks()
    {
        Assert.Equal("Bước 1 Bước 2 & xong", HtmlExcerpt.Create("<p>Bước 1</p><p>Bước   2 &amp; xong</p>", 100));
    }

    [Fact]
    public void Create_CutsLongTextAtAWord()
    {
        var result = HtmlExcerpt.Create("<p>một hai ba bốn năm sáu bảy tám</p>", 15);

        Assert.Equal("một hai ba bốn…", result);
    }

    [Theory]
    [InlineData("<p><img src=\"a.png\" alt=\"\"></p>", "[Ảnh]")]
    [InlineData("<p></p>", "")]
    public void Create_WithoutText_SaysWhetherThereIsAnImage(string html, string expected)
    {
        Assert.Equal(expected, HtmlExcerpt.Create(html, 100));
    }
}
