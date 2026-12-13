using CSharpFunctionalExtensions;
using Domain.Enums;
using Domain.ValueObjects;
using System.Net.Mail;

namespace Domain.Models
{
    public class User 
    {
        public Guid Id { get; }
        public string Email { get; }
        public string Password { get; }
        public string? AvatarUrl { get; private set; } = null;
        public FullName FullName { get; }
        public PhoneNumber PhoneNumber { get; }
        public UserRole Role { get; } = UserRole.User;
        public string City { get; }
        public DateTimeOffset CreatedAt { get; }
        private User(
        Guid id,
        string email,
        string password,
        string? avatarUrl,
        FullName full,
        PhoneNumber phone,
        UserRole role,
        string city,
        DateTimeOffset createdAt)
        {
            Id = id;
            Email = email;
            Password = password;
            AvatarUrl = avatarUrl;
            FullName = full;
            Role = role;
            PhoneNumber = phone;
            City = city;
            CreatedAt = createdAt;
        }
        private User() { }
  

        public void UpdateAvatar(string? avatarUrl)
        {
            AvatarUrl = avatarUrl;
        }
        public static Result<User> Create
        (
         
         string email,
         string passwordHash,
         string avatarUrl,
         FullName fullName,
         PhoneNumber phoneNumber,
         string city,
         UserRole role = UserRole.User
        )
        {
            if (string.IsNullOrWhiteSpace(email))
                return Result.Failure<User>("Email не может быть пустым");

            email = email.Trim().ToLowerInvariant();

            if (!MailAddress.TryCreate(email, out var address) ||
                address.Address != email)
                return Result.Failure<User>("Некорректный формат Email");

            if (string.IsNullOrWhiteSpace(passwordHash))
                return Result.Failure<User>("Пароль не может быть пустым");

            if (fullName is null)
                return Result.Failure<User>("Необходимо указать ФИО");

            if (phoneNumber is null)
                return Result.Failure<User>("Необходимо указать телефон");
            if(city is null)
            
                return Result.Failure<User>("Необходимо указать город");
            
            if (role != UserRole.User && role != UserRole.Owner)
                return Result.Failure<User>("Недопустимая роль пользователя");

            return Result.Success(
                new User(Guid.NewGuid(),email, passwordHash, avatarUrl, fullName, phoneNumber, role,city, DateTimeOffset.UtcNow));
        }

        public static Result<User>EntityToDomain(
         Guid Id, 
         string email,
         string passwordHash,
         string avatarUrl,
         FullName fullName,
         PhoneNumber phoneNumber,
         string city,
         UserRole role,
         DateTimeOffset dateTimeOffset
            )
        {

            return Result.Success(
                new User(Id,email, 
                passwordHash, 
                avatarUrl, 
                fullName,
                phoneNumber, 
                role, 
                city, 
                dateTimeOffset));
        }
    }
}
