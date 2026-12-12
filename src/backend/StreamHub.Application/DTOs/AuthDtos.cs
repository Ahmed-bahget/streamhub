using System.ComponentModel.DataAnnotations;

namespace StreamHub.Application.DTOs;

public record RegisterRequest([Required, EmailAddress] string Email, [Required, MinLength(6)] string Password, [Required, MaxLength(100)] string DisplayName);
public record LoginRequest([Required, EmailAddress] string Email, [Required] string Password);
public record RefreshRequest([Required] string RefreshToken);
public record AuthResponse(string AccessToken, string RefreshToken, DateTime ExpiresAt, UserDto User);
public record UserDto(Guid Id, string Email, string DisplayName, string? AvatarUrl, string Role);
