using Application.DTOs.Requests;
using Application.DTOs.Response;
using Application.Interfaces.Services;
using AuthService.API.Contracts.Requests;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;


namespace AuthService.API.Controllers
{
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("register")]
        [AllowAnonymous]
        public async Task<IActionResult> Register(
            [FromBody] RegisterUserRequest request)
        {
            var dto = new RegisterUserDto(
                request.Email,
                request.Password,
                request.FirstName,
                request.SecondName,
                request.LastName,
                request.PhoneNumber,
                request.City
            );

            var result = await _authService.RegisterAsync(dto);

            if (result.IsFailure)
                return BadRequest(new { message = result.Error });

            SetTokenCookies(result.Value);

            return Ok(result.Value.User);
        }

        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login([FromBody] LoginUserRequest request)
        {
            var dto = new LoginUserDto(
                request.Email, 
                request.Password
            );

            var result = await _authService.LoginAsync(dto);

            if (result.IsFailure)
                return BadRequest(new { message = result.Error });

            SetTokenCookies(result.Value);

            return Ok(result.Value.User);
        }

        [HttpPost("refresh")]
        [AllowAnonymous]
        public async Task<IActionResult> Refresh()
        {
            var refreshToken = Request.Cookies["refresh-kudar"];

            var result = await _authService.RefreshAsync(refreshToken ?? "");
            if (result.IsFailure)
                return Unauthorized(new { message = result.Error });

            SetTokenCookies(result.Value);

            return Ok(result.Value.User);
        }

        [HttpPost("logout")]
        [AllowAnonymous]
        public async Task<IActionResult> Logout()
        {
            var refreshToken = Request.Cookies["refresh-kudar"];

            await _authService.LogoutAsync(refreshToken ?? "");

            Response.Cookies.Delete("kudar");

            Response.Cookies.Delete("refresh-kudar", new CookieOptions
            {
                Path = "/api/auth"
            });

            return Ok(new { message = "Выход выполнен" });
        }
        private void SetTokenCookies(AuthResponseDto result)
        {
            Response.Cookies.Append("kudar", result.AccessToken,
                new CookieOptions
                {
                    HttpOnly = true,
                    Secure = true,
                    SameSite = SameSiteMode.Lax,
                    Expires = DateTimeOffset.UtcNow.AddMinutes(15)
                });

            Response.Cookies.Append("refresh-kudar", result.RefreshToken,
                new CookieOptions
                {
                    HttpOnly = true,
                    Secure = true,
                    SameSite = SameSiteMode.Lax,
                    Expires = DateTimeOffset.UtcNow.AddDays(7),
                    Path = "/api/auth"
                });
        }

    }
}
