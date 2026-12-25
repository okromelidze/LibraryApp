using Library.Domain.Interfaces;
using Library.Domain.Models;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using static Library.Domain.Models.BorrowRecord;

namespace Library.Infrastructure.Repositories
{
    public class BorrowRepository : IBorrowRepository
    {
        private readonly string _filePath = "C:\\Users\\VENTURY\\source\\repos\\LibraryApp\\Library.Infrastructure\\Data\\BorrowRecord.txt";

        public List<BorrowRecord> GetAll()
        {
            var records = new List<BorrowRecord>();


            if (!File.Exists(_filePath))
                return records;

            foreach (var line in File.ReadAllLines(_filePath))
            {
                if (string.IsNullOrWhiteSpace(line))
                    continue;

                var parts = line.Split('|');

                if (parts.Length != 9)
                    continue;

                if (!Guid.TryParse(parts[0], out Guid id))
                    continue;

                if (!int.TryParse(parts[1], out int userId))
                    continue;

                if (!Guid.TryParse(parts[2], out Guid bookId))
                    continue;

                DateTime? borrowDate = string.IsNullOrEmpty(parts[3])
                    ? null
                    : DateTime.Parse(parts[3], CultureInfo.InvariantCulture);

                DateTime? returnDate = string.IsNullOrEmpty(parts[4])
                    ? null
                    : DateTime.Parse(parts[4], CultureInfo.InvariantCulture);

                if (!Enum.TryParse(parts[5], out BorrowStatus status))
                    continue;

                if (!int.TryParse(parts[6], out int requestedDays))
                    continue;

                if (!decimal.TryParse(parts[7], out decimal fineAmount))
                    continue;

                if (!bool.TryParse(parts[8], out bool isFinePaid))
                    continue;

                records.Add(new BorrowRecord
                {
                    Id = id,
                    UserId = userId,
                    BookId = bookId,
                    BorrowDate = borrowDate,
                    ReturnDate = returnDate,
                    Status = status,
                    RequestedDays = requestedDays,
                    FineAmount = fineAmount,
                    IsFinePaid = isFinePaid
                });
            }

            return records;
        }

        public void Add(BorrowRecord record)
        {
            Directory.CreateDirectory("Data");

            File.AppendAllLines(_filePath, new[]
            {
                Serialize(record)
            });
        }

        public void Update(BorrowRecord record)
        {
            var records = GetAll();

            var existing = records.FirstOrDefault(x => x.Id == record.Id);

            if (existing == null)
                return;

            existing.Status = record.Status;
            existing.BorrowDate = record.BorrowDate;
            existing.ReturnDate = record.ReturnDate;
            existing.RequestedDays = record.RequestedDays;
            existing.FineAmount = record.FineAmount;
            existing.IsFinePaid = record.IsFinePaid;

            SaveAll(records);
        }

        private void SaveAll(List<BorrowRecord> records)
        {
            Directory.CreateDirectory("Data");

            File.WriteAllLines(
                _filePath,
                records.Select(Serialize));
        }

        private string Serialize(BorrowRecord record)
        {
            return
                $"{record.Id}|" +
                $"{record.UserId}|" +
                $"{record.BookId}|" +
                $"{record.BorrowDate?.ToString("O")}|" +
                $"{record.ReturnDate?.ToString("O")}|" +
                $"{record.Status}|" +
                $"{record.RequestedDays}|" +
                $"{record.FineAmount}|" +
                $"{record.IsFinePaid}";
        }
    }
}