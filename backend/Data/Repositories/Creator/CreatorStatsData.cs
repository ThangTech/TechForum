using TechForum.Api.Enums;

namespace TechForum.Api.Data.Repositories;

public sealed record CreatorTotalsData(
    int TopicCount,
    int ViewCount,
    int UpvoteCount,
    int BookmarkCount,
    int AnswerCount,
    int FollowerCount);

// Một ngày theo giờ Việt Nam; mỗi nguồn trả một dòng riêng nên service cộng các dòng cùng ngày.
public sealed record CreatorDayData(
    DateTime Date,
    int ViewCount,
    int UpvoteCount,
    int BookmarkCount,
    int AnswerCount,
    int FollowerCount);

public sealed record CreatorTopicData(
    Guid Id,
    string Title,
    TopicType Type,
    DateTimeOffset PublishedAtUtc,
    int PeriodViewCount,
    int ViewCount,
    int AnswerCount,
    int UpvoteCount,
    int BookmarkCount);

public sealed record CreatorTopicPage(IReadOnlyList<CreatorTopicData> Items, int TotalItems);
