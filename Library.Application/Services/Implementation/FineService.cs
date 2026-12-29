using Library.Application.Services.Interfaces;
using Library.Domain.Interfaces;
using Library.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Library.Application.Services.Implementation
{
    public class FineService : IFineService
    {
        private readonly IFineRepository _repository;

        public FineService(IFineRepository repository)
        {
            _repository = repository;
        }

        public List<Fine> GetUserFines(int userId)
        {
            return _repository.GetAll()
                .Where(x => x.UserId == userId)
                .ToList();
        }

        public decimal GetTotalUnpaidFine(int userId)
        {
            return GetUserFines(userId)
                .Sum(x => Math.Max(0, x.Amount - x.PaidAmount));
        }

        public bool PayFine(int fineId)
        {
            var fine = _repository.GetAll()
                .FirstOrDefault(x => x.Id == fineId);

            if (fine == null || fine.IsPaid)
                return false;

            fine.PaidAmount = fine.Amount;
            fine.IsPaid = true;

            _repository.Update(fine);

            return true;
        }
    }
}
