using Application.DTOs.Dto;
using Application.DTOs.Requests;
using CSharpFunctionalExtensions;

namespace Application.Interfaces.Services
{
    public interface IUserService
    {
        Task<Result<UserResponseDto>> GetCurrentUserAsync(Guid id);
        Task<Result<UserResponseDto>> SetAvatar(Guid Id, SetAvatarRequestDto formFile);
        Task<Result<UserResponseDto>> UpdateAsync(Guid Id, UpdateUserDto request);
    }
}