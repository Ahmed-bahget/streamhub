using StreamHub.Domain.Enums;

namespace StreamHub.Domain.Entities;

public class Stream
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid OwnerId { get; set; }
    public User Owner { get; set; } = null!;
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? ThumbnailUrl { get; set; }
    public StreamVisibility Visibility { get; set; } = StreamVisibility.Public;
    public StreamSourceType SourceType { get; set; } = StreamSourceType.Rtmp;
    public StreamStatus Status { get; set; } = StreamStatus.Draft;
    public string? StreamKeyHash { get; set; }
    public string? PlaybackUrl { get; set; }
    public string? VodUrl { get; set; }
    public DateTime? StartedAt { get; set; }
    public DateTime? EndedAt { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<Comment> Comments { get; set; } = new List<Comment>();
    public ICollection<Reaction> Reactions { get; set; } = new List<Reaction>();
}
