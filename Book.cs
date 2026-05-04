using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace ConsoleApp28
{
    public class Book
    {
        public int ID { get; set; }
        public string? Title { get; set; }
        public string ISBN { get; set; }
        public decimal Price { get; set; }
        public int NumberOfPages { get; set; }
        public int PublishedYear { get; set; }
        public bool InStock { get; set; }

        public Author Author { get; set; }
        public int AuthorID { get; set; }
        public Category Category { get; set; }
        public int CategoryID { get; set; }
    }
}
