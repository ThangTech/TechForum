import { AsyncStatePanel } from '../../../shared/feedback/AsyncStatePanel'
import { AdminEmptyState } from '../components/AdminEmptyState'
import { AdminFeedback } from '../components/AdminFeedback'
import { AdminPageHeading } from '../components/AdminPageHeading'
import { AdminPagination } from '../components/AdminPagination'
import { MediaRejectDialog } from '../components/MediaRejectDialog'
import { MediaReviewCard } from '../components/MediaReviewCard'
import { useAdminMediaPage } from '../hooks/useAdminMediaPage'

// Hàng chờ video: video mới chỉ hiện cho người khác sau khi được duyệt ở đây (hoặc được máy quét duyệt).
export const AdminMediaPage = () => {
  const view = useAdminMediaPage()

  return (
    <section className="admin-page">
      <div>
        <AdminPageHeading
          description="Video, và ảnh mà máy chưa quét được lúc tải lên (hết lượt, lỗi), phải được duyệt rồi mới hiện: bài mới chờ tới khi mọi tệp được duyệt, tệp thêm vào bài đã đăng thì người khác chưa thấy. Máy (Gemini) tự duyệt tệp chắc chắn an toàn và tự gỡ tệp chắc chắn vi phạm; ở đây là những tệp máy không tự quyết được hoặc chưa quét. Tệp đăng trước nằm trên cùng. Gỡ sẽ xóa tệp khỏi bài và báo lý do cho người đăng."
          eyebrow="Quản trị nội dung"
          title="Duyệt media"
        />
        <AdminFeedback error={view.feedback.error} success={view.feedback.success} />

        <div>
          <AsyncStatePanel error={view.error} isLoading={view.isLoading} loadingText="Đang tải video chờ duyệt…" onRetry={view.retry} />
          {!view.isLoading && !view.error && view.data && (
            view.data.items.length === 0 ? (
              <AdminEmptyState>Không có video nào chờ duyệt.</AdminEmptyState>
            ) : (
              <>
                <div className="admin-media-list">
                  {view.data.items.map((media) => (
                    <MediaReviewCard
                      isApproving={view.approvingId === media.id}
                      isBusy={view.approvingId !== null}
                      key={media.id}
                      media={media}
                      onApprove={() => void view.approve(media)}
                      onReject={() => view.askReject(media)}
                    />
                  ))}
                </div>
                {view.paging && <AdminPagination {...view.paging} />}
              </>
            )
          )}
        </div>
      </div>
      {view.rejecting && (
        <MediaRejectDialog key={view.rejecting.id} media={view.rejecting} onClose={view.closeReject} onConfirm={view.confirmReject} />
      )}
    </section>
  )
}
