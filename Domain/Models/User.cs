using Domain.Enums;
using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace Domain.Models
{
    public class User : IdentityUser
    {
        public string DisplayName { get; set; } = string.Empty;
        public string PhotoPath { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public List<MovieComment> MovieComments { get; set; } = new List<MovieComment>();
        public List<Movie> OldMovies { get; set; } = new List<Movie>();
        public UserSubscription? Subscription { get; set; }
    }
}
