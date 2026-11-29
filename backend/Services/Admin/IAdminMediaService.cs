using TechForum.Api.Dtos;

namespace TechForum.Api.Services;

public interface IAdminMediaService
{
    Task<PagedResultDto<AdminMediaReviewDto>> GetPendingPageAsync(AdminMediaQuery query, CancellationToken cancellationToken);

    // administratorId null nghĩa là máy (Gemini) duyệt: không ghi nhật ký quản trị, ghi chú nằm ở tệp.
    Task<Result> ApproveAsync(Guid mediaId, string? administratorId, CancellationToken cancellationToken);

    Task<Result> RejectAsync(Guid mediaId, string? administratorId, string reason, CancellationToken cancellationToken);
}
