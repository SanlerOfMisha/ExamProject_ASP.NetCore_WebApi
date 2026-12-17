using AutoMapper;
using BLL.DTO;
using DLL.Queries;
using DLL.Repository;
using Domain.Enums;
using Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace BLL.Services
{
    public class MovieService
    {
        private readonly IRepository<Movie, MovieFilter> _movieRepository;
        private readonly IUserSubscriptionRepository _userSubRepository;
        private readonly IMapper _mapper;
        public MovieService(IRepository<Movie, MovieFilter> _movieRepository, IUserSubscriptionRepository userSubRepository, IMapper _mapper)
        {
            this._movieRepository = _movieRepository;
            _userSubRepository = userSubRepository;
            this._mapper = _mapper;
        }
        public async Task<List<MovieDto>> GetAllMoviesAsync() => _mapper.Map<List<MovieDto>>(await _movieRepository.GetAllAsync());
        public async Task<List<MovieDto>> GetPublishedMoviesAsync() => _mapper.Map<List<MovieDto>>(await _movieRepository.GetAllPublishedAsync());
        public async Task<MovieDto?> GetMovieByIdAsync(int id) => _mapper.Map<MovieDto>(await _movieRepository.GetByIdAsync(id));
        public async Task<int> AddMovieAsync(MovieDto movieDto)
        {
            var movie = _mapper.Map<Movie>(movieDto);
            await _movieRepository.CreateAsync(movie);
            await _movieRepository.SaveChangesAsync();
            return 201;
        }

        public async Task<int> UpdateMovieAsync(MovieDto movieDto)
        {
            var existingMovie = await _movieRepository.GetByIdAsync(movieDto.Id);
            if (existingMovie == null) return 404;

            existingMovie.Name = movieDto.Name;
            existingMovie.Description = movieDto.Description;
            existingMovie.ReleaseDate = movieDto.ReleaseDate;
            existingMovie.Genre = movieDto.Genre;
            existingMovie.Director = movieDto.Director;
            existingMovie.PosterUrl = movieDto.PosterUrl;
            existingMovie.Country = movieDto.Country;
            existingMovie.RequiredSubscriptionLevel = movieDto.RequiredSubscriptionLevel;

            await _movieRepository.UpdateAsync(existingMovie);
            await _movieRepository.SaveChangesAsync();
            return 200;
        }

        public async Task DeleteMovieAsync(int id)
        {
            var movie = await _movieRepository.GetByIdAsync(id);
            if (movie != null)
            {
                _movieRepository.Delete(movie);
                await _movieRepository.SaveChangesAsync();
            }
        }

        public async Task<List<MovieDto>> SearchMoviesAsync(MovieFilter filter)
        {
            //var movies = await movieRepository.SearchAsync(filter);
            //return _mapper.Map<List<MovieDto>>(movies);
            return _mapper.Map<List<MovieDto>>(await _movieRepository.SearchAsync(filter));
        }

        public async Task<List<MovieDto>> SearchMoviesConditionAsync(FilterDTO filter)
        {
            return _mapper.Map<List<MovieDto>>(await _movieRepository.SearchByConditionAsync(x=> 
            x.Id == filter.Id ||
            x.Name == filter.Name ||
            x.Description == filter.Description ||
            x.Country == filter.Country ||
            x.ReleaseDate.Year == filter.Year ||
            x.Genre == filter.Genre));

        }

        public async Task<int> PublishMovie(int id, bool isPublish = true)
        {
            var existingMovie = await _movieRepository.GetByIdAsync(id);
            if (existingMovie == null) return 404;

            existingMovie.IsPublished = isPublish;
            await _movieRepository.UpdateAsync(existingMovie);
            await _movieRepository.SaveChangesAsync();
            return 200;
        }

        public async Task<MovieViewingDto?> GetMovieViewingAsync(int id)
        {
            var movie = await _movieRepository.GetByIdAsync(id);
            if (movie == null || !movie.IsPublished) return null;

            return _mapper.Map<MovieViewingDto>(movie);
        }
        public async Task<List<MovieDto>> GetAvailableMoviesAsync(string userId)
        {
            var activeSubscription = await _userSubRepository.GetActiveSubscriptionAsync(userId);

            var userLevel = activeSubscription?.SubscriptionPlan.Level ?? SubscriptionLevel.Free;

            var movies = await _movieRepository.SearchByConditionAsync(m =>
                m.IsPublished &&
                (int)m.RequiredSubscriptionLevel <= (int)userLevel);

            return _mapper.Map<List<MovieDto>>(movies);
        }
    }
}
