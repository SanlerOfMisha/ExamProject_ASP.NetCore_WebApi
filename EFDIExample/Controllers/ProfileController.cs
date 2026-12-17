using AutoMapper;
using BLL.DTO;
using BLL.Services;
using EFDIExample.Contracts;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Serilog;

namespace EFDIExample.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ProfileController(IdentityAuthService _identityAuthService, IMapper mapper) : ControllerBase
    {
        [HttpGet("GetUser")]
        public async Task<IActionResult> GetCurrentUser()
        {
            Log.Information($"Called GetCurrentUser()\n");
            var userId = User.FindFirst("sub")?.Value;

            var user = await _identityAuthService.GetUserByIdAsync(userId!);
            if (user == null)
            {
                Log.Warning($"NotFound GetCurrentUser()\n");
                return NotFound();
            }
            Log.Information($"Succeed GetCurrentUser()\n");
            return Ok(mapper.Map<UserResponse>(user));
        }
        [HttpPost("ChangePassword")]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordRequest request, [FromServices] IValidator<ChangePasswordRequest> validator)
        {
            Log.Information($"Called ChangePassword()\n");
            var userId = User.FindFirst("sub")?.Value;
            if (userId == null)
            {
                Log.Warning($"Unauthorized ChangePassword()\n");
                return Unauthorized(); // this happens when user's id changes but they still authorized
            }

            var validationResult = validator.Validate(request);
            if (!validationResult.IsValid)
            {
                Log.Warning($"BadRequest ChangePassword()\n");
                return BadRequest(validationResult.Errors);
            }


            var result = await _identityAuthService.ChangePasswordAsync(userId, mapper.Map<ChangePasswordDto>(request));
            if (!result)
            {
                Log.Warning($"BadRequest ChangePassword()\n");
                return BadRequest("Failed to change password.");
            }
            Log.Information($"Succeed ChangePassword()\n");
            return Ok("Password has been changed successfully");
        }

    }
}
