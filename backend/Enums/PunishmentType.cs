namespace TechForum.Api.Enums;

public enum PunishmentType
{
    // Vẫn đăng nhập và đọc được, nhưng không đăng bài, trả lời hay tải tệp.
    Mute,
    // Khóa tài khoản. Việc chặn đăng nhập do LockoutEnd của Identity lo, dòng này để lưu lịch sử.
    Ban
}
