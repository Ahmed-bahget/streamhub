using Microsoft.AspNetCore.Identity;
using StreamHub.Domain.Entities;

namespace StreamHub.Application.Security;

public static class PasswordHasher
{
    private static readonly PasswordHasher<User> Hasher = new();
    public static string Hash(User user, string password) => Hasher.HashPassword(user, password);
    public static bool Verify(User user, string hash, string password) =>
        Hasher.VerifyHashedPassword(user, hash, password) != PasswordVerificationResult.Failed;
}
