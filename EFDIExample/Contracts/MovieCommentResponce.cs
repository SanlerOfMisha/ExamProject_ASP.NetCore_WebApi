using Domain.Models;

namespace EFDIExample.Contracts
{
    public class MovieCommentResponce
    {
        public int Id { get; set; }
        public string Comment { get; set; } = string.Empty;
        public DateTime PublishTime { get; set; }
        public string MovieTitle { get; set; } = string.Empty;
        public string User { get; set; } = string.Empty;
    }
}
