using Library.Application.Services.Interfaces;
using Library.Domain.Interfaces.Library.Domain.Interfaces;
using Library.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Library.Application.Services.Implementation
{
    public class CategoryService : ICategoryService
    {
        private readonly IBookCategoryRepository _repository;

        public CategoryService(IBookCategoryRepository repository)
        {
            _repository = repository;
        }

        public List<BookCategory> GetCategories()
        {
            return _repository.GetAll();
        }

        public void AddCategory(BookCategory category)
        {
            _repository.Add(category);
        }
    }
}
