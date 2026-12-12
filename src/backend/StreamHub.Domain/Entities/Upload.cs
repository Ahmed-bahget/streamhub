using StreamHub.Domain.Enums;

namespace StreamHub.Domain.Entities;

public class Upload
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid OwnerId { get; set; }
    public User Owner { get; set; } = null!;
    public Guid? StreamId { get; set; }
    public Guid? CommentId { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
    public long SizeBytes { get; set; }
    public string StorageKey { get; set; } = string.Empty;
    public UploadPurpose Purpose { get; set; }
    public UploadStatus Status { get; set; } = UploadStatus.Pending;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
