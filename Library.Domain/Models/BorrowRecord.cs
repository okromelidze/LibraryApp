using System;
using System.Collections.Generic;
using System.Text;

namespace Library.Domain.Models
{
    public class BorrowRecord
    {
        public Guid Id { get; set; }

        public Guid UserId { get; set; }

        public Guid BookId { get; set; }

        public DateTime BorrowDate { get; set; }

        public DateTime ReturnDate { get; set; }

        public bool IsReturned { get; set; }
    }
}

