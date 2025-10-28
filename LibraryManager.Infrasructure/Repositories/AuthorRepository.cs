using LibraryManager.Application.Abstractions.IRepositories;
using LibraryManager.Domain.Entities;
using LibraryManager.Infrastructure.DB;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManager.Infrastructure.Repositories
{
    public class AuthorRepository : IAuthorRepository
    {
        private readonly LibraryContext _context;

        public AuthorRepository(LibraryContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Author>> GetAllAsync()
        {
            return await _context.Authors
                .Include(a => a.Books)
                .ToListAsync();
        }

        public async Task<Author?> GetByIdAsync(int id)
        {
            return await _context.Authors
                .Include(a => a.Books)
                .FirstOrDefaultAsync(a => a.Id == id);
        }

        public async Task<IEnumerable<Author>> GetByNameAsync(string name)
        {
            return await _context.Authors
                .Include(a => a.Books)
                .Where(a => a.Name.Contains(name))
                .ToListAsync();
        }

        public async Task<IEnumerable<Author>> GetAuthorsByBooksCountAsync(int count)
        {
            return await _context.Authors
                .Include(a => a.Books)
                .Where(a => a.Books.Count == count)
                .ToListAsync();
        }

        public async Task CreateAsync(Author author)
        {
            await _context.Authors.AddAsync(author);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Author author)
        {
            var existing = await _context.Authors.FindAsync(author.Id);
            if (existing != null)
            {
                existing.Name = author.Name;
                existing.DateOfBirthday = author.DateOfBirthday;

                _context.Authors.Update(existing);
                await _context.SaveChangesAsync();
            }
        }

        public async Task DeleteByIdAsync(int id)
        {
            var author = await _context.Authors.FindAsync(id);
            if (author != null)
            {
                _context.Authors.Remove(author);
                await _context.SaveChangesAsync();
            }
        }
    }
}
