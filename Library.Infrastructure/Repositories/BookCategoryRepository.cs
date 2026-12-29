using Library.Domain.Interfaces.Library.Domain.Interfaces;
using Library.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Library.Infrastructure.Repositories
{
    public class BookCategoryRepository : IBookCategoryRepository
    {
        private readonly string _path = "C:\\Users\\VENTURY\\source\\repos\\LibraryApp\\Library.Infrastructure\\Data\\categories.txt";

        public List<BookCategory> GetAll()
        {
            List<BookCategory> categories = new();

            if (!File.Exists(_path))
                return categories;

            foreach (var line in File.ReadAllLines(_path))
            {
                if (string.IsNullOrWhiteSpace(line))
                    continue;

                var parts = line.Split('|');

                if (parts.Length != 3)
                    continue;

                if (!int.TryParse(parts[0], out int id))
                    continue;

                categories.Add(new BookCategory
                {
                    Id = id,
                    Name = parts[1],
                    Description = parts[2]
                });
            }

            return categories;
        }

        public BookCategory? GetById(int id)
        {
            return GetAll().FirstOrDefault(x => x.Id == id);
        }

        public void Add(BookCategory category)
        {
            var categories = GetAll();

            category.Id = categories.Count == 0
                ? 1
                : categories.Max(x => x.Id) + 1;

            Directory.CreateDirectory("Data");

            File.AppendAllLines(_path, new[]
            {
                $"{category.Id}|{category.Name}|{category.Description}"
            });
        }
    }
}
