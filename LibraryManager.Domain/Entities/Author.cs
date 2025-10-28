using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManager.Domain.Entities
{
    public class Author
    {
        public int Id {  get; set; }
        public string Name { get; set; }
        public DateOnly DateOfBirthday { get; set; }
        
        public ICollection<Book> Books { get; set; } = new List<Book>();

        public Author() { }

        public Author(string name, DateOnly dateOfBirthday)
        {
            this.Name = name;
            this.DateOfBirthday = dateOfBirthday;
        }
    }
}
