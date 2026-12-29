using Library.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Library.Domain.Interfaces
{
    namespace Library.Domain.Interfaces
    {
        public interface IBookCategoryRepository
        {
            List<BookCategory> GetAll();
            BookCategory? GetById(int id);
            void Add(BookCategory category);
        }
    }
}