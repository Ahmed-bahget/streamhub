using System.ComponentModel.DataAnnotations;
using StreamHub.Domain.Enums;

namespace StreamHub.Application.DTOs;

public record CreateStreamRequest([Required, MaxLength(200)] string Title, string? Description, StreamVisibility Visibility, StreamSourceType SourceType, Guid? ThumbnailUploadId);
public record StreamDto(Guid Id, string Title, string? Description, string? ThumbnailUrl, string Visibility, string SourceType, string Status, string OwnerDisplayName, int ViewerCount, DateTime CreatedAt, string? PlaybackUrl, string? VodUrl);
