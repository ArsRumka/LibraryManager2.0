using LibraryManager.Application.Abstractions.IRepositories;
using LibraryManager.Application.Abstractions.IServices;
using LibraryManager.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManager.Application.Services
{
    public class AuthorService : IAuthorService
    {
        private readonly IAuthorRepository _authorRepository;

        public AuthorService(IAuthorRepository authorRepository)
        {
            _authorRepository = authorRepository;
        }

        public async Task<IEnumerable<Author>> GetAllAsync()
        {
            var authors = await _authorRepository.GetAllAsync();
            return authors.OrderBy(a => a.Name);
        }

        public async Task<Author> GetByIdAsync(int id)
        {
            if (id <= 0)
                throw new ArgumentException("Некорректный идентификатор автора.");

            var author = await _authorRepository.GetByIdAsync(id);
            if (author == null)
                throw new KeyNotFoundException($"Автор с Id={id} не найден.");

            return author;
        }

        public async Task CreateAsync(Author author)
        {
            if (author == null)
                throw new ArgumentNullException(nameof(author), "Автор не может быть null.");


            await _authorRepository.CreateAsync(author);
        }

        public async Task UpdateAsync(int id, Author author)
        {
            if (id <= 0)
                throw new ArgumentException("Некорректный идентификатор.");

            var existing = await _authorRepository.GetByIdAsync(id);
            if (existing == null)
                throw new KeyNotFoundException($"Автор с Id={id} не найден.");

            existing.Name = author.Name;
            existing.DateOfBirthday = author.DateOfBirthday;

            await _authorRepository.UpdateAsync(existing);
        }

        public async Task DeleteByIdAsync(int id)
        {
            if (id <= 0)
                throw new ArgumentException("Некорректный идентификатор.");

            var existing = await _authorRepository.GetByIdAsync(id);
            if (existing == null)
                throw new KeyNotFoundException($"Автор с Id={id} не найден.");

            await _authorRepository.DeleteByIdAsync(id);
        }

        public async Task<IEnumerable<Author>> GetAuthorsByNameAsync(string name)
        {
            return await _authorRepository.GetByNameAsync(name);
        }

        public async Task<IEnumerable<Author>> GetAuthorsWithCountBooksAsync(int count)
        {
            if (count < 0)
                throw new ArgumentException("Количество книг не может быть отрицательным");

            return await _authorRepository.GetAuthorsByBooksCountAsync(count);
        }
    }
}