using System.ComponentModel.DataAnnotations;

namespace AuthService.API.Contracts.Requests
{
    public record LoginUserRequest
        (
        [Required] string Email,
        [Required] string Password
        );
}
