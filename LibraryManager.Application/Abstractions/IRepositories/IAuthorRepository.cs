using LibraryManager.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManager.Application.Abstractions.IRepositories
{
    public interface IAuthorRepository
    {
        public Task<IEnumerable<Author>> GetAllAsync();
        public Task<Author?> GetByIdAsync(int  id);
        public Task CreateAsync(Author author);
        public Task UpdateAsync(Author author);
        public Task DeleteByIdAsync(int id);
        public Task<IEnumerable<Author>> GetAuthorsByBooksCountAsync(int count);
        public Task<IEnumerable<Author>> GetByNameAsync(string name);
    }
}
