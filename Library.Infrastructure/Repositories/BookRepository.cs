using Library.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Library.Infrastructure.Repositories
{
    public class BookRepository : IBookRepository
    {
        private readonly string _filePath = "C:\\Users\\okrom\\source\\repos\\LibraryApp\\Library.Infrastructure\\Data\\Book.txt";

        public List<Book> GetAll()
        {
            var books = new List<Book>();

            if (!File.Exists(_filePath))
                return books;

            var lines = File.ReadAllLines(_filePath);

            foreach (var line in lines)
            {
                var parts = line.Split('|');

                books.Add(new Book
                {
                    Id = Guid.Parse(parts[0]),
                    Title = parts[1],
                    Author = parts[2],
                    ISBN = parts[3],
                    Quantity = int.Parse(parts[4])
                });
            }

            return books;
        }

        public Book? GetById(Guid id)
        {
            return GetAll().FirstOrDefault(x => x.Id == id);
        }

        public List<Book> SearchByTitle(string title)
        {
            return GetAll()
                .Where(x => x.Title.Contains(title,
                    StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        public List<Book> SearchByAuthor(string author)
        {
            return GetAll()
                .Where(x => x.Author.Contains(author,
                    StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        public void Add(Book book)
        {
            throw new NotImplementedException();
        }

        public void Update(Book book)
        {
            throw new NotImplementedException();
        }

        public void Delete(Guid id)
        {
            throw new NotImplementedException();
        }
    }

    public interface IBookRepository
    {
    }
}