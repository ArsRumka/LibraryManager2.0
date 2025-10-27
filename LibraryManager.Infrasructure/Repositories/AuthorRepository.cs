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
    public class AuthorRepository:IAuthorRepository 
    {
        private readonly ApplicationContext _context;

        public AuthorRepository(ApplicationContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Author>> GetAllAsync()
        {
            return await Task.FromResult(_context.Authors);
        }

        public async Task<Author?> GetByIdAsync(int id)
        {
            Author? author = _context.Authors.FirstOrDefault(x => x.Id == id);
            return await Task.FromResult(author);
        }

        public async Task CreateAsync(Author author)
        {
            author.Id = _context.Authors.Count == 0 ?
                1 :
                _context.Authors.Max(x => x.Id) + 1;
            _context.Authors.Add(author);
            await Task.CompletedTask;
        }

        public async Task UpdateAsync(Author author)
        {
            var existing = _context.Authors.FirstOrDefault(a => a.Id == author.Id);
            if (existing != null)
            {
                existing.Name = author.Name;
                existing.DateOfBirthday = author.DateOfBirthday;
            }
            await Task.CompletedTask;
        }

        public async Task DeleteByIdAsync(int id)
        {
            var author = _context.Authors.FirstOrDefault(a => a.Id == id);
            if (author != null)
            {
                _context.Authors.Remove(author);
            }

            await Task.CompletedTask;
        }
    }
}
