using Microsoft.AspNetCore.Identity;
using TechForum.Api.Models;

namespace TechForum.Api.Data.Repositories;

public interface IAdminAccountRepository
{
    Task<AdminAccountPage> GetPageAsync(
        AdminAccountFilter filter,
        DateTimeOffset now,
        int page,
        int pageSize,
        CancellationToken cancellationToken);
    Task<ApplicationUser?> GetByIdAsync(string id);
    Task<bool> IsAdministratorAsync(ApplicationUser user);
    Task<AdminAccountData?> GetDataAsync(string id, DateTimeOffset now, CancellationToken cancellationToken);
    Task<int> CountAdministratorsAsync(CancellationToken cancellationToken);
    // Cấp hoặc thu quyền quản trị, đổi security stamp để token cũ (mang vai trò cũ) hết hiệu lực ngay.
    Task<IdentityResult> SetAdministratorAsync(ApplicationUser user, bool isAdministrator, AdminAuditLog auditLog,
        Notification notification, CancellationToken cancellationToken);
    Task<IdentityResult> SetLockedAsync(ApplicationUser user, bool isLocked, DateTimeOffset? lockoutEndUtc,
        string? reason, AdminAuditLog auditLog, CancellationToken cancellationToken);
    // Cấm hoặc cho đăng bài lại; người cấm, lý do và thời điểm lấy từ nhật ký.
    Task SetMutedAsync(bool isMuted, DateTimeOffset? expiresAtUtc, AdminAuditLog auditLog, Notification notification,
        CancellationToken cancellationToken);
}
