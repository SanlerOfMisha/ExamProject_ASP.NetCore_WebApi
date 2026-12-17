namespace Domain.Obsolete
{
    public class Author
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Surname { get; set; } = string.Empty;
        public List<Book> Books { get; set; } = new List<Book>();

    }
}