using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using LibraryManagementSystem.Data;

namespace LibraryManagementSystem.Services
{
    public class BookCheckedOutEventArgs : EventArgs
    {
        public int BookId { get; set; }
        public string Title { get; set; }
        public string AuthorName { get; set; }
        public DateTime CheckoutTime { get; set; }
    }

    public class LibraryCheckoutService
    {
        public delegate void BookCheckedOutEventHandler(object sender, BookCheckedOutEventArgs e);
        public event BookCheckedOutEventHandler OnBookCheckedOut;
        private readonly SemaphoreSlim _checkoutSemaphore = new SemaphoreSlim(1, 1);

        public async Task CheckoutBookAsync(int bookId)
        {
            await _checkoutSemaphore.WaitAsync();
            string bookTitle = "";
            string authorNames = "";

            try
            {
                using var context = new LibraryContext();

                var book = await context.Books
                    .Include(b => b.Authors)
                    .FirstOrDefaultAsync(b => b.BookId == bookId);

                if (book == null || book.Quantity <= 0)
                {
                    throw new InvalidOperationException("Book is out of stock or does not exist!");
                }

                book.Quantity -= 1;
                await context.SaveChangesAsync();

                bookTitle = book.Title;

                authorNames = string.Join(", ", book.Authors.Select(a => a.Name));
            }
            finally
            {
                _checkoutSemaphore.Release();
            }

            OnBookCheckedOut?.Invoke(this, new BookCheckedOutEventArgs
            {
                BookId = bookId,
                Title = bookTitle,
                AuthorName = authorNames,
                CheckoutTime = DateTime.Now
            });
        }
    }
}