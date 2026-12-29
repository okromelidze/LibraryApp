using System;
using System.Collections.Generic;
using System.Text;

namespace Library.Domain.Models
{
    public class Fine
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public Guid BorrowRecordId { get; set; }
        public decimal Amount { get; set; }
        public decimal PaidAmount { get; set; }
        public bool IsPaid { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
