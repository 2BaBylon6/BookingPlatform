

namespace Application.DTOs.Requests
{
    public record UpdateUserDto(
        string? Email,
        string? Password,
        string? FirstName,
        string? SecondName,
        string? LastName,
        string? PhoneNumber,
        string? City);
   
}
