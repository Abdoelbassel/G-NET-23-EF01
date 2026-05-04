namespace ConsoleApp28
{
    public class Author
    {
        public int ID { get; set; }
        public string? FNamE { get; set; }
        public string? LName { get; set; }
        public string? Email { get; set; }
        public string? Bio { get; set; }
        public DateTime BirthDate { get; set; }
        
        public List<Book> Books { get; set; }

    }
}