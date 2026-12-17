using BLL.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Domain.Models;
using BLL.DTO;
using EFDIExample.Contracts;
using FluentValidation;
using AutoMapper;

namespace EFDIExample.Controllers
{
    [Route("api/User")]
    [ApiController]
    public class UserController(UserService _userService, IValidator<IdentityRegisterRequest> _registervalidator, IMapper mapper) : ControllerBase
    {
        //private readonly UserService _userService;
        //public UserController(UserService userService,IValidator<RegisterRequest> _registervalidator)
        //{
        //    _userService = userService;
        //}

        //[HttpPost("Register")]
        //public ActionResult Register(UserRegisterDTO user)
        //{
        //    int StatusCode = _userService.AddUser(user);
        //    if (StatusCode == 200)
        //    {
        //        return Ok("New user has been successfully added!");
        //    } else
        //    {
        //        return BadRequest("Incorrect input");
        //    }

        //}
        //[HttpPost("Login")] TODO
        //public ActionResult Login(UserDto user)
        //{
        //    int StatusCode = _userService.LoginUser(user);
        //    if (StatusCode == 200)
        //    {
        //        return Ok("Found user");
        //    } else
        //    {
        //        return BadRequest("Incorrect input");
        //    }
        //}


        [HttpGet("users")]
        public async Task<ActionResult<List<UserResponse>>> GetAll()
        {
            var users = await _userService.GetAllUsersAsync();
            return Ok(mapper.Map<List<UserResponse>>(users));
        }
        [HttpPost("register")]
        public async Task<ActionResult<UserResponse>> Register([FromBody] IdentityRegisterRequest data)
        {
            //1.
            //_userService.AddUser(user);
            //return CreatedAtAction(nameof(GetAll), new {id=user.Id},user)

            //2. RegisterRequest
            //var user = new User
            //{
            //    Name = data.Name,
            //    Email = data.Email,
            //    PasswordHash = data.Password
            //};

            //_userService.AddUser(user);
            //return CreatedAtAction(nameof(GetAll), new { id = user.Id }, user);

            //3. RegisterRequest + Validator
            var validationResult = _registervalidator.Validate(data);

            if(!validationResult.IsValid)
            {
                return BadRequest(validationResult.Errors);
            }

            var user = mapper.Map<UserDto>(data);
            await _userService.AddUserAsync(user);

            var okReturnValue = mapper.Map<UserResponse>(user);
            return Ok(okReturnValue);
        }

        [HttpGet("{id:int:min(1)}")]
        public async Task<ActionResult<UserResponse>> GetUserByIdAsync(string id)
        {
            var user = await _userService.GetUserByIdAsync(id);
            return Ok(mapper.Map<UserResponse>(user));
        }
        [HttpDelete("{id:int:min(1)}")]
        public ActionResult DeleteUserById(string id)
        {
            _userService.Delete(id);
            return Ok("User has been deleted!");
        }

    }
}
