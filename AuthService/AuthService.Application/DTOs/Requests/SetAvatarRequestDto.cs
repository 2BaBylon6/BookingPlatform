using Microsoft.AspNetCore.Http;

namespace Application.DTOs.Requests
{
    public record SetAvatarRequestDto
    {
        public IFormFile File { get; init; } = null!;
    }
}