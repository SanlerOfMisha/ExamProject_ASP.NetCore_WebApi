namespace BLL.DTO
{
    public class BookCreateDTO
    {
        public string Name { get; set; } = string.Empty;
        public int PageCount { get; set; }
        public string AuthorName { get; set; } = string.Empty;
        public string AuthorSurname { get; set; } = string.Empty;

    }
}
