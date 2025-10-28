using LibraryManager.Application.Abstractions.IRepositories;
using LibraryManager.Application.Abstractions.IServices;
using LibraryManager.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LibraryManager.Application.Services
{
    public class BookService : IBookService
    {
        private readonly IBookRepository _bookRepository;
        private readonly IAuthorRepository _authorRepository;

        public BookService(IBookRepository bookRepository, IAuthorRepository authorRepository)
        {
            _bookRepository = bookRepository;
            _authorRepository = authorRepository;
        }

        public async Task<IEnumerable<Book>> GetAllAsync()
        {
            var books = await _bookRepository.GetAllAsync();
            return books.OrderBy(b => b.Title);
        }

        public async Task<Book> GetByIdAsync(int id)
        {
            if (id <= 0)
                throw new ArgumentException("Некорректный идентификатор книги.");

            var book = await _bookRepository.GetByIdAsync(id);
            if (book == null)
                throw new KeyNotFoundException($"Книга с Id={id} не найдена.");

            return book;
        }

        public async Task CreateAsync(Book book)
        {
            if (book == null)
                throw new ArgumentNullException(nameof(book), "Книга не может быть null.");

            var author = await _authorRepository.GetByIdAsync(book.AuthorId);
            if (author == null)
                throw new KeyNotFoundException($"Автор с Id={book.AuthorId} не найден.");

            await _bookRepository.CreateAsync(book);
        }

        public async Task UpdateAsync(int id, Book book)
        {
            if (id <= 0)
                throw new ArgumentException("Некорректный идентификатор книги.");

            var existing = await _bookRepository.GetByIdAsync(id);
            if (existing == null)
                throw new KeyNotFoundException($"Книга с Id={id} не найдена.");

            var author = await _authorRepository.GetByIdAsync(book.AuthorId);
            if (author == null)
                throw new KeyNotFoundException($"Автор с Id={book.AuthorId} не найден.");

            existing.Title = book.Title;
            existing.PublishedYear = book.PublishedYear;
            existing.AuthorId = book.AuthorId;

            await _bookRepository.UpdateAsync(existing);
        }

        public async Task DeleteByIdAsync(int id)
        {
            if (id <= 0)
                throw new ArgumentException("Некорректный идентификатор книги.");

            var existing = await _bookRepository.GetByIdAsync(id);
            if (existing == null)
                throw new KeyNotFoundException($"Книга с Id={id} не найдена.");

            await _bookRepository.DeleteByIdAsync(id);
        }

        public async Task<IEnumerable<Book>> GetBooksAfterYearAsync(int year)
        {
            return await _bookRepository.GetBooksAfterYearAsync(year);
        }

        public async Task<IEnumerable<Book>> GetBooksByTitleAsync(string title)
        {
            return await _bookRepository.GetBooksByTitleAsync(title);
        }
    }
}
