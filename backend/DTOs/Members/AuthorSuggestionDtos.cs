using System.ComponentModel.DataAnnotations;

namespace TechForum.Api.Dtos;

public sealed class AuthorSuggestionQuery
{
    [Range(1, 20, ErrorMessage = "Số gợi ý phải từ 1 đến 20.")]
    public int Limit { get; init; } = 12;
}

// Reason: vì sao gợi ý, ví dụ "Bạn đã đọc 3 bài của họ" hoặc "Viết về #React, #Docker".
public sealed record AuthorSuggestionDto(
    string Id,
    string DisplayName,
    string? AvatarUrl,
    string? Bio,
    int Reputation,
    int FollowerCount,
    string Reason);
