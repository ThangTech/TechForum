using TechForum.Api.Data.Repositories;
using TechForum.Api.Dtos;
using TechForum.Api.Localization;

namespace TechForum.Api.Services;

public sealed class ActivityService : IActivityService
{
    private readonly IActivityRepository activityRepository;
    private readonly ITextLocalizer text;

    public ActivityService(IActivityRepository activityRepository, ITextLocalizer text)
    {
        this.activityRepository = activityRepository;
        this.text = text;
    }

    public async Task<PagedResultDto<ActivityItemDto>> GetMineAsync(
        string userId,
        int page,
        int pageSize,
        CancellationToken cancellationToken)
    {
        var result = await activityRepository.GetPublicActivityAsync(userId, page, pageSize, cancellationToken);
        return new PagedResultDto<ActivityItemDto>(
            result.Items.Select(item => new ActivityItemDto(
                item.Type, item.Title, text.Text(item.Description), item.Link, item.OccurredAtUtc)).ToList(),
            page,
            pageSize,
            result.TotalItems,
            result.TotalItems == 0 ? 0 : (int)Math.Ceiling(result.TotalItems / (double)pageSize));
    }
}
