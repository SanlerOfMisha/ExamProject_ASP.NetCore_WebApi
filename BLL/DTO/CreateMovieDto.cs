using System;
using System.Collections.Generic;
using System.Text;

namespace BLL.DTO
{
    public class CreateMovieDto
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime ReleaseDate { get; set; }
        public string Genre { get; set; } = string.Empty;
        public string Director { get; set; } = string.Empty;
        public string PosterUrl { get; set; } = string.Empty;
        public string MovieUrl { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
        public bool IsPublished { get; set; } = false;
    }
}
