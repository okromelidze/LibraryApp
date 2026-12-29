using System;
using System.Collections.Generic;
using System.Text;

namespace Library.Domain.Models
{
    public class BookCategory
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
    }
}