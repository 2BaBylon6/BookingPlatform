using Application.DTOs.Requests;
using Application.DTOs.Response;
using Application.Interfaces;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Application.Mappings;
using CSharpFunctionalExtensions;
using Domain.Enums;
using Domain.Models;
using Domain.ValueObjects;
using FluentValidation;
using Infrastructure.Security;



namespace Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly IPasswordHasher _passwordHasher;
        private readonly IUsersRepository _usersRepository;
        private readonly IRefreshTokenRepository _refreshTokenRepository;
        private readonly IJwtService _jwtService;
        private readonly IValidator<RegisterUserDto> _regValidator;
        private readonly IValidator<LoginUserDto> _logValidator;


        public AuthService(
            IPasswordHasher passwordHasher,
            IUsersRepository usersRepository,
            IJwtService jwtService,
            IValidator<RegisterUserDto> regValidator,
            IValidator<LoginUserDto> logValidator
,
            IRefreshTokenRepository refreshTokenRepository)
        {
            _passwordHasher = passwordHasher;
            _usersRepository = usersRepository;
            _jwtService = jwtService;
            _regValidator = regValidator;
            _logValidator = logValidator;
            _refreshTokenRepository = refreshTokenRepository;
        }

        public async Task<Result<AuthResponseDto>> RegisterAsync(
     RegisterUserDto register)
        {
            var validationResult = await _regValidator.ValidateAsync(register);
            if (!validationResult.IsValid)
            {
                var errors = string.Join("; ", validationResult.Errors.Select(e => e.ErrorMessage));
                return Result.Failure<AuthResponseDto>(errors);
            }

            if (await _usersRepository.ExistsEmailAsync(register.Email.Trim().ToLowerInvariant()))
                return Result.Failure<AuthResponseDto>("Пользователь с таким email уже существует");

            var hashPassword = _passwordHasher.Generate(register.Password);
            var fullName = FullName.Create(register.FirstName, register.SeconName, register.LastName);
            var phoneNumber = PhoneNumber.Create(register.PhoneNumber);

            if (fullName.IsFailure)
                return Result.Failure<AuthResponseDto>(fullName.Error);

            if (phoneNumber.IsFailure)
                return Result.Failure<AuthResponseDto>(phoneNumber.Error);

            var userResult = User.Create(register.Email.Trim().ToLowerInvariant(), hashPassword, null, fullName.Value, phoneNumber.Value, UserRole.User.ToString());

            if (userResult.IsFailure)
                return Result.Failure<AuthResponseDto>(userResult.Error);

            var user = userResult.Value;
            await _usersRepository.AddAsync(user);
       

            var authResponse = await GenerateAuthResponseAsync(user);

            return Result.Success(authResponse);


        }

        public async Task<Result<AuthResponseDto>> LoginAsync(LoginUserDto request)
        {
            var validationResult = await _logValidator.ValidateAsync(request);
            if (!validationResult.IsValid)
            {
                var errors = string.Join("; ", validationResult.Errors.Select(e => e.ErrorMessage));
                return Result.Failure<AuthResponseDto>(errors);
            }

            var user = await _usersRepository.GetByEmailAsync(request.Email.Trim().ToLowerInvariant());
            if (user is null)
                return Result.Failure<AuthResponseDto>("Неверный email или пароль");

            const string dummyHash = "$2a$10$T/ODsxXawYB1UyNx/FGBNOGgG93wkNZtCAyzr9BqXnIc2EYQyuJGa";
            var result = await _passwordHasher.VerifyAsync(
                request.Password,
                user.Password ?? dummyHash);

            if (user is null || !result)
                return Result.Failure<AuthResponseDto>("Неверный email или пароль");


            var authResponse = await GenerateAuthResponseAsync(user);

            return Result.Success(authResponse);
        }
        public async Task<Result> LogoutAsync(string refreshToken)
        {
            if (string.IsNullOrWhiteSpace(refreshToken))
                return Result.Success();

            var tokenHash = _jwtService.HashRefreshToken(refreshToken);

            var storedToken = await _refreshTokenRepository.GetByHashAsync(tokenHash);

            if (storedToken is null || !storedToken.IsActive())
                return Result.Success();

            storedToken.Revoke();

            await _refreshTokenRepository.UpdateAsync(storedToken);

            return Result.Success();
        }

        public async Task<Result<AuthResponseDto>> RefreshAsync(string refreshToken)
        {
            if (string.IsNullOrWhiteSpace(refreshToken))
                return Result.Failure<AuthResponseDto>("Refresh token отсутствует");

            var tokenHash = _jwtService.HashRefreshToken(refreshToken);

            var storedToken = await _refreshTokenRepository.GetByHashAsync(tokenHash);

            if (storedToken is null || !storedToken.IsActive())
                return Result.Failure<AuthResponseDto>("Refresh token недействителен");

            var user = await _usersRepository.GetByIdAsync(storedToken.UserId);

            if (user is null)
                return Result.Failure<AuthResponseDto>("Пользователь не найден");

           
            storedToken.Revoke();

            await _refreshTokenRepository.UpdateAsync(storedToken);

            
            var authResponse = await GenerateAuthResponseAsync(user);

            return Result.Success(authResponse);
        }
        private async Task<AuthResponseDto> GenerateAuthResponseAsync(User user)
        {
            var accessToken = _jwtService.GenerateToken(user);

            var refreshToken = _jwtService.GenerateRefreshToken();

            var refreshTokenHash = _jwtService.HashRefreshToken(refreshToken);

            var refreshTokenModel = RefreshToken.Create(
                user.Id,
                refreshTokenHash,
                DateTimeOffset.UtcNow.AddDays(7)
            );

            await _refreshTokenRepository.AddAsync(refreshTokenModel);

            return new AuthResponseDto(
                accessToken,
                refreshToken,
                user.ToResponseDto()
            );
        }
    }
}
