namespace TechForum.Api.Data.Repositories;

public interface IAuthorSuggestionRepository
{
    // viewerKeyHash: khóa người đọc đã băm của thành viên (xem VisitorKeys), để tìm các bài họ đã đọc từ readSinceUtc.
    Task<ViewerInterestData> GetInterestsAsync(
        string viewerId,
        string viewerKeyHash,
        DateTimeOffset readSinceUtc,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<AuthorTagData>> GetAuthorTagCountsAsync(IReadOnlyCollection<Guid> tagIds, CancellationToken cancellationToken);

    // Không gợi ý: người viewer đang theo dõi (khách thì không có) và tài khoản đang bị khóa hoặc đã xóa.
    Task<IReadOnlySet<string>> GetUnavailableIdsAsync(string? viewerId, DateTimeOffset nowUtc, CancellationToken cancellationToken);

    Task<IReadOnlyList<SuggestedAuthorData>> GetAuthorsAsync(IReadOnlyCollection<string> userIds, CancellationToken cancellationToken);
}
