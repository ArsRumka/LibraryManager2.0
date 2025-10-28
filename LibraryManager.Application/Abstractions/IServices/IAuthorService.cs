using LibraryManager.Application.Abstractions.IRepositories;
using LibraryManager.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManager.Application.Abstractions.IServices
{
    public interface IAuthorService
    {
        public Task<IEnumerable<Author>> GetAllAsync();
        public Task<Author> GetByIdAsync(int  id);
        public Task CreateAsync(Author author);
        public Task UpdateAsync(int id, Author author);
        public Task DeleteByIdAsync(int id);

        public Task<IEnumerable<Author>> GetAuthorsWithCountBooksAsync(int count);
        public Task<IEnumerable<Author>> GetAuthorsByNameAsync(string name);
    }
}
