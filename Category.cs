namespace ConsoleApp28
{
    public class Category
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
        public bool IsActive { get; set; }

        public List<Book> Books { get; set; }
    }
}