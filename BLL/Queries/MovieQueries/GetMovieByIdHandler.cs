using BLL.Queries.MovieQueries;
using DLL.Context;
using DLL.Queries;
using DLL.Repository;
using Domain.Models;

using MediatR;

namespace MediatorExample.Queries.MovieQueries
{
    public class GetMovieByIdHandler : IRequestHandler<GetMovieByIdQuery, Movie?>
    {
        private readonly IRepository<Movie, MovieFilter> movieRepository;
        public GetMovieByIdHandler(IRepository<Movie, MovieFilter> _movieRepository)
        {
            movieRepository = _movieRepository;
        }
        public async Task<Movie?> Handle(GetMovieByIdQuery request, CancellationToken cancellationToken)
        {
            return await movieRepository.GetByIdAsync(request.Id);
        }
    }
}
