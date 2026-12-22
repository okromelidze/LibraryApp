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

        List<BorrowRecord> GetPendingRequests();

        bool ApproveRequest(Guid requestId);

        bool RejectRequest(Guid requestId);
        decimal GetUserFine(int userId);

        bool PayFine(int userId);
    }
}
