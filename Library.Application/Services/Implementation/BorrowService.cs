using Library.Application.Services.Interfaces;
using Library.Domain.Interfaces;
using Library.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Library.Application.Services.Implementation
{
    public class BorrowService : IBorrowService
    {
        private readonly IBorrowRepository _borrowRepository;
        private readonly IBookRepository _bookRepository;

        public BorrowService(
            IBorrowRepository borrowRepository,
            IBookRepository bookRepository)
        {
            _borrowRepository = borrowRepository;
            _bookRepository = bookRepository;
        }

        public bool BorrowBook(int userId, Guid bookId, int days)
        {
            if (days <= 0)
                return false;

            var book = _bookRepository.GetById(bookId);

            if (book == null || book.Quantity <= 0)
                return false;

            var record = new BorrowRecord
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                BookId = bookId,
                BorrowDate = DateTime.Now,
                ReturnDate = DateTime.Now.AddDays(days),
                IsReturned = false
            };

            book.Quantity--;

            _bookRepository.Update(book);
            _borrowRepository.Add(record);

            return true;
        }

        public bool ReturnBook(int userId, Guid bookId)
        {
            var record = _borrowRepository.GetAll()
                .FirstOrDefault(x =>
                    x.UserId == userId &&
                    x.BookId == bookId &&
                    !x.IsReturned);

            if (record == null)
                return false;

            var book = _bookRepository.GetById(bookId);

            if (book == null)
                return false;

            record.IsReturned = true;
            book.Quantity++;

            _borrowRepository.Update(record);
            _bookRepository.Update(book);

            return true;
        }

        public List<BorrowRecord> GetUserBorrowRecords(int userId)
        {
            return _borrowRepository.GetAll()
                .Where(x => x.UserId == userId)
                .ToList();
        }
    }
}