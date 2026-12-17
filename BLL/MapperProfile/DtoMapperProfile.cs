using AutoMapper;
using BLL.DTO;
using Domain.Models;
using MediatorExample.MediatR.Commands.MovieCommands;
using System;
using System.Collections.Generic;
using System.Text;

namespace BLL.MapperProfile
{
    public class DtoMapperProfile : Profile
    {
        public DtoMapperProfile()
        {
            CreateMap<User, UserDto>().ReverseMap();
            CreateMap<Movie, MovieDto>().ReverseMap();
            CreateMap<MovieComment, MovieCommentDto>()
                .ForMember(dest => dest.MovieTitle,
                opt => opt.MapFrom(src => src.Movie != null 
                                        ? src.Movie.Name ?? "" 
                                        : ""))
                .ForMember(dest => dest.User,
                opt => opt.MapFrom(src => src.User != null 
                                        ? src.User.UserName ?? "Deleted User" 
                                        : "Deleted User"))
                .ReverseMap()
                .ForMember(dest => dest.Movie, opt=>opt.Ignore())
                .ForMember(dest => dest.MovieId, opt => opt.Ignore())
                .ForMember(dest => dest.User, opt => opt.Ignore())
                .ForMember(dest => dest.UserId, opt => opt.Ignore());


            CreateMap<Movie, CreateMovieCommand>().ReverseMap();
            CreateMap<Movie, CreateMovieDto>().ReverseMap();

            CreateMap<SubscriptionPlan, SubscriptionPlanDto>().ReverseMap();
            CreateMap<UserSubscription, UserSubscriptionDto>()
                .ForMember(dest => dest.PlanName,
                    opt => opt.MapFrom(src => src.SubscriptionPlan.Name))
                .ForMember(dest => dest.Level,
                    opt => opt.MapFrom(src => src.SubscriptionPlan.Level))
                .ForMember(dest => dest.Price,
                    opt => opt.MapFrom(src => src.SubscriptionPlan.Price))
                .ForMember(dest => dest.IsActive,
                    opt => opt.MapFrom(src => src.ExpiresAtUtc > DateTime.UtcNow));

            CreateMap<Movie, MovieViewingDto>();

        }

    }
}
