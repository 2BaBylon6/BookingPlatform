using Application.DTOs.Dto;
using Application.DTOs.Requests;
using Application.DTOs.Response;
using CSharpFunctionalExtensions;


namespace Application.Interfaces.Services
{
    public interface IAuthService
    {
        Task<Result<AuthResponseDto>> LoginAsync(LoginUserDto login);
        Task<Result<AuthResponseDto>> RefreshAsync(string refreshToken);
        Task<Result<AuthResponseDto>> RegisterAsync(RegisterUserDto register);
        Task<Result> LogoutAsync(string refreshToken);

    }
}