using Domain.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace BLL.Queries.MovieQueries
{
    public class GetMovieByIdQuery : IRequest<Movie?>
    {
        public int Id { get; set; }
    }
}
