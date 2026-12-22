using Library.Domain.Interfaces;
using Library.Domain.Models;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Library.Infrastructure.Repositories
{
    public class BorrowRepository : IBorrowRepository
    {
        private readonly string _filePath = "C:\\Users\\okrom\\source\\repos\\LibraryApp\\Library.Infrastructure\\Data\\BorrowRecord.txt";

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

                if (parts.Length != 6)
                    continue;

                records.Add(new BorrowRecord
                {
                    Id = Guid.Parse(parts[0]),
                    UserId = int.Parse(parts[1]),
                    BookId = Guid.Parse(parts[2]),
                    BorrowDate = DateTime.Parse(
                        parts[3],
                        CultureInfo.InvariantCulture),
                    ReturnDate = DateTime.Parse(
                        parts[4],
                        CultureInfo.InvariantCulture),
                    IsReturned = bool.Parse(parts[5])
                });
            }

            return records;
        }

        public void Add(BorrowRecord record)
        {
            Directory.CreateDirectory("Data");

            string line =
                $"{record.Id}|{record.UserId}|{record.BookId}|" +
                $"{record.BorrowDate:O}|{record.ReturnDate:O}|{record.IsReturned}";

            File.AppendAllLines(_filePath, new[] { line });
        }

        public void Update(BorrowRecord record)
        {
            var records = GetAll();

            var existing = records.FirstOrDefault(x => x.Id == record.Id);

            if (existing == null)
                return;

            existing.IsReturned = record.IsReturned;

            SaveAll(records);
        }

        private void SaveAll(List<BorrowRecord> records)
        {
            Directory.CreateDirectory("Data");

            var lines = records.Select(record =>
                $"{record.Id}|{record.UserId}|{record.BookId}|" +
                $"{record.BorrowDate:O}|{record.ReturnDate:O}|{record.IsReturned}");

            File.WriteAllLines(_filePath, lines);
        }
    }
}