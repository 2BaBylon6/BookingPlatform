namespace AuthService.API.Contracts.Requests
{
    public record UpdateProfileRequest
   (
        string? Email,
        string? Password,
        string? FirstName,
        string? LastName,
        string? SecondName,
        string? PhoneNumber,
        string? City
        );
}