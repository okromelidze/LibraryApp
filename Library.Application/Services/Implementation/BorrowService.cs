using Library.Application.Services.Interfaces;
using Library.Domain.Interfaces;
using Library.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;
using static Library.Domain.Models.BorrowRecord;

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


        private const decimal FinePerDay = 1m;
        public decimal GetUserFine(int userId)
        {
            var records = _borrowRepository.GetAll()
                .Where(x => x.UserId == userId)
                .ToList();

            decimal totalFine = 0;

            foreach (var record in records)
            {
                if (record.IsFinePaid && record.Status == BorrowStatus.Returned)
                    continue;

                if (record.Status == BorrowStatus.Approved &&
                    record.ReturnDate.HasValue)
                {
                    int overdueDays = Math.Max(
                        0,
                        (DateTime.Today - record.ReturnDate.Value.Date).Days);

                    decimal calculatedFine = overdueDays * FinePerDay;

                    if (calculatedFine > record.FineAmount)
                    {
                        record.FineAmount = calculatedFine;
                        record.IsFinePaid = false;
                        record.PaidFineAmount = 0;

                        _borrowRepository.Update(record);
                    }
                }

                if (!record.IsFinePaid)
                {
                    totalFine += record.FineAmount;
                }
            }

            return totalFine;
        }
        public bool PayFine(int userId)
        {
            decimal fine = GetUserFine(userId);

            if (fine <= 0)
                return false;

            var records = _borrowRepository.GetAll()
                .Where(x =>
                    x.UserId == userId &&
                    !x.IsFinePaid)
                .ToList();

            foreach (var record in records)
            {
                record.IsFinePaid = true;
                _borrowRepository.Update(record);
            }

            return true;
        }

        public bool BorrowBook(int userId, Guid bookId, int days)
        {
            if (days <= 0)
            {
                return false;
            }

            if (GetUserFine(userId) > 0)
            {
                return false;
            }

            var book = _bookRepository.GetById(bookId);

            if (book == null || book.Quantity <= 0)
                return false;

            var existingRequest = _borrowRepository.GetAll()
                .FirstOrDefault(x =>
                    x.UserId == userId &&
                    x.BookId == bookId &&
                    (x.Status == BorrowStatus.Pending ||
                     x.Status == BorrowStatus.Approved));

            if (existingRequest != null)
                return false;

            var record = new BorrowRecord
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                BookId = bookId,
                RequestedDays = days,
                Status = BorrowStatus.Pending
            };

            _borrowRepository.Add(record);

            return true;
        }

        public List<BorrowRecord> GetPendingRequests()
        {
            return _borrowRepository.GetAll()
                .Where(x => x.Status == BorrowStatus.Pending)
                .ToList();
        }

        public bool ApproveRequest(Guid requestId)
        {
            var record = _borrowRepository.GetAll()
                .FirstOrDefault(x => x.Id == requestId);

            if (record == null ||
                record.Status != BorrowStatus.Pending)
                return false;

            var book = _bookRepository.GetById(record.BookId);

            if (book == null || book.Quantity <= 0)
                return false;

            record.Status = BorrowStatus.Approved;
            record.BorrowDate = DateTime.Now;
            record.ReturnDate = record.BorrowDate.Value.AddDays(
                record.RequestedDays);

            book.Quantity--;

            _bookRepository.Update(book);
            _borrowRepository.Update(record);

            return true;
        }

        public bool RejectRequest(Guid requestId)
        {
            var record = _borrowRepository.GetAll()
                .FirstOrDefault(x => x.Id == requestId);

            if (record == null ||
                record.Status != BorrowStatus.Pending)
                return false;

            record.Status = BorrowStatus.Rejected;

            _borrowRepository.Update(record);

            return true;
        }

        public bool ReturnBook(int userId, Guid bookId)
        {

            
            var record = _borrowRepository.GetAll()
                .FirstOrDefault(x =>
                    x.UserId == userId &&
                    x.BookId == bookId &&
                    x.Status == BorrowStatus.Approved);

            if (record == null)
                return false;

            var book = _bookRepository.GetById(bookId);

            if (book == null)
                return false;

            if (record.ReturnDate.HasValue)
            {
                int overdueDays = Math.Max(
                    0,
                    (DateTime.Today - record.ReturnDate.Value.Date).Days);

                record.FineAmount = overdueDays * FinePerDay;

                if (record.FineAmount > 0)
                {
                    record.IsFinePaid = false;
                }
            }


            record.Status = BorrowStatus.Returned;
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