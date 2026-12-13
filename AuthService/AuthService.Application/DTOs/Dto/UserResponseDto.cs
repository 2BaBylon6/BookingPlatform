namespace Application.DTOs.Dto
{
    public record UserResponseDto(
      Guid Id,
      string Email,
      string FirstName,
      string? SecondName,
      string LastName,
      string PhoneNumber,
      string Role,
      string? AvatarUrl
  );
}
