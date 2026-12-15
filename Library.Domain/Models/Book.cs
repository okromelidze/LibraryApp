using System;
using System.Collections.Generic;
using System.Text;

namespace Library.Domain.Models
{
    public class Book
    {
        public Guid Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public string Author { get; set; } = string.Empty;

        public string ISBN { get; set; } = string.Empty;

        public int Quantity { get; set; }
    }
}

