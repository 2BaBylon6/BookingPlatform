using CSharpFunctionalExtensions;
using Domain.Models;
using Infrastructure.Persistence.Entities;

namespace Infrastructure.Mappings
{
    public static class RefreshTokenMapping
    {
        public static Result<RefreshToken> ToDomain(RefreshTokenEntity TokenEntity)
        {
            return RefreshToken.EntityToDomain
                (
                    TokenEntity.Id,
                    TokenEntity.UserId,
                    TokenEntity.TokenHash,
                    TokenEntity.CreatedAt,
                    TokenEntity.ExpiresAt,
                    TokenEntity.RevokedAt
                );             
        }

        public static RefreshTokenEntity ToEntity(RefreshToken refreshToken)
        {
            return new RefreshTokenEntity
            {
                Id = refreshToken.Id,
                UserId = refreshToken.UserId,
                TokenHash = refreshToken.TokenHash,
                CreatedAt = refreshToken.CreatedAt,
                ExpiresAt = refreshToken.ExpiresAt,
                RevokedAt = refreshToken.RevokedAt,
            };
        }
    }
}
