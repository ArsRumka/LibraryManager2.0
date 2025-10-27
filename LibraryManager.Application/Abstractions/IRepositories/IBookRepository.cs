using LibraryManager.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManager.Application.Abstractions.IRepositories
{
    public interface IBookRepository
    {
        public Task<IEnumerable<Book>> GetAllAsync();
        public Task<Book?> GetByIdAsync(int  id);
        public Task CreateAsync(Book book);
        public Task UpdateAsync(Book book);
        public Task DeleteByIdAsync(int id);
    }
}
