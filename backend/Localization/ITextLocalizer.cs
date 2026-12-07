namespace TechForum.Api.Localization;

// Cho service đổi câu tiếng Việt sang ngôn ngữ của request hiện tại (thông báo, huy hiệu, email...).
// Lỗi trả về qua Result không cần gọi: ProblemMessageFilter dịch chúng ở một chỗ.
public interface ITextLocalizer
{
    bool IsEnglish { get; }

    string Text(string vietnamese);
}
