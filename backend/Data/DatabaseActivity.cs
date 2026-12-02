using System.Data.Common;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace TechForum.Api.Data;

// Lần cuối ứng dụng hỏi database. Azure SQL serverless gói miễn phí tính tiền theo thời gian database thức và chỉ tự ngủ
// sau khoảng một giờ không có truy vấn, nên việc nền (dọn dẹp, ghi lượt xem) chỉ chạy khi database đang thức sẵn vì
// người dùng, thay vì tự đánh thức nó.
public sealed class DatabaseActivity
{
    // Database tự ngủ sau một giờ; trong 30 phút sau truy vấn cuối thì chắc chắn nó còn thức.
    public static readonly TimeSpan AwakeWindow = TimeSpan.FromMinutes(30);

    private readonly TimeProvider timeProvider;
    private long lastActivityTicks;

    public DatabaseActivity(TimeProvider timeProvider)
    {
        this.timeProvider = timeProvider;
    }

    public DateTimeOffset? LastActivityUtc
    {
        get
        {
            var ticks = Interlocked.Read(ref lastActivityTicks);
            return ticks == 0 ? null : new DateTimeOffset(ticks, TimeSpan.Zero);
        }
    }

    public void Touch()
    {
        Interlocked.Exchange(ref lastActivityTicks, timeProvider.GetUtcNow().UtcTicks);
    }

    public bool IsLikelyAwake()
    {
        var last = LastActivityUtc;
        return last is not null && timeProvider.GetUtcNow() - last.Value < AwakeWindow;
    }
}

// Ghi lại mỗi lần một lệnh SQL chạy xong (đọc, ghi, giá trị đơn).
public sealed class DatabaseActivityInterceptor : DbCommandInterceptor
{
    private readonly DatabaseActivity activity;

    public DatabaseActivityInterceptor(DatabaseActivity activity)
    {
        this.activity = activity;
    }

    public override DbDataReader ReaderExecuted(DbCommand command, CommandExecutedEventData eventData, DbDataReader result)
    {
        activity.Touch();
        return result;
    }

    public override ValueTask<DbDataReader> ReaderExecutedAsync(DbCommand command, CommandExecutedEventData eventData, DbDataReader result,
        CancellationToken cancellationToken = default)
    {
        activity.Touch();
        return ValueTask.FromResult(result);
    }

    public override int NonQueryExecuted(DbCommand command, CommandExecutedEventData eventData, int result)
    {
        activity.Touch();
        return result;
    }

    public override ValueTask<int> NonQueryExecutedAsync(DbCommand command, CommandExecutedEventData eventData, int result,
        CancellationToken cancellationToken = default)
    {
        activity.Touch();
        return ValueTask.FromResult(result);
    }

    public override object? ScalarExecuted(DbCommand command, CommandExecutedEventData eventData, object? result)
    {
        activity.Touch();
        return result;
    }

    public override ValueTask<object?> ScalarExecutedAsync(DbCommand command, CommandExecutedEventData eventData, object? result,
        CancellationToken cancellationToken = default)
    {
        activity.Touch();
        return ValueTask.FromResult(result);
    }
}
