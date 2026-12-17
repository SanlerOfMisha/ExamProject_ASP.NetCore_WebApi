using AutoMapper;
using BLL.DTO;
using DLL.Queries;
using DLL.Repository;
using Domain.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace BLL.Services
{
    public class MovieCommentService
    {
        private readonly ICommentRepository<MovieComment> _commentRepository;
        private readonly IUserRepository _userRepository;
        private readonly IRepository<Movie, MovieFilter> _movieRepository;
        private readonly IMapper _mapper;
        public MovieCommentService(ICommentRepository<MovieComment> commentRepository, IRepository<Movie, MovieFilter> movieRepository, IUserRepository userRepository, IMapper mapper)
        {
            _commentRepository = commentRepository;
            _userRepository = userRepository;
            _movieRepository = movieRepository;
            _mapper = mapper;
        }

        public async Task<List<MovieCommentDto>> GetAllMovieCommentsAsync() => _mapper.Map<List<MovieCommentDto>>(await _commentRepository.GetAllAsync());
        public async Task<int> CreateAsync(MovieCommentDto movieCommentDto)
        {
            var existingMovies = await _movieRepository.GetAllAsync();
            var existingUsers = await _userRepository.GetAllUsersAsync();

            var user = existingUsers.FirstOrDefault(u => u.UserName == movieCommentDto.User);
            var movie = existingMovies.FirstOrDefault(m => m.Name == movieCommentDto.MovieTitle);

            if (movie  == null)
            {
                return 404;
            }
            if (user == null)
            {
                return 404;
            }

            var comment = new MovieComment
            {
                Comment = movieCommentDto.Comment,
                MovieId = movie.Id,
                UserId = user.Id,
                PublishTime = DateTime.UtcNow,
            };

            await _commentRepository.CreateAsync(comment);
            await _commentRepository.SaveChangesAsync();
            return 201;

        }
        public async Task DeleteCommentAsync(int id)
        {
            var existingMovie = await _commentRepository.GetByIdAsync(id);
            if (existingMovie != null)
            {
                _commentRepository.Delete(existingMovie);
                await _commentRepository.SaveChangesAsync();
            }
        }
        public async Task<MovieCommentDto?> GetByIdAsync(int id) => _mapper.Map<MovieCommentDto>(await _commentRepository.GetByIdAsync(id));
        public async Task<int> UpdateAsync(MovieCommentDto movieCommentDto)
        {
            var movie = await _commentRepository.GetByIdForUpdateAsync(movieCommentDto.Id);

            if (movie == null)
            {
                return 404;
            }

            _mapper.Map(movieCommentDto, movie);
            await _commentRepository.UpdateAsync(movie);
            return 200;
        }


    }
}
