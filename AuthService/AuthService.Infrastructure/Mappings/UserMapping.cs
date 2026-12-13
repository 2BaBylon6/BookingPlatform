using CSharpFunctionalExtensions;
using Domain.Models;
using Infrastructure.Persistence.Entities;

namespace Infrastructure.Mappings
{
    public static class UserMapping
    {
        public static Result<User> ToDomain(UserEntity entity)
        {
            return User.EntityToDomain(
                entity.Id,
                entity.Email,
                entity.Password,
                entity.AvatarUrl,
                entity.FullName,
                entity.PhoneNumber,
                entity.City,
                entity.Role,
                entity.CreatedAt);
        }

        public static UserEntity ToEntity(User user)
        {
            return new UserEntity
            {
                Id = user.Id,
                Email = user.Email,
                Password = user.Password,
                AvatarUrl = user.AvatarUrl,
                FullName = user.FullName,
                PhoneNumber = user.PhoneNumber,
                City = user.City,
                Role = user.Role,
                CreatedAt = user.CreatedAt
            };
        }
    }
}