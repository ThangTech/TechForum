namespace TechForum.Api.Dtos;

// PendingReview: tệp chờ duyệt (video, hoặc ảnh máy chưa quét được); bài có nó sẽ chờ duyệt rồi mới lên.
public sealed record MediaUploadDto(Guid Id, string Link, string Path, bool PendingReview = false);
