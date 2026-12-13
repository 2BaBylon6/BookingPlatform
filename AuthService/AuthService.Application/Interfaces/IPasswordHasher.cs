namespace Application.Interfaces
{
    public interface IPasswordHasher
    {
        string Generate(string password);
        Task<bool> VerifyAsync(string password, string hashedPassword);
    }
}