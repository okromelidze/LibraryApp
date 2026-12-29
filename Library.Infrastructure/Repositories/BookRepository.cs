using Library.Domain.Interfaces;
using Library.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Library.Infrastructure.Repositories
{
    public class BookRepository : IBookRepository
    {
        private readonly string _filePath = "C:\\Users\\VENTURY\\source\\repos\\LibraryApp\\Library.Infrastructure\\Data\\Book.txt";

        public List<Book> GetAll()
        {
            var books = new List<Book>();

            if (!File.Exists(_filePath))
                return books;

            foreach (var line in File.ReadAllLines(_filePath))
            {
                if (string.IsNullOrWhiteSpace(line))
                    continue;

                var parts = line.Split('|');

                if (parts.Length != 5 && parts.Length != 6)
                    continue;

                books.Add(new Book
                {
                    Id = Guid.Parse(parts[0]),
                    Title = parts[1],
                    Author = parts[2],
                    ISBN = parts[3],
                    Quantity = int.Parse(parts[4]),
                    CategoryId = parts.Length == 6 &&
             int.TryParse(parts[5], out int categoryId)
    ? categoryId
    : null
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
                .Where(x => x.Title.Contains(
                    title,
                    StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        public List<Book> SearchByAuthor(string author)
        {
            return GetAll()
                .Where(x => x.Author.Contains(
                    author,
                    StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        public void Add(Book book)
        {
            Directory.CreateDirectory("Data");

            string line =
                $"{book.Id}|{book.Title}|{book.Author}|{book.ISBN}|{book.Quantity}|{book.CategoryId}";

            File.AppendAllLines(_filePath, new[] { line });
        }

        public void Update(Book book)
        {
            var books = GetAll();

            var existingBook = books.FirstOrDefault(x => x.Id == book.Id);

            if (existingBook == null)
                return;

            existingBook.Title = book.Title;
            existingBook.Author = book.Author;
            existingBook.ISBN = book.ISBN;
            existingBook.Quantity = book.Quantity;
            existingBook.CategoryId = book.CategoryId;

            SaveAll(books);
        }

        public void Delete(Guid id)
        {
            var books = GetAll();

            var book = books.FirstOrDefault(x => x.Id == id);

            if (book == null)
                return;

            books.Remove(book);

            SaveAll(books);
        }

        private void SaveAll(List<Book> books)
        {
            Directory.CreateDirectory("Data");

            var lines = books.Select(book =>
                $"{book.Id}|{book.Title}|{book.Author}|{book.ISBN}|{book.Quantity}|{book.CategoryId}");

            File.WriteAllLines(_filePath, lines);
        }
    }
}