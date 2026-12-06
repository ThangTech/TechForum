namespace TechForum.Api.Services;

// Thống kê theo ngày dùng giờ Việt Nam (UTC+7, không đổi giờ theo mùa).
public static class VietnamTime
{
    public const int OffsetHours = 7;
    public const string TimeZoneId = "Asia/Ho_Chi_Minh";

    public static readonly TimeSpan Offset = TimeSpan.FromHours(OffsetHours);

    public static DateOnly Today(DateTimeOffset nowUtc)
    {
        return DateOnly.FromDateTime(nowUtc.ToOffset(Offset).Date);
    }

    // 0 giờ của ngày Việt Nam, đổi về UTC để so với cột thời gian trong DB.
    public static DateTimeOffset StartOfDayUtc(DateOnly date)
    {
        return new DateTimeOffset(date.ToDateTime(TimeOnly.MinValue), Offset).ToUniversalTime();
    }
}
