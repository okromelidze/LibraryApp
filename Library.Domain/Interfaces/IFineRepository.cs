using Library.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Library.Domain.Interfaces
{
    public interface IFineRepository
    {
        List<Fine> GetAll();
        void Add(Fine fine);
        void Update(Fine fine);
    }
}
