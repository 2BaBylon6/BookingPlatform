using CSharpFunctionalExtensions;

namespace Domain.Models;

public class RefreshToken
{
    public Guid Id { get; private set; }

    public Guid UserId { get; private set; }

    public string TokenHash { get; private set; }

    public DateTimeOffset CreatedAt { get; private set; }

    public DateTimeOffset ExpiresAt { get; private set; }

    public DateTimeOffset? RevokedAt { get; private set; }

    private RefreshToken(
      Guid id,
      Guid userId,
      string tokenHash,
      DateTimeOffset createdAt,
      DateTimeOffset expiresAt,
      DateTimeOffset? revokedAt)
    {
        Id = id;
        UserId = userId;
        TokenHash = tokenHash;
        CreatedAt = createdAt;
        ExpiresAt = expiresAt;
        RevokedAt = revokedAt;
    }

    public static RefreshToken Create(
     Guid userId,
     string tokenHash,
     DateTimeOffset expiresAt)
    {
        return new RefreshToken(
            Guid.NewGuid(),
            userId,
            tokenHash,
            DateTimeOffset.UtcNow,
            expiresAt,
            null);
    }
    public static Result<RefreshToken> EntityToDomain(
      Guid id,
      Guid userId,
      string tokenHash,
      DateTimeOffset createdAt,
      DateTimeOffset expiresAt,
      DateTimeOffset? revokedAt)
    {
        return Result.Success(
            new RefreshToken(
                id,
                userId,
                tokenHash,
                createdAt,
                expiresAt,
                revokedAt));
    }

    public bool IsActive()
    {
        return RevokedAt == null &&
               ExpiresAt > DateTimeOffset.UtcNow;
    }

    public void Revoke()
    {
        if (RevokedAt != null)
            return;

        RevokedAt = DateTimeOffset.UtcNow;
    }
}