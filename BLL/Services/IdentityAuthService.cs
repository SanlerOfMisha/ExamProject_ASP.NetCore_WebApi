using AutoMapper;
using BLL.DTO;
using BLL.Models.Result;
using DLL.Repository;
using Domain.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace BLL.Services
{
    public class IdentityAuthService
    {
        private readonly UserManager<User> _userManager;
        private readonly SignInManager<User> _signInManager;

        private readonly IRefreshTokenRepository _refreshTokenRepository;
        private readonly JwtTokenService _tokenService;
        private readonly IMapper _mapper;
        public IdentityAuthService(UserManager<User> userManager, SignInManager<User> signInManager, IMapper mapper, JwtTokenService jwtTokenService, IRefreshTokenRepository refreshTokenRepository)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _mapper = mapper;
            _tokenService = jwtTokenService;
            _refreshTokenRepository = refreshTokenRepository; 
        }

        public async Task<RegistrationResult> RegisterUserAsync(UserDto userDto, string password)
        {
            var user = _mapper.Map<User>(userDto);
            user.Id = Guid.NewGuid().ToString();
            var result = await _userManager.CreateAsync(user, password);
            if (result.Succeeded)
            {
                await _userManager.AddToRoleAsync(user, "User");

                return new RegistrationResult
                {
                    Success = true,
                    UserId = user.Id,
                    Errors = Array.Empty<string>()
                };
            } else
            {
                return new RegistrationResult
                {
                    Success = false,
                    UserId = null,
                    Errors = result.Errors.Select(e => e.Description).ToArray()
                };
            }
        }

        public async Task<LoginResponseDto> LoginAsync(LoginDTO loginDto)
        {
            var user = await _userManager.FindByNameAsync(loginDto.Login);
            if (user == null)
            {
                return null;
            }

            var result = await _signInManager.CheckPasswordSignInAsync(user, loginDto.Password, true);
            if (!result.Succeeded)
            {
                return null;
            }

            return await CreateSessionAsync(user);
        
        }
        public async Task<bool> ValidateUserCredentialsAsync(LoginDTO loginDTO)
        {
            var user = await _userManager.FindByNameAsync(loginDTO.Login);
            if (user == null)
            {
                return false;
            }
            var result = await _signInManager.CheckPasswordSignInAsync(user, loginDTO.Password, true);
            return result.Succeeded;
        }

        public async Task<List<UserDto>> GetUsersAsync()
        {
            var result = await _userManager.Users.AsNoTracking().ToListAsync();
            var users = _mapper.Map<List<UserDto>>(result);
            return users;
        }
        public async Task<UserDto> GetUserByIdAsync(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (null == user)
            {
                return null;
            }
            return _mapper.Map<UserDto>(user);
        }
        public async Task<bool> ChangePasswordAsync(string userId, ChangePasswordDto changePasswordDto)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return false;
            }
            var result = await _userManager.ChangePasswordAsync(user, changePasswordDto.CurrentPassword, changePasswordDto.NewPassword);
            return result.Succeeded;
        }

        private async Task<LoginResponseDto> CreateSessionAsync(User user)
        {
            var roles = await _userManager.GetRolesAsync(user);

            var response = _tokenService.CreateToken(user, roles.ToList());
            var refreshToken = _tokenService.GenerateRefreshToken();
            var session = new RefreshToken
            {
                TokenHash = _tokenService.HashRefreshToken(refreshToken),
                UserId = user.Id,
                ExpiresAtUtc = DateTime.UtcNow.AddDays(int.Parse("7")),
                SecurityStamp = await _userManager.GetSecurityStampAsync(user),
            };
            await _refreshTokenRepository.AddAsync(session);
            response.RefreshToken = refreshToken;
            response.RefreshTokenExpiresAtUtc = session.ExpiresAtUtc;
            return response;
        }

        public async Task<LoginResponseDto?> RefreshTokenAsync(string refreshToken)
        {
            var hashedToken = _tokenService.HashRefreshToken(refreshToken);
            var existingToken = await _refreshTokenRepository.GetByHashAsync(hashedToken);
            if (existingToken == null || existingToken.RevokeAtUtc != null || existingToken.ExpiresAtUtc <= DateTime.UtcNow)
            {
                return null;
            }
            var user = await _userManager.FindByIdAsync(existingToken.UserId);
            if (user == null)
            {
                return null;
            }
            var stamp = await _userManager.GetSecurityStampAsync(user);

            if (stamp != existingToken.SecurityStamp)
            {
                return null;
            }
            if (await _userManager.IsLockedOutAsync(user))
            {
                return null;
            }

            if (! await _signInManager.CanSignInAsync(user))
            {
                return null;
            }

            var newRefreshToken = _tokenService.GenerateRefreshToken();
            var newHashedToken = _tokenService.HashRefreshToken(newRefreshToken);

            var tokenRotated = await _refreshTokenRepository.RotateToken(hashedToken, newHashedToken);
            if (!tokenRotated)
            {
                return null;
            }

            var roles = await _userManager.GetRolesAsync(user);
            var response = _tokenService.CreateToken(user, roles.ToList());
            response.RefreshToken = newRefreshToken;
            response.RefreshTokenExpiresAtUtc = DateTime.UtcNow.AddDays(int.Parse("7"));
            return response;
        }

        public async Task LogoutAsync(string token)
        {
            var hashedToken = _tokenService.HashRefreshToken(token);

            await _refreshTokenRepository.RevokeAsync(hashedToken);
        }
    }
}
