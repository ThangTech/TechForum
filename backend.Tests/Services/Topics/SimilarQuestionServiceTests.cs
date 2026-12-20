using TechForum.Api.Data.Repositories;
using TechForum.Api.Dtos;
using TechForum.Api.Services;
using Xunit;

namespace TechForum.Api.Tests.Services;

public sealed class SimilarQuestionServiceTests
{
    [Fact]
    public void Split_DropsCommonWordsAndAccents_AndKeepsTechnologyNames()
    {
        var words = QuestionTitleWords.Split("Làm thế nào để dùng Node.js với C# và ASP.NET Core?");

        Assert.Equal(["node.js", "c#", "asp.net", "core"], words);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("React là gì?")]
    public async Task FindAsync_WithTooFewWords_DoesNotAskTheDatabase(string? title)
    {
        var repository = new FakeRepository();

        Assert.Empty(await new SimilarQuestionService(repository).FindAsync(title, CancellationToken.None));
        Assert.Null(repository.RequestedWords);
    }

    [Fact]
    public async Task FindAsync_KeepsOnlyQuestionsWithASimilarTitle()
    {
        var repository = new FakeRepository
        {
            Items =
            [
                Question(1, "Học React nên bắt đầu từ đâu?"),
                Question(2, "Sua loi CORS khi goi API"),
                Question(3, "Triển khai Docker lên máy chủ")
            ]
        };

        var result = await new SimilarQuestionService(repository).FindAsync("Lỗi CORS khi gọi API từ React", CancellationToken.None);

        Assert.Equal(TestIds.Id(2), Assert.Single(result).Id);
    }

    [Fact]
    public async Task FindAsync_PutsTheClosestThenSolvedQuestionsFirst_AndReturnsFive()
    {
        var items = Enumerable.Range(1, 6).Select(number => Question(number, "Lỗi CORS")).ToList();
        items.Add(Question(7, "Lỗi CORS", isSolved: true));
        items.Add(Question(8, "Lỗi CORS API"));
        var repository = new FakeRepository { Items = items };

        var result = await new SimilarQuestionService(repository).FindAsync("Lỗi CORS API", CancellationToken.None);

        Assert.Equal(5, result.Count);
        Assert.Equal(TestIds.Id(8), result[0].Id);
        Assert.Equal(TestIds.Id(7), result[1].Id);
    }

    private static SimilarQuestionDto Question(int id, string title, bool isSolved = false)
    {
        return new SimilarQuestionDto(TestIds.Id(id), title, 0, isSolved);
    }

    private sealed class FakeRepository : ISimilarQuestionRepository
    {
        public IReadOnlyList<SimilarQuestionDto> Items { get; init; } = [];
        public IReadOnlyList<string>? RequestedWords { get; private set; }

        public Task<IReadOnlyList<SimilarQuestionDto>> GetCandidatesAsync(
            IReadOnlyList<string> words,
            int limit,
            CancellationToken cancellationToken)
        {
            RequestedWords = words;
            return Task.FromResult(Items);
        }
    }
}
