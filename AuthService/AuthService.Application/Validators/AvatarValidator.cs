

using Application.DTOs.Requests;
using FluentValidation;
using Microsoft.AspNetCore.Http;

namespace Application.Validators
{
    public class AvatarValidator : AbstractValidator<SetAvatarRequestDto>
    {
        private const long MaxFileSize = 5 * 1024 * 1024; 
        private static readonly string[] AllowedExtensions = [".jpg", ".jpeg", ".png", ".webp"];

        public AvatarValidator()
        {
            RuleFor(x => x.File)
                .NotNull().WithMessage("Файл обязателен")
                .Must(f => f!.Length > 0).WithMessage("Файл не должен быть пустым")
                .Must(f => f!.Length <= MaxFileSize).WithMessage("Размер файла не должен превышать 5 МБ")
                .Must(HasValidExtension).WithMessage("Недопустимое расширение файла")
                .Must(HasValidContentType).WithMessage("Недопустимый тип содержимого");
        }

        private static bool HasValidExtension(IFormFile? file)
        {
            if (file is null) return false;
            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            return AllowedExtensions.Contains(ext);
        }

        private static bool HasValidContentType(IFormFile? file)
        {
            if (file is null) return false;
            return file.ContentType is "image/jpeg" or "image/png" or "image/webp";
        }
    }
}
