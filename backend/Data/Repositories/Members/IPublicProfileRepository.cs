namespace TechForum.Api.Data.Repositories;

public interface IPublicProfileRepository
{
    Task<PublicProfileData?> GetByUserIdAsync(string userId, string? viewerId, CancellationToken cancellationToken);

    // Null khi không có tài khoản này. byScore: điểm cao trước; không thì mới nhất trước.
    Task<(IReadOnlyList<MemberAnswerData> Items, int TotalItems)?> GetPublicAnswersPageAsync(
        string userId,
        int page,
        int pageSize,
        bool byScore,
        CancellationToken cancellationToken);
}
