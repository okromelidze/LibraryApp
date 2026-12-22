using Library.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Library.Application.Services.Interfaces
{
    public interface IBookService
    {
        List<Book> GetCatalog();

        List<Book> SearchByTitle(string title);

        List<Book> SearchByAuthor(string author);

        void AddBook(Book book);

        void UpdateBook(Book book);

        void DeleteBook(Guid id);

        Book? GetBookById(Guid id);
    }
}