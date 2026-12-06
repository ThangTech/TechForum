using TechForum.Api.Data.Repositories;

namespace TechForum.Api.Services;

// Cách tính độ hot cho bảng xếp hạng. Một lượt đọc dễ có nhất nên ít điểm nhất; bình chọn tốt và lưu bài là
// người khác chủ động đánh giá nên nhiều điểm nhất. Tác giả tự trả lời hay tự lưu bài mình thì không được tính.
public static class RankingRules
{
    public const int ViewPoints = 1;
    public const int AnswerPoints = 5;
    public const int UpvotePoints = 10;
    public const int BookmarkPoints = 10;

    public const string DefaultPeriod = "week";

    public static int TopicHeat(TopicActivityData activity)
    {
        return activity.Views * ViewPoints +
            activity.Answers * AnswerPoints +
            activity.Upvotes * UpvotePoints +
            activity.Bookmarks * BookmarkPoints;
    }

    // Độ ảnh hưởng của tác giả: tổng độ hot các bài của họ, cộng bình chọn tốt nhận được trên câu trả lời.
    public static int AuthorHeat(int topicHeat, int answerUpvotes)
    {
        return topicHeat + answerUpvotes * UpvotePoints;
    }
}
