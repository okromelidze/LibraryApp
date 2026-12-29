using System;
using System.Collections.Generic;
using System.Text;

namespace Library.Domain.Models
{
    public class Notification
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public Guid BorrowRecordId { get; set; }
        public string Message { get; set; } = string.Empty;
        public DateTime SentDate { get; set; }
        public bool IsSent { get; set; }
    }
}
