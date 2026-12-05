using TechForum.Api.Dtos;

namespace TechForum.Api.Services;

public interface IPublicProfileService
{
    Task<PublicProfileDto?> GetByUserIdAsync(string userId, string? viewerId, CancellationToken cancellationToken);

    // Null khi không có tài khoản này.
    Task<PagedResultDto<MemberAnswerDto>?> GetAnswersAsync(string userId, MemberAnswerQuery query, CancellationToken cancellationToken);
}
