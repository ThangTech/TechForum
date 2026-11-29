using TechForum.Api.Services;

namespace TechForum.Api.Tests.Fakes;

public sealed class FakeMediaModerator : IMediaModerator
{
    public bool IsConfigured { get; set; } = true;
    public MediaVerdict Verdict { get; set; } = new(MediaVerdictKind.Safe, 0.95, [], "Ảnh chụp màn hình mã nguồn.");
    public List<(int Bytes, string MimeType, bool IsVideo)> Calls { get; } = [];

    public Task<MediaVerdict> CheckAsync(byte[] content, string mimeType, bool isVideo, CancellationToken cancellationToken)
    {
        Calls.Add((content.Length, mimeType, isVideo));
        return Task.FromResult(Verdict);
    }
}
