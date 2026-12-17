namespace EFDIExample.Contracts
{
    public class FilterRequest
    {
        public int? Id { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public string? Country { get; set; }
        public string? Key { get; set; }
        public string? Genre { get; set; }
        public int? Year { get; set; }
    }
}
