using Domain.Models;
using MediatR;
using System.ComponentModel.DataAnnotations;
namespace MediatorExample.MediatR.Commands.MovieCommands
{
    public class CreateMovieCommand : IRequest<Movie>
    {
        [Required]
        public string Name { get; set; } = string.Empty;
        [Required]
        public string Description { get; set; } = string.Empty;
        [Required]
        public string Genre { get; set; } = string.Empty;
        [Required]
        public string Director { get; set; } = string.Empty;
        [Required]
        public string PosterUrl { get; set; } = string.Empty;
        [Required]
        public string MovieUrl { get; set; } = string.Empty;
        [Required]
        public string Country { get; set; } = string.Empty;
    }
}
