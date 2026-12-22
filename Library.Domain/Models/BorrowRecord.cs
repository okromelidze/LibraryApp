using System;
using System.Collections.Generic;
using System.Text;

namespace Library.Domain.Models
{
    public class BorrowRecord
    {
        private Guid _id;
        public Guid Id
        {
            get { return _id; }
            set
            {
                if (value != Guid.Empty)
                {
                    _id = value;
                }
            }
        }

        private int _userId;
        public int UserId
        {
            get { return _userId; }
            set
            {
                if (value > 0)
                {
                    _userId = value;
                }
            }
        }

        private Guid _bookId;
        public Guid BookId
        {
            get { return _bookId; }
            set
            {
                if (value != Guid.Empty)
                {
                    _bookId = value;
                }
            }
        }

        public DateTime? BorrowDate { get; set; }

        public DateTime? ReturnDate { get; set; }

        public bool IsReturned { get; set; }

        private int _requestedDays;
        public int RequestedDays
        {
            get { return _requestedDays; }
            set
            {
                if (value > 0)
                {
                    _requestedDays = value;
                }
            }
        }

        public BorrowStatus Status { get; set; }

        private decimal _fineAmount;
        public decimal FineAmount
        {
            get { return _fineAmount; }
            set
            {
                if (value >= 0)
                {
                    _fineAmount = value;
                }
            }
        }

        public bool IsFinePaid { get; set; } = true;

        private decimal _paidFineAmount;
        public decimal PaidFineAmount
        {
            get { return _paidFineAmount; }
            set
            {
                if (value >= 0)
                {
                    _paidFineAmount = value;
                }
            }
        }

        public enum BorrowStatus
        {
            Pending,
            Approved,
            Rejected,
            Returned
        }
    }
}

       
