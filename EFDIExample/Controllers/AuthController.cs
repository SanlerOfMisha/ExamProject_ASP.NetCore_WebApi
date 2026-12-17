using AutoMapper;
using BLL.DTO;
using BLL.Models.Result;
using BLL.Services;
using EFDIExample.Contracts;
using EFDIExample.Validators;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EFDIExample.Controllers
{
    [Route("api/Auth")]
    [ApiController]
    public class AuthController(IdentityAuthService _identityAuthService, IValidator<IdentityRegisterRequest> _registervalidator, IValidator<IdentityLoginRequest> _loginvalidator, IMapper mapper) : ControllerBase
    {
        [HttpGet("users")]
        public async Task<ActionResult<UserResponse>> GetAllUsersAsync()
        {
            return Ok(mapper.Map<List<UserResponse>>(await _identityAuthService.GetUsersAsync()));
        }

        [HttpPost("register")]
        public async Task<ActionResult<RegistrationResult>> Register([FromBody] IdentityRegisterRequest data)
        {
            var validationResult = _registervalidator.Validate(data);

            if (!validationResult.IsValid)
            {
                return BadRequest(validationResult.Errors);
            }

            var user = mapper.Map<UserDto>(data);
            var result = await _identityAuthService.RegisterUserAsync(user, data.Password);
            if (result.Success)
            {
                return Ok(result);
            } else
            {
                return BadRequest(result.Errors);
            }
        }

        [HttpPost("login")]

        public async Task<ActionResult<LoginResponseDto>> Login([FromBody] IdentityLoginRequest data)
        {
            var validationResult = _loginvalidator.Validate(data);

            if(!validationResult.IsValid)
            {
                return BadRequest(validationResult.Errors);
            }
            var loginDTO = mapper.Map<LoginDTO>(data);
            var loginResponse = await _identityAuthService.LoginAsync(loginDTO);
            return Ok(loginResponse);
        }

        [AllowAnonymous]
        [HttpPost("refresh-token")]
        public async Task<ActionResult<LoginResponseDto>> RefreshToken([FromBody] RefreshTokenRequest data, [FromServices] IValidator<RefreshTokenRequest> validator)
        {
            var validationResult = validator.Validate(data);
            if (!validationResult.IsValid)
            {
                return BadRequest(validationResult.Errors);
            }
            var loginResponse = await _identityAuthService.RefreshTokenAsync(data.RefreshToken);
            if (loginResponse == null)
            {
                return Unauthorized(new { message = "Invalid or expired refresh token." });
            }
            return Ok(loginResponse);
        }

        [AllowAnonymous]
        [HttpPost("logout")]
        public async Task<IActionResult> Logout([FromBody] RefreshTokenRequest data, [FromServices] IValidator<RefreshTokenRequest> validator)
        {
            var validationResult = validator.Validate(data);
            if (!validationResult.IsValid)
            {
                return BadRequest(validationResult.Errors);
            }
            await _identityAuthService.LogoutAsync(data.RefreshToken);
            return Ok(new { message = "Logged out successfully" });
        }
    }
}
