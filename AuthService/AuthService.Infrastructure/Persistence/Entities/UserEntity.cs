using Domain.Enums;
using Domain.ValueObjects;

namespace Infrastructure.Persistence.Entities
{
    public class UserEntity
    {
        public Guid Id { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string? AvatarUrl { get; set; }
        public FullName FullName { get; set; }
        public PhoneNumber PhoneNumber { get; set; }
        public string City { get; set; }
        public UserRole Role { get; set; } = UserRole.User;
        
        public DateTimeOffset CreatedAt { get; set; }
    }
}
