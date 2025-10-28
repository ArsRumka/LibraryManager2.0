using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManager.Domain.Entities
{
    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public int PublishedYear { get; set; } 
        public int AuthorId { get; set; }
        public Author? Author { get; set; } = null;

        public Book() { }   

        public Book(string title,  int publishedYear, Author author)
        {
            Title = title;
            PublishedYear = publishedYear;
            Author = author;
        }
    }
}
