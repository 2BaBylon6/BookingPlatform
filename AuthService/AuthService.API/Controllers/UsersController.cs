
using Application.DTOs.Requests;
using Application.Interfaces.Services;
using Application.Services;
using AuthService.API.Contracts.Requests;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AuthService.API.Controllers
{
    [Route("api/users")]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _usersService;
        
        public UsersController(IUserService usersService)
        {
            _usersService = usersService;
        }

        [HttpGet("current")]
        [Authorize]
        public async Task<IActionResult> Get()
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!Guid.TryParse(userIdClaim, out var Id))
                return Unauthorized(new { message = "Некорректный токен" });

            var result = await _usersService.GetCurrentUserAsync(Id);
    
            return result.IsSuccess ? Ok(result.Value) : NotFound(result.Error);
        }

        [HttpPatch("update")]
        [Authorize]
        public async Task<IActionResult> Update(
        [FromBody] UpdateProfileRequest request)
        {
            var userId = Guid.Parse(
                User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var dto = new UpdateUserDto(
                request.Email,
                request.Password,
                request.FirstName,
                request.SecondName,
                request.LastName,
                request.PhoneNumber,
                request.City
            );

            var result = await _usersService.UpdateAsync(userId, dto);

            if (result.IsFailure)
                return BadRequest(new { message = result.Error });

            return Ok(result.Value);
        }

        [HttpPost("avatar")]
        [Authorize]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> SetAvatar([FromForm] setAvatarRequest request)
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!Guid.TryParse(userIdClaim, out var userId))
                return Unauthorized();
            var dto = new SetAvatarRequestDto
            {
                File = request.File
            };

            var result = await _usersService.SetAvatar(userId,dto );

            if(result.IsFailure) 
                return BadRequest( result.Error);

            return Ok(result);
        }
        

    }
}
