using Library.Domain.Interfaces;
using Library.Domain.Models;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Library.Infrastructure.Repositories
{
    public class FineRepository : IFineRepository
    {
        private readonly string _path = "C:\\Users\\VENTURY\\source\\repos\\LibraryApp\\Library.Infrastructure\\Data\\fines.txt";

        public List<Fine> GetAll()
        {
            List<Fine> fines = new();

            if (!File.Exists(_path))
                return fines;

            foreach (var line in File.ReadAllLines(_path))
            {
                if (string.IsNullOrWhiteSpace(line))
                    continue;

                var parts = line.Split('|');

                if (parts.Length != 7)
                    continue;

                fines.Add(new Fine
                {
                    Id = int.Parse(parts[0]),
                    UserId = int.Parse(parts[1]),
                    BorrowRecordId = Guid.Parse(parts[2]),
                    Amount = decimal.Parse(parts[3], CultureInfo.InvariantCulture),
                    PaidAmount = decimal.Parse(parts[4], CultureInfo.InvariantCulture),
                    IsPaid = bool.Parse(parts[5]),
                    CreatedDate = DateTime.Parse(parts[6], CultureInfo.InvariantCulture)
                });
            }

            return fines;
        }

        public void Add(Fine fine)
        {
            var fines = GetAll();

            fine.Id = fines.Count == 0
                ? 1
                : fines.Max(x => x.Id) + 1;

            fines.Add(fine);
            SaveAll(fines);
        }

        public void Update(Fine fine)
        {
            var fines = GetAll();

            var existing = fines.FirstOrDefault(x => x.Id == fine.Id);

            if (existing == null)
                return;

            existing.Amount = fine.Amount;
            existing.PaidAmount = fine.PaidAmount;
            existing.IsPaid = fine.IsPaid;

            SaveAll(fines);
        }

        private void SaveAll(List<Fine> fines)
        {
            Directory.CreateDirectory("Data");

            var lines = fines.Select(x =>
                $"{x.Id}|{x.UserId}|{x.BorrowRecordId}|" +
                $"{x.Amount.ToString(CultureInfo.InvariantCulture)}|" +
                $"{x.PaidAmount.ToString(CultureInfo.InvariantCulture)}|" +
                $"{x.IsPaid}|{x.CreatedDate:O}");

            File.WriteAllLines(_path, lines);
        }
    }
}
