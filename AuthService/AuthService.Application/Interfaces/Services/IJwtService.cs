using Domain.Models;

namespace Infrastructure.Security
{
    public interface IJwtService
    {
        string GenerateRefreshToken();
        string GenerateToken(User users);
        string HashRefreshToken(string refreshToken);
    }
}