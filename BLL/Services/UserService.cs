using Domain.Models;
using BLL.DTO;
using System.Net.Cache;
using AutoMapper;
using DLL.Repository;
namespace BLL.Services
{
    public class UserService
    {
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;
        public UserService(IUserRepository userRepository, IMapper mapper)
        {
            _userRepository = userRepository;
            _mapper = mapper;
        }
        public async Task<List<UserDto>> GetAllUsersAsync() => _mapper.Map<List<UserDto>>(await _userRepository.GetAllUsersAsync());

        public async Task<UserDto?> GetUserByEmailAsync(string email) => _mapper.Map<UserDto?>(await _userRepository.GetByEmailAsync(email));
        public async Task<UserDto?> GetUserByIdAsync(string id) => _mapper.Map<UserDto?>(await _userRepository.GetByIdAsync(id));
        public async Task<bool?> EmailExistsAsync(string email) => await _userRepository.EmailExistsAsync(email);
        public async Task<int> AddUserAsync(UserDto userDto)
        {
            var user = _mapper.Map<User>(userDto);
            await _userRepository.AddUserAsync(user);
            await _userRepository.SaveChangesAsync();
            return 200;
        }

        //public int LoginUser(UserDto data)
        //{
        //    var result = _userRepository.NameCheck(data.Name, data.PasswordHash);
        //    if (result)
        //    {
        //        return 200;
        //    }
        //    return 400;
        //}

        public void Delete(string id) => _userRepository.DeleteById(id);
    }
}
