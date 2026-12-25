using Microsoft.Extensions.Options;
using TechForum.Api.Configuration;

namespace TechForum.Api.Services;

// Hỏi Gemini một ảnh hoặc một video ngắn có phù hợp với diễn đàn không. Tệp được gửi kèm thẳng trong yêu cầu (inline),
// câu trả lời bị ép theo khuôn JSON cố định và nhiệt độ 0 để kết quả ổn định.
public sealed class GeminiMediaModerator : IMediaModerator
{
    private const string Instructions = """
        You review images and short videos (frames and audio) uploaded to TechForum, a Vietnamese technology forum
        where members post screenshots and screen recordings of code, terminals, apps, websites and errors.
        Decide whether the file may be shown to the community.
        "unsafe" means the file clearly contains: nudity or sexual content (sexual), graphic violence, gore or serious
        injury (violence), self-harm (self_harm), use or sale of illegal drugs (drugs), hate symbols or hateful speech,
        also in the audio (hate), threats with weapons (weapons), or other shocking or disgusting content (shocking).
        Normal technical content is "safe": code, user interfaces, diagrams, terminal output, documents, people talking,
        and games or videos shown inside a screen recording without the content above.
        Use "uncertain" only when you really cannot tell. "confidence" is from 0 to 1 for your verdict.
        "categories" lists the matching categories, or ["none"].
        "reason" is one short sentence in Vietnamese explaining the verdict, without repeating offensive words.
        """;

    private static readonly object ResponseSchema = new
    {
        type = "OBJECT",
        properties = new
        {
            verdict = new { type = "STRING", @enum = new[] { "safe", "unsafe", "uncertain" } },
            categories = new
            {
                type = "ARRAY",
                items = new { type = "STRING", @enum = new[] { "sexual", "violence", "self_harm", "drugs", "hate", "weapons", "shocking", "none" } }
            },
            confidence = new { type = "NUMBER" },
            reason = new { type = "STRING" }
        },
        required = new[] { "verdict", "categories", "confidence", "reason" }
    };

    // Không để bộ lọc của Gemini chặn mất câu trả lời: chính việc phân loại nội dung xấu là việc cần làm ở đây.
    private static readonly object[] SafetySettings =
    [
        new { category = "HARM_CATEGORY_HARASSMENT", threshold = "BLOCK_NONE" },
        new { category = "HARM_CATEGORY_HATE_SPEECH", threshold = "BLOCK_NONE" },
        new { category = "HARM_CATEGORY_SEXUALLY_EXPLICIT", threshold = "BLOCK_NONE" },
        new { category = "HARM_CATEGORY_DANGEROUS_CONTENT", threshold = "BLOCK_NONE" }
    ];

    private readonly GeminiClient gemini;
    private readonly GeminiOptions settings;

    public GeminiMediaModerator(GeminiClient gemini, IOptions<GeminiOptions> options)
    {
        this.gemini = gemini;
        settings = options.Value;
    }

    public bool IsConfigured => settings.IsConfigured;

    public async Task<MediaVerdict> CheckAsync(byte[] content, string mimeType, bool isVideo, CancellationToken cancellationToken)
    {
        if (!settings.IsConfigured) return MediaVerdict.Unavailable("Chưa cấu hình dịch vụ kiểm duyệt tự động.");
        if (content.Length > settings.MaxInlineBytes) return MediaVerdict.Unavailable("Tệp quá lớn để kiểm duyệt tự động.");

        var timeoutSeconds = isVideo ? settings.VideoTimeoutSeconds : settings.ImageTimeoutSeconds;
        var response = await gemini.SendAsync(CreateBody(content, mimeType, isVideo), timeoutSeconds, cancellationToken);
        return response.Json is null ? MediaVerdict.Unavailable(response.Error!) : GeminiVerdictParser.Parse(response.Json);
    }

    private static object CreateBody(byte[] content, string mimeType, bool isVideo)
    {
        return new
        {
            systemInstruction = new { parts = new[] { new { text = Instructions } } },
            contents = new[]
            {
                new
                {
                    role = "user",
                    parts = new object[]
                    {
                        new { inlineData = new { mimeType, data = Convert.ToBase64String(content) } },
                        new { text = isVideo ? "Review this video, including its audio." : "Review this image." }
                    }
                }
            },
            generationConfig = new
            {
                temperature = 0,
                maxOutputTokens = 400,
                responseMimeType = "application/json",
                responseSchema = ResponseSchema
            },
            safetySettings = SafetySettings
        };
    }
}
