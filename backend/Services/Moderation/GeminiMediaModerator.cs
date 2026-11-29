using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Options;
using TechForum.Api.Configuration;

namespace TechForum.Api.Services;

// Hỏi Gemini một ảnh hoặc một video ngắn có phù hợp với diễn đàn không. Tệp được gửi kèm thẳng trong yêu cầu (inline),
// câu trả lời bị ép theo khuôn JSON cố định và nhiệt độ 0 để kết quả ổn định. Khóa chỉ nằm ở server.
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

    private readonly HttpClient httpClient;
    private readonly IOptions<GeminiOptions> options;
    private readonly ILogger<GeminiMediaModerator> logger;

    public GeminiMediaModerator(HttpClient httpClient, IOptions<GeminiOptions> options, ILogger<GeminiMediaModerator> logger)
    {
        this.httpClient = httpClient;
        this.options = options;
        this.logger = logger;
    }

    public bool IsConfigured => options.Value.IsConfigured;

    public async Task<MediaVerdict> CheckAsync(byte[] content, string mimeType, bool isVideo, CancellationToken cancellationToken)
    {
        var settings = options.Value;
        if (!settings.IsConfigured) return MediaVerdict.Unavailable("Chưa cấu hình dịch vụ kiểm duyệt tự động.");
        if (content.Length > settings.MaxInlineBytes) return MediaVerdict.Unavailable("Tệp quá lớn để kiểm duyệt tự động.");

        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(TimeSpan.FromSeconds(isVideo ? settings.VideoTimeoutSeconds : settings.ImageTimeoutSeconds));

        try
        {
            using var request = new HttpRequestMessage(HttpMethod.Post, $"{settings.BaseUrl.TrimEnd('/')}/models/{settings.Model}:generateContent")
            {
                Content = new StringContent(CreateBody(content, mimeType, isVideo), Encoding.UTF8, "application/json")
            };
            request.Headers.Add("x-goog-api-key", settings.ApiKey);
            request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            using var response = await httpClient.SendAsync(request, timeout.Token);
            var text = await response.Content.ReadAsStringAsync(timeout.Token);
            if (!response.IsSuccessStatusCode)
            {
                // 429 là hết hạn mức (thường của ngày); 5xx là dịch vụ tạm lỗi. Câu lỗi của Google không chứa khóa.
                logger.LogWarning("Gemini trả {Status} khi kiểm duyệt {Kind}: {Body}", (int)response.StatusCode,
                    isVideo ? "video" : "ảnh", text.Length > 300 ? text[..300] : text);
                return MediaVerdict.Unavailable((int)response.StatusCode == 429
                    ? "Dịch vụ kiểm duyệt đã hết lượt tạm thời."
                    : "Dịch vụ kiểm duyệt tạm thời lỗi.");
            }

            return GeminiVerdictParser.Parse(text);
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            logger.LogWarning("Gemini kiểm duyệt {Kind} quá thời gian.", isVideo ? "video" : "ảnh");
            return MediaVerdict.Unavailable("Dịch vụ kiểm duyệt phản hồi quá lâu.");
        }
        catch (HttpRequestException exception)
        {
            logger.LogWarning(exception, "Không kết nối được tới Gemini.");
            return MediaVerdict.Unavailable("Không kết nối được tới dịch vụ kiểm duyệt.");
        }
    }

    private static string CreateBody(byte[] content, string mimeType, bool isVideo)
    {
        var body = new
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
        return JsonSerializer.Serialize(body);
    }
}
