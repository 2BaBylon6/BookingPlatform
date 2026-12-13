
using Application.DTOs.Dto;

namespace Application.DTOs.Response
{
    public record AuthResponseDto(
    string AccessToken,
     string RefreshToken,
    UserResponseDto User
);
}
