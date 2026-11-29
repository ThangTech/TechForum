namespace TechForum.Api.Configuration;

// Giới hạn số bài và số tệp theo ngày, chặt hơn với tài khoản mới (học theo trust level của Discourse và giới hạn
// người mới của Stack Overflow). "Ngày" là 24 giờ gần nhất, đếm trong DB nên khởi động lại server không làm mất.
public sealed class ContentLimitOptions
{
    public const string SectionName = "ContentLimits";

    // Tài khoản mới: tạo chưa đủ số ngày này VÀ chưa đủ số điểm danh tiếng này. Đủ một trong hai là hết "mới".
    public int NewMemberDays { get; init; } = 7;
    public int NewMemberReputation { get; init; } = 10;

    // Tài khoản mới: số bài được xuất bản và số ảnh, video trong một bài.
    public int NewMemberTopicsPerDay { get; init; } = 5;
    public int NewMemberMediaPerTopic { get; init; } = 5;

    // Số tệp (ảnh và video) và số video được tải lên trong 24 giờ.
    public int NewMemberUploadsPerDay { get; init; } = 20;
    public int NewMemberVideosPerDay { get; init; } = 3;
    public int UploadsPerDay { get; init; } = 100;
    public int VideosPerDay { get; init; } = 10;
}
