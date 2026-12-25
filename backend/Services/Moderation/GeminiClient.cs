using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Options;
using TechForum.Api.Configuration;
using TechForum.Api.Dtos;

namespace TechForum.Api.Services;

// Json là câu trả lời nguyên vẹn của Gemini; null khi gọi không được, lúc đó Error cho biết vì sao.
public sealed record GeminiResponse(string? Json, string? Error);

// Nơi duy nhất gọi Gemini: phần duyệt ảnh, video và trợ lý AI dùng chung địa chỉ, khóa và cách xử lý lỗi.
// Khóa chỉ nằm ở server.
public sealed class GeminiClient : IAssistantModel
{
    private readonly HttpClient httpClient;
    private readonly GeminiOptions gemini;
    private readonly AssistantOptions assistant;
    private readonly ILogger<GeminiClient> logger;

    public GeminiClient(
        HttpClient httpClient,
        IOptions<GeminiOptions> gemini,
        IOptions<AssistantOptions> assistant,
        ILogger<GeminiClient> logger)
    {
        this.httpClient = httpClient;
        this.gemini = gemini.Value;
        this.assistant = assistant.Value;
        this.logger = logger;
    }

    public bool IsConfigured => gemini.IsConfigured;

    public async Task<GeminiResponse> SendAsync(object body, int timeoutSeconds, CancellationToken cancellationToken)
    {
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(TimeSpan.FromSeconds(timeoutSeconds));

        try
        {
            using var request = new HttpRequestMessage(HttpMethod.Post, $"{gemini.BaseUrl.TrimEnd('/')}/models/{gemini.Model}:generateContent")
            {
                Content = new StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json")
            };
            request.Headers.Add("x-goog-api-key", gemini.ApiKey);

            using var response = await httpClient.SendAsync(request, timeout.Token);
            var text = await response.Content.ReadAsStringAsync(timeout.Token);
            if (response.IsSuccessStatusCode)
            {
                return new GeminiResponse(text, null);
            }

            // 429 là hết hạn mức của phút hoặc của ngày; 5xx là dịch vụ tạm lỗi. Câu lỗi của Google không chứa khóa.
            logger.LogWarning("Gemini trả {Status}: {Body}", (int)response.StatusCode, text.Length > 300 ? text[..300] : text);
            return new GeminiResponse(null, (int)response.StatusCode == 429 ? "Gemini đã hết lượt tạm thời." : "Gemini tạm thời lỗi.");
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            logger.LogWarning("Gemini không trả lời trong {Seconds} giây.", timeoutSeconds);
            return new GeminiResponse(null, "Gemini phản hồi quá lâu.");
        }
        catch (HttpRequestException exception)
        {
            logger.LogWarning(exception, "Không kết nối được tới Gemini.");
            return new GeminiResponse(null, "Không kết nối được tới Gemini.");
        }
    }

    public async Task<string?> AskAsync(
        string instructions,
        IReadOnlyList<AssistantTurnDto> history,
        string question,
        CancellationToken cancellationToken)
    {
        var contents = new List<object>();
        foreach (var turn in history)
        {
            contents.Add(Message("user", turn.Question));
            contents.Add(Message("model", turn.Answer));
        }
        contents.Add(Message("user", question));

        var response = await SendAsync(new
        {
            systemInstruction = new { parts = new[] { new { text = instructions } } },
            contents,
            // Chặn cứng độ dài: có bị dụ "đếm tới một triệu" thì câu trả lời cũng dừng ở đây.
            generationConfig = new { temperature = 0.3, maxOutputTokens = assistant.MaxOutputTokens }
        }, assistant.TimeoutSeconds, cancellationToken);
        return response.Json is null ? null : GeminiVerdictParser.ReadAnswer(response.Json);
    }

    private static object Message(string role, string text)
    {
        return new { role, parts = new[] { new { text } } };
    }
}
