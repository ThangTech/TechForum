using TechForum.Api.Dtos;

namespace TechForum.Api.Data.Repositories;

public interface IMentionRepository
{
    // Chưa gõ tên thì chỉ lấy người đang tham gia bài; có gõ thì tìm mọi thành viên, người tham gia đứng trước.
    Task<IReadOnlyList<MentionCandidateDto>> SearchAsync(
        Guid topicId,
        string viewerId,
        string keyword,
        int limit,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<string>> GetExistingUserIdsAsync(IReadOnlyCollection<string> userIds, CancellationToken cancellationToken);
}
