using System.Collections.Concurrent;

namespace TechForum.Api.Services;

// Một lượt xem chờ ghi: mỗi người (khóa đã băm) chỉ được đếm một lần mỗi ngày cho mỗi bài.
public sealed record PendingTopicView(Guid TopicId, string VisitorKeyHash, DateOnly ViewedOnUtc, DateTimeOffset FirstViewedAtUtc);

// Giữ lượt xem trong bộ nhớ thay vì ghi ngay, để khách và bot đọc bài không đánh thức Azure SQL. Lượt xem được ghi gộp
// khi database đang thức sẵn (TopicViewFlushJob), nên số lượt xem hiện trên trang có thể chậm một lúc.
public sealed class TopicViewBuffer
{
    // Đủ cho nhiều ngày của một trang nhỏ; đầy thì ghi ngay dù phải đánh thức database, để bộ nhớ không phình mãi.
    public const int MaxPending = 20_000;

    private readonly ConcurrentDictionary<(Guid, string, DateOnly), PendingTopicView> pending = new();

    public int Count => pending.Count;

    public DateTimeOffset? OldestUtc => pending.IsEmpty ? null : pending.Values.Min(view => view.FirstViewedAtUtc);

    public void Add(PendingTopicView view)
    {
        pending.TryAdd((view.TopicId, view.VisitorKeyHash, view.ViewedOnUtc), view);
    }

    public IReadOnlyList<PendingTopicView> TakeAll()
    {
        var taken = new List<PendingTopicView>();
        foreach (var key in pending.Keys)
        {
            if (pending.TryRemove(key, out var view)) taken.Add(view);
        }
        return taken;
    }

    // Ghi lỗi (database tạm lỗi) thì trả lại để lần sau ghi tiếp.
    public void Restore(IEnumerable<PendingTopicView> views)
    {
        foreach (var view in views) Add(view);
    }
}
