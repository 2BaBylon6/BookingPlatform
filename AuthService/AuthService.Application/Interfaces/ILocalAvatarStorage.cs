using CSharpFunctionalExtensions;

namespace Infrastructure.Storage
{
    public interface ILocalAvatarStorage
    {
        Task<Result> DeleteAsync(string fileName);
        Task<Result<string>> SaveAsync(Stream file, string extension);
    }
}