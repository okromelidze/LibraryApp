using Library.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Library.Application.Services.Interfaces
{
    public interface IBookRepository
    {
        List<Book> GetAll();

        Book? GetById(Guid id);

        List<Book> SearchByTitle(string title);

        List<Book> SearchByAuthor(string author);

        void Add(Book book);

        void Update(Book book);

        void Delete(Guid id);
    }
}
