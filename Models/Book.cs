using System.Collections.Generic;

namespace LibraryManagementSystem.Models
{
    public class Book
    {
        public int BookId { get; set; }
        public string Title { get; set; }
        public string Isbn { get; set; }

        public int Quantity { get; set; }
        public string Status { get; set; }
        public bool IsReference { get; set; }
        public int Year { get; set; }

        public byte[] RowVersion { get; set; }

        public ICollection<Author> Authors { get; set; } = new List<Author>();

        public bool IsEligibleForCheckout => Status == "Available" && !IsReference && Year > 2000;
    }
}