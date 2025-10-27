using LibraryManager.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManager.Infrastructure.DB
{
    public class ApplicationContext
    {
        public List<Book> Books { get; set; }
        public List<Author> Authors { get; set; }   

        public ApplicationContext()
        {
            Books = new List<Book>();
            Authors = new List<Author>();
        }
    }
}
