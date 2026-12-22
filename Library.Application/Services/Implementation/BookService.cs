using Library.Application.Services.Interfaces;
using Library.Domain.Interfaces;
using Library.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Library.Application.Services.Implementation
{
    public class BookService : IBookService
    {
        private readonly IBookRepository _bookRepository;

        public BookService(IBookRepository bookRepository)
        {
            _bookRepository = bookRepository;
        }

        public List<Book> GetCatalog()
        {
            return _bookRepository.GetAll();
        }

        public List<Book> SearchByTitle(string title)
        {
            return _bookRepository.SearchByTitle(title);
        }

        public List<Book> SearchByAuthor(string author)
        {
            return _bookRepository.SearchByAuthor(author);
        }

        public Book? GetBookById(Guid id)
        {
            return _bookRepository.GetById(id);
        }

        public void AddBook(Book book)
        {
            book.Id = Guid.NewGuid();

            _bookRepository.Add(book);
        }

        public void UpdateBook(Book book)
        {
            _bookRepository.Update(book);
        }

        public void DeleteBook(Guid id)
        {
            _bookRepository.Delete(id);
        }
    }
}