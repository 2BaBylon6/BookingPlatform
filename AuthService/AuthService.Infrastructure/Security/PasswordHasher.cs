using Application.Interfaces;

namespace Infrastructure.Security
{
    public class PasswordHasher : IPasswordHasher
    {
        private const int WorkFactor = 10;
        public string Generate(string password) =>
           BCrypt.Net.BCrypt.EnhancedHashPassword(password, WorkFactor);
        public Task<bool> VerifyAsync(string password, string hashedPassword) =>
         Task.Run(() => BCrypt.Net.BCrypt.EnhancedVerify(password, hashedPassword));
    }
}
