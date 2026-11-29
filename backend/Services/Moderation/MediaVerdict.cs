namespace TechForum.Api.Services;

public enum MediaVerdictKind
{
    Safe,
    Unsafe,
    // Máy không chắc, hoặc bộ lọc an toàn của dịch vụ chặn luôn tệp (coi là đáng ngờ).
    Uncertain,
    // Không hỏi được: chưa cấu hình, hết hạn mức, quá thời gian, trả lời sai dạng.
    Unavailable
}

// Kết luận của máy cho một ảnh hoặc video. Reason là một câu tiếng Việt ngắn, Confidence từ 0 tới 1.
public sealed record MediaVerdict(MediaVerdictKind Kind, double Confidence, IReadOnlyList<string> Categories, string Reason)
{
    public static MediaVerdict Unavailable(string reason) => new(MediaVerdictKind.Unavailable, 0, [], reason);

    // Ảnh được quét lúc tải lên nên chỉ nhận khi máy nói rõ là an toàn; không chắc thì từ chối để thành viên chọn ảnh khác.
    public bool AllowsImage => Kind == MediaVerdictKind.Safe && Confidence >= 0.5;

    // Tệp trong hàng chờ (video, ảnh chưa quét được lúc tải lên): chắc chắn an toàn thì tự duyệt, chắc chắn vi phạm
    // thì tự gỡ, còn lại để quản trị viên xem.
    public bool Approves => Kind == MediaVerdictKind.Safe && Confidence >= 0.7;
    public bool Removes => Kind == MediaVerdictKind.Unsafe && Confidence >= 0.85;

    // Ghi chú cho hàng chờ "Duyệt media", ví dụ "AI: không chắc (60%) · bạo lực · Có cảnh đánh nhau.".
    public string Describe()
    {
        var label = Kind switch
        {
            MediaVerdictKind.Safe => "an toàn",
            MediaVerdictKind.Unsafe => "có thể vi phạm",
            MediaVerdictKind.Uncertain => "không chắc",
            _ => "chưa quét được"
        };
        var parts = new List<string> { Kind == MediaVerdictKind.Unavailable ? $"AI: {label}" : $"AI: {label} ({Confidence:P0})" };
        if (Categories.Count > 0) parts.Add(string.Join(", ", Categories.Select(CategoryName)));
        if (!string.IsNullOrWhiteSpace(Reason)) parts.Add(Reason.Trim());
        var text = string.Join(" · ", parts);
        return text.Length <= 300 ? text : text[..300];
    }

    private static string CategoryName(string category) => category switch
    {
        "sexual" => "khỏa thân, tình dục",
        "violence" => "bạo lực, máu me",
        "self_harm" => "tự gây hại",
        "drugs" => "ma túy",
        "hate" => "thù ghét",
        "weapons" => "đe dọa bằng vũ khí",
        "shocking" => "gây sốc",
        _ => category
    };
}
