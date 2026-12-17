using AutoMapper;
using BLL.DTO;
using DLL.Queries;
using DLL.Repository;
using Domain.Models;
using MediatorExample.MediatR.Commands.MovieCommands;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace BLL.MediatR.Commands.MovieCommands
{
    public class CreateMovieHandler : IRequestHandler<CreateMovieCommand, Movie>
    {
        private readonly IRepository<Movie, MovieFilter> _movieRepository;
        private readonly IMapper _mapper;
       
        public CreateMovieHandler(IRepository<Movie, MovieFilter> movieRepository, IMapper mapper)
        {
            _movieRepository = movieRepository;
            _mapper = mapper;
        }
        public async Task<Movie> Handle(CreateMovieCommand request, CancellationToken cancellationToken)
        {
            var movie = _mapper.Map<Movie>(request);
            await _movieRepository.CreateAsync(movie);
            await _movieRepository.SaveChangesAsync();
            return movie;
        }
    }
}
