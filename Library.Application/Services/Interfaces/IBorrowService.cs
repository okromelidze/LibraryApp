using Library.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Library.Application.Services.Interfaces
{
    public interface IBorrowService
    {
        bool BorrowBook(int userId, Guid bookId, int days);

        bool ReturnBook(int userId, Guid bookId);

        List<BorrowRecord> GetUserBorrowRecords(int userId);
    }
}
