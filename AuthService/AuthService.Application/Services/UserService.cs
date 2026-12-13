using Application.DTOs.Dto;
using Application.DTOs.Requests;
using Application.Interfaces;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Application.Mappings;
using CSharpFunctionalExtensions;

using Domain.ValueObjects;
using FluentValidation;
using Infrastructure.Storage;




namespace Application.Services
{
    public class UserService : IUserService
    {
        private readonly IUsersRepository _usersRepository;
        private readonly IPasswordHasher _passwordHasher;
        private readonly ILocalAvatarStorage _localAvatarStorage;
        private readonly IValidator <UpdateUserDto> _updateUserValidator;
        private readonly IValidator<SetAvatarRequestDto> _avatarValidator;

        public UserService(
            IUsersRepository usersRepository,
            IValidator<UpdateUserDto> updateUserValidator,
            IPasswordHasher passwordHasher,
            ILocalAvatarStorage localAvatarStorage)
        {
            _usersRepository = usersRepository;
            _updateUserValidator = updateUserValidator;
            _passwordHasher = passwordHasher;
            _localAvatarStorage = localAvatarStorage;
        }

        public async Task<Result<UserResponseDto>> GetCurrentUserAsync(Guid id)
        {
            var user = await _usersRepository.GetByIdAsync(id);

            if (user is null)
                return Result.Failure<UserResponseDto>("Пользователь не найден");

            return Result.Success(user.ToResponseDto());

        }

        public async Task<Result<UserResponseDto>> UpdateAsync(
        Guid id,
        UpdateUserDto request)
        {
            var user = await _usersRepository.GetByIdAsync(id);

            if (user is null)
                return Result.Failure<UserResponseDto>("Пользователь не найден");

            var validationResult =
                await _updateUserValidator.ValidateAsync(request);

            if (!validationResult.IsValid)
            {
                var errors = string.Join(
                    "; ",
                    validationResult.Errors.Select(e => e.ErrorMessage));

                return Result.Failure<UserResponseDto>(errors);
            }

        
            string? email = null;

            if (request.Email is not null)
            {
                email = request.Email.Trim().ToLowerInvariant();

                var existingUser = await _usersRepository.GetByEmailAsync(email);

                if (existingUser is not null && existingUser.Id != id)
                    return Result.Failure<UserResponseDto>(
                        "Пользователь с таким Email уже существует");
            }

            string? passwordHash = null;

            if (request.Password is not null)
                passwordHash = _passwordHasher.Generate(request.Password);

         
            var firstName = request.FirstName ?? user.FullName.FirstName;
            var secondName = request.SecondName ?? user.FullName.SecondName;
            var lastName = request.LastName ?? user.FullName.LastName;

            var fullNameResult = FullName.Create(
                firstName,
                secondName,
                lastName);

            if (fullNameResult.IsFailure)
                return Result.Failure<UserResponseDto>(fullNameResult.Error);

            var fullName = fullNameResult.Value;

           
            var phoneNumber = user.PhoneNumber;

            if (request.PhoneNumber is not null)
            {
                var phoneResult = PhoneNumber.Create(request.PhoneNumber);

                if (phoneResult.IsFailure)
                    return Result.Failure<UserResponseDto>(phoneResult.Error);

                phoneNumber = phoneResult.Value;
            }

         
            if (request.City is not null &&
                string.IsNullOrWhiteSpace(request.City))
            {
                return Result.Failure<UserResponseDto>(
                    "Город не может быть пустым");
            }

            var city = request.City?.Trim();

      
            var updated = await _usersRepository.UpdateFieldsAsync(
                id,
                email,
                passwordHash,
                fullName,
                phoneNumber,
                city);

            if (!updated)
                return Result.Failure<UserResponseDto>(
                    "Не удалось обновить пользователя");

            
            var updatedUser = await _usersRepository.GetByIdAsync(id);

            if (updatedUser is null)
                return Result.Failure<UserResponseDto>(
                    "Пользователь не найден после обновления");

            return Result.Success(updatedUser.ToResponseDto());
        }

        public async Task<Result<UserResponseDto>> SetAvatar(
     Guid userId,
     SetAvatarRequestDto request)
        {
            var validationResult = await _avatarValidator.ValidateAsync(request);

            if (!validationResult.IsValid)
            {
                var errors = string.Join(
                    "; ",
                    validationResult.Errors.Select(e => e.ErrorMessage));

                return Result.Failure<UserResponseDto>(errors);
            }

            var user = await _usersRepository.GetByIdAsync(userId);

            if (user is null)
                return Result.Failure<UserResponseDto>("Пользователь не найден");

            var oldAvatarUrl = user.AvatarUrl;

            var extension = Path.GetExtension(request.File.FileName)
                .ToLowerInvariant();

            await using var fileStream = request.File.OpenReadStream();

            var saveResult = await _localAvatarStorage.SaveAsync(fileStream, extension);

            if (saveResult.IsFailure)
                return Result.Failure<UserResponseDto>(saveResult.Error);

            var newFileName = saveResult.Value;
            var newAvatarUrl = $"/avatars/{newFileName}";

            user.UpdateAvatar(newAvatarUrl);

            try
            {
                var updateResult = await _usersRepository.UpdateAsync(user);

                if (updateResult.IsFailure)
                {
                    await _localAvatarStorage.DeleteAsync(newFileName);

                    return Result.Failure<UserResponseDto>(updateResult.Error);
                }
            }
            catch
            {
                await _localAvatarStorage.DeleteAsync(newFileName);
                throw;
            }

            if (!string.IsNullOrWhiteSpace(oldAvatarUrl) &&
                oldAvatarUrl.StartsWith("/avatars/", StringComparison.Ordinal))
            {
                var oldFileName = Path.GetFileName(oldAvatarUrl);

                if (!string.IsNullOrWhiteSpace(oldFileName))
                    await _localAvatarStorage.DeleteAsync(oldFileName);
            }

            return Result.Success(user.ToResponseDto());
        }
    }
}
