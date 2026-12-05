namespace TechForum.Api.Enums;

// Ảnh tải lên để chèn vào đâu. Ảnh trong bài có thể chờ duyệt khi máy chưa quét được; ảnh trong câu trả lời thì
// không, vì câu trả lời hiện ngay cho mọi người.
public enum ImageUsage
{
    Topic,
    Answer
}
