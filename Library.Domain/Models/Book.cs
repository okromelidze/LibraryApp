using System;
using System.Collections.Generic;
using System.Text;

namespace Library.Domain.Models
{
    public class Book
    {

        public int? CategoryId { get; set; }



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

        private string _title = string.Empty;
        public string Title
        {
            get { return _title; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    _title = value;
                }
            }
        }

        private string _author = string.Empty;
        public string Author
        {
            get { return _author; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    _author = value;
                }
            }
        }

        private string _isbn = string.Empty;
        public string ISBN
        {
            get { return _isbn; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    _isbn = value;
                }
            }
        }

        private int _quantity;
        public int Quantity
        {
            get { return _quantity; }
            set
            {
                if (value >= 0)
                {
                    _quantity = value;
                }
            }
        }
    }
}

