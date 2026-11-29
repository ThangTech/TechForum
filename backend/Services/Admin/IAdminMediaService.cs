using TechForum.Api.Dtos;

namespace TechForum.Api.Services;

public interface IAdminMediaService
{
    Task<PagedResultDto<AdminMediaReviewDto>> GetPendingPageAsync(AdminMediaQuery query, CancellationToken cancellationToken);

    Task<Result> ApproveAsync(Guid mediaId, string administratorId, CancellationToken cancellationToken);

    Task<Result> RejectAsync(Guid mediaId, string administratorId, string reason, CancellationToken cancellationToken);
}
