using TechForum.Api.Dtos;

namespace TechForum.Api.Services;

public interface IAdminOverviewService
{
    Task<Result<AdminDashboardDto>> GetDashboardAsync(
        DateOnly? startDate, DateOnly? endDate, CancellationToken cancellationToken);
    Task<PagedResultDto<AdminAuditLogDto>> GetAuditPageAsync(
        AdminAuditQuery query,
        CancellationToken cancellationToken);
}
