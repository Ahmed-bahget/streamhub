namespace StreamHub.Domain.Entities;

public class Comment
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid StreamId { get; set; }
    public Stream Stream { get; set; } = null!;
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
    public Guid? ParentCommentId { get; set; }
    public Comment? ParentComment { get; set; }
    public ICollection<Comment> Replies { get; set; } = new List<Comment>();
    public string Body { get; set; } = string.Empty;
    public Guid? AttachmentId { get; set; }
    public Upload? Attachment { get; set; }
    public bool IsDeleted { get; set; }
    public string? ClientMessageId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
