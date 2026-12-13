using System.ComponentModel.DataAnnotations;

namespace AuthService.API.Contracts.Requests
{
    public record RegisterUserRequest(
        [Required] string Email,
        [Required] string Password,
        [Required] string FirstName,
        [Required] string LastName,
        string? SecondName,
        string PhoneNumber,
        string City

        );
    
}
