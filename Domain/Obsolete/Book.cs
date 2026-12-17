namespace Domain.Obsolete
{
    public class Book
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int PageCount { get; set; }
        public int? AuthorId { get; set; }
        public Author? Author { get; set; }
    }
}
