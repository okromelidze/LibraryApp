using Library.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Library.Domain.Interfaces
{
    public interface IBorrowRepository
    {
        List<BorrowRecord> GetAll();

        void Add(BorrowRecord record);

        void Update(BorrowRecord record);
    }
}