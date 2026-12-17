using AutoMapper;
using BLL.DTO;
using Domain.Models;
using EFDIExample.Contracts;
using Microsoft.AspNetCore.Identity.Data;
using IdentityRegisterRequest = EFDIExample.Contracts.IdentityRegisterRequest;

namespace EFDIExample.MapperProfiles
{
    public class RequestResponceProfile : Profile
    {
        public RequestResponceProfile() 
        {
            CreateMap<MovieRequest, MovieDto>().ReverseMap();
            CreateMap<MovieResponce, MovieDto>().ReverseMap();
            CreateMap<FilterRequest, FilterDTO>().ReverseMap();

            CreateMap<LoginRequest, UserDto>().ReverseMap();
            CreateMap<UserResponse, UserDto>().ReverseMap();
            CreateMap<IdentityRegisterRequest, UserDto>().ReverseMap();
            CreateMap<IdentityLoginRequest, LoginDTO>().ReverseMap();
            CreateMap<LoginResponse, LoginResponseDto>().ReverseMap();

            CreateMap<MovieCommentResponce, MovieCommentDto>().ReverseMap();
            CreateMap<MovieCommentRequest, MovieCommentDto>().ReverseMap();

            CreateMap<ChangePasswordRequest, ChangePasswordDto>().ReverseMap();


        }
    }
}
