using System;
using System.Collections.Generic;
using System.Text;

namespace BLL.DTO
{
    public class MovieCommentDto
    {
        public int Id { get; set; }
        public string Comment { get; set; } = string.Empty;
        public DateTime PublishTime { get; set; }
        public string MovieTitle { get; set; } = string.Empty;
        public string User { get; set; } = string.Empty;
    }
}
