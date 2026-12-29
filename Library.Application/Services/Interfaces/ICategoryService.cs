using Library.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Library.Application.Services.Interfaces
{
    public interface ICategoryService
    {
        List<BookCategory> GetCategories();
        void AddCategory(BookCategory category);
    }
}
