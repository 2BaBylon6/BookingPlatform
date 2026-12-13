namespace Application.DTOs.Requests
{
    public record RegisterUserDto(
     string Email,
     string Password,
     string FirstName,
     string LastName,
     string? SeconName,
     string PhoneNumber,
     string City
 );
}
