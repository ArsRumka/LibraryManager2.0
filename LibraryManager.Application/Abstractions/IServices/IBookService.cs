using LibraryManager.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManager.Application.Abstractions.IServices
{
    public interface IBookService
    {
        public Task<IEnumerable<Book>> GetAllAsync();
        public Task<Book> GetByIdAsync(int id);
        public Task CreateAsync(Book book);
        public Task UpdateAsync(int id, Book book);
        public Task DeleteByIdAsync(int id);

        public Task<IEnumerable<Book>> GetBooksAfterYearAsync(int year);
        public Task<IEnumerable<Book>> GetBooksByTitleAsync(string title);
    }
}
