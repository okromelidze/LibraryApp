using Library.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Library.Application.Services.Interfaces
{
    public interface IFineService
    {
        List<Fine> GetUserFines(int userId);
        decimal GetTotalUnpaidFine(int userId);
        bool PayFine(int fineId);
    }
}
