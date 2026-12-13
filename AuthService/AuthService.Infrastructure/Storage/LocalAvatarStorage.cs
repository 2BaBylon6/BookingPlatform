using Application.Interfaces;
using CSharpFunctionalExtensions;
using Microsoft.Extensions.Configuration;

namespace Infrastructure.Storage;

public class LocalAvatarStorage : ILocalAvatarStorage
{
    private readonly string _storagePath;

    public LocalAvatarStorage(IConfiguration configuration)
    {
        _storagePath = configuration["AvatarStorage:Path"]
            ?? throw new InvalidOperationException(
                "AvatarStorage:Path не настроен");

        Directory.CreateDirectory(_storagePath);
    }

    public async Task<Result<string>> SaveAsync(
        Stream file,
        string extension)
    {
        try
        {
            var fileName = $"{Guid.NewGuid()}{extension}";
            var filePath = Path.Combine(_storagePath, fileName);

            await using var stream = new FileStream(
                filePath,
                FileMode.CreateNew,
                FileAccess.Write);

            await file.CopyToAsync(stream);

            return Result.Success(fileName);
        }
        catch (IOException)
        {
            return Result.Failure<string>(
                "Не удалось сохранить аватарку");
        }
    }

    public Task<Result> DeleteAsync(string fileName)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(fileName) ||
                Path.GetFileName(fileName) != fileName)
            {
                return Task.FromResult(
                    Result.Failure("Некорректное имя файла"));
            }

            var filePath = Path.Combine(_storagePath, fileName);

            if (File.Exists(filePath))
                File.Delete(filePath);

            return Task.FromResult(Result.Success());
        }
        catch (IOException)
        {
            return Task.FromResult(
                Result.Failure("Не удалось удалить старую аватарку"));
        }
    }
}