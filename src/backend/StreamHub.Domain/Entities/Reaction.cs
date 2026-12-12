using StreamHub.Domain.Enums;

namespace StreamHub.Domain.Entities;

public class Reaction
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid StreamId { get; set; }
    public Stream Stream { get; set; } = null!;
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
    public ReactionTargetType TargetType { get; set; }
    public Guid TargetId { get; set; }
    public string Type { get; set; } = "like";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
