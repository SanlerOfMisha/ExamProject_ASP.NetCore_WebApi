using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Models
{
    public class MovieComment
    {
        public int Id { get; set; }
        public string Comment { get; set; } = string.Empty;
        public DateTime PublishTime { get; set; }
        public int MovieId { get; set; }
        public Movie? Movie { get; set; }
        public string? UserId { get; set; }
        public User? User { get; set; }

    }
}
