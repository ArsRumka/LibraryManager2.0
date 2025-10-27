using LibraryManager.Application.Abstractions.IRepositories;
using LibraryManager.Domain.Entities;
using LibraryManager.Infrastructure.DB;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManager.Infrastructure.Repositories
{
    public class BookRepository:IBookRepository
    {
        private readonly ApplicationContext _context;

        public BookRepository(ApplicationContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Book>> GetAllAsync()
        {
            return await Task.FromResult(_context.Books);
        }

        public async Task<Book?> GetByIdAsync(int id)
        {
            var book = _context.Books.FirstOrDefault(b => b.Id == id);
            return await Task.FromResult(book);
        }

        public async Task CreateAsync(Book book)
        {
            book.Id = _context.Books.Count == 0
                ? 1
                : _context.Books.Max(b => b.Id) + 1;

            _context.Books.Add(book);
            await Task.CompletedTask;
        }

        public async Task UpdateAsync(Book book)
        {
            var existing = _context.Books.FirstOrDefault(b => b.Id == book.Id);
            if (existing != null)
            {
                existing.Title = book.Title;
                existing.PublishedYear = book.PublishedYear;
                existing.AuthorId = book.AuthorId;
            }
            await Task.CompletedTask;
        }

        public async Task DeleteByIdAsync(int id)
        {
            var book = _context.Books.FirstOrDefault(b => b.Id == id);
            if (book != null)
                _context.Books.Remove(book);

            await Task.CompletedTask;
        }
    }
}
