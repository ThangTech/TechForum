using TechForum.Api.Data.Repositories;
using TechForum.Api.Dtos;

namespace TechForum.Api.Services;

// Tìm câu hỏi đã có giống với tiêu đề đang gõ, để người hỏi đọc câu trả lời có sẵn thay vì hỏi lại.
public sealed class SimilarQuestionService : ISimilarQuestionService
{
    private const int ResultLimit = 5;
    private const int CandidateLimit = 50;
    // Trùng một từ (ví dụ chỉ "react") thì chưa đủ để coi là giống.
    private const int MinSharedWords = 2;
    private const double MinSharedRatio = 0.5;

    private readonly ISimilarQuestionRepository repository;

    public SimilarQuestionService(ISimilarQuestionRepository repository)
    {
        this.repository = repository;
    }

    public async Task<IReadOnlyList<SimilarQuestionDto>> FindAsync(string? title, CancellationToken cancellationToken)
    {
        var words = QuestionTitleWords.Split(title);
        if (words.Count < MinSharedWords)
        {
            return [];
        }

        // Database tìm từ trong cả nội dung bài nên kết quả còn rộng; ở đây chỉ giữ câu có tiêu đề giống.
        var candidates = await repository.GetCandidatesAsync(words.ToList(), CandidateLimit, cancellationToken);
        return candidates
            .Select(question => new { Question = question, SharedWords = CountSharedWords(words, question.Title) })
            .Where(item => item.SharedWords >= MinSharedWords && item.SharedWords >= words.Count * MinSharedRatio)
            .OrderByDescending(item => item.SharedWords)
            .ThenByDescending(item => item.Question.IsSolved)
            .ThenByDescending(item => item.Question.AnswerCount)
            .Take(ResultLimit)
            .Select(item => item.Question)
            .ToList();
    }

    private static int CountSharedWords(HashSet<string> words, string title)
    {
        return QuestionTitleWords.Split(title).Count(words.Contains);
    }
}
