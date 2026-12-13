using Microsoft.AspNetCore.Http;

namespace Application.DTOs.Requests
{
     public class setAvatarRequest
    {
        public IFormFile File { get; set; } = null!;
    }
}
