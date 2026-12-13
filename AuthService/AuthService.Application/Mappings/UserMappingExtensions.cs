using Application.DTOs.Dto;
using Domain.Models;


namespace Application.Mappings
{
    public static class UserMappingExtensions
    {
        public static UserResponseDto ToResponseDto(this User user) =>
            new UserResponseDto(
                user.Id,
                user.Email,
                user.FullName.FirstName,
                user.FullName.SecondName,
                user.FullName.LastName,
                user.PhoneNumber.Number,
                user.Role.ToString(),
                user.AvatarUrl
            );
    }
}
