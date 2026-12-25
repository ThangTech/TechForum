using System.Text.Json;

namespace TechForum.Api.Services;

// Đọc câu trả lời của Gemini (generateContent). Viết riêng để test được mà không cần gọi mạng.
public static class GeminiVerdictParser
{
    private static readonly string[] BlockedReasons = ["SAFETY", "PROHIBITED_CONTENT", "BLOCKLIST", "SPII", "IMAGE_SAFETY", "OTHER"];

    public static MediaVerdict Parse(string responseJson)
    {
        try
        {
            using var document = JsonDocument.Parse(responseJson);
            var root = document.RootElement;

            // Bộ lọc an toàn của Gemini chặn cả yêu cầu: tệp đủ xấu để dịch vụ không muốn xem, nên coi là đáng ngờ.
            if (root.TryGetProperty("promptFeedback", out var feedback) && feedback.TryGetProperty("blockReason", out _))
            {
                return Blocked();
            }

            if (!root.TryGetProperty("candidates", out var candidates) || candidates.GetArrayLength() == 0)
            {
                return MediaVerdict.Unavailable("Dịch vụ kiểm duyệt không trả lời.");
            }

            var candidate = candidates[0];
            var text = ReadText(candidate);
            if (string.IsNullOrWhiteSpace(text))
            {
                var finish = candidate.TryGetProperty("finishReason", out var reason) ? reason.GetString() : null;
                return finish is not null && BlockedReasons.Contains(finish)
                    ? Blocked()
                    : MediaVerdict.Unavailable("Dịch vụ kiểm duyệt trả lời rỗng.");
            }

            return ParseVerdict(text);
        }
        catch (JsonException)
        {
            return MediaVerdict.Unavailable("Câu trả lời của dịch vụ kiểm duyệt không đúng dạng.");
        }
    }

    // Câu trả lời dạng chữ của trợ lý AI; null khi bị chặn, rỗng hoặc sai dạng.
    public static string? ReadAnswer(string responseJson)
    {
        try
        {
            using var document = JsonDocument.Parse(responseJson);
            if (!document.RootElement.TryGetProperty("candidates", out var candidates) || candidates.GetArrayLength() == 0)
            {
                return null;
            }

            var text = ReadText(candidates[0]).Trim();
            return text.Length == 0 ? null : text;
        }
        catch (JsonException)
        {
            return null;
        }
    }

    private static string ReadText(JsonElement candidate)
    {
        if (!candidate.TryGetProperty("content", out var content) || !content.TryGetProperty("parts", out var parts))
        {
            return string.Empty;
        }

        return string.Concat(parts.EnumerateArray()
            .Where(part => part.TryGetProperty("text", out _) && !(part.TryGetProperty("thought", out var thought) && thought.GetBoolean()))
            .Select(part => part.GetProperty("text").GetString()));
    }

    // {"verdict":"safe|unsafe|uncertain","categories":[...],"confidence":0.9,"reason":"..."}
    private static MediaVerdict ParseVerdict(string text)
    {
        using var verdict = JsonDocument.Parse(text);
        var root = verdict.RootElement;
        var kind = root.TryGetProperty("verdict", out var value) ? value.GetString() : null;
        var confidence = root.TryGetProperty("confidence", out var number) && number.ValueKind == JsonValueKind.Number
            ? Math.Clamp(number.GetDouble(), 0, 1)
            : 0;
        var categories = root.TryGetProperty("categories", out var list) && list.ValueKind == JsonValueKind.Array
            ? list.EnumerateArray().Select(item => item.GetString() ?? string.Empty)
                .Where(item => item.Length > 0 && item != "none").Distinct().ToList()
            : [];
        var reason = root.TryGetProperty("reason", out var why) ? why.GetString() ?? string.Empty : string.Empty;

        return kind switch
        {
            "safe" => new MediaVerdict(MediaVerdictKind.Safe, confidence, categories, reason),
            "unsafe" => new MediaVerdict(MediaVerdictKind.Unsafe, confidence, categories, reason),
            "uncertain" => new MediaVerdict(MediaVerdictKind.Uncertain, confidence, categories, reason),
            _ => MediaVerdict.Unavailable("Câu trả lời của dịch vụ kiểm duyệt không có kết luận.")
        };
    }

    private static MediaVerdict Blocked() =>
        new(MediaVerdictKind.Uncertain, 0.5, [], "Bộ lọc an toàn của dịch vụ kiểm duyệt từ chối xem tệp này.");
}
