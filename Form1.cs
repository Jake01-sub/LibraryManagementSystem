using System;
using System.Linq;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;
using LibraryManagementSystem.Data;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Repositories;
using LibraryManagementSystem.Services;
using LibraryManagementSystem.Strategies;

namespace LibraryManagementSystem
{
    public partial class Form1 : Form
    {
        private LibraryCheckoutService _checkoutService;
        private NotificationService _notificationService;

        public Form1()
        {
            InitializeComponent();
            SetupServices();
            SeedDatabaseIfEmpty();
        }

        private void SetupServices()
        {
            _checkoutService = new LibraryCheckoutService();
            _notificationService = new NotificationService();

            _notificationService.Subscribe(_checkoutService);

            _checkoutService.OnBookCheckedOut += (sender, e) =>
            {
                this.Invoke((MethodInvoker)delegate {
                    txtLogs.AppendText($"[Event] Book {e.BookId} checked out at {e.CheckoutTime}{Environment.NewLine}");
                    txtLogs.AppendText($"Title: {e.Title}{Environment.NewLine}");
                    txtLogs.AppendText($"Author: {e.AuthorName}{Environment.NewLine}");
                });
            };
        }

        private async void btnGetBooks_Click(object sender, EventArgs e)
        {
            if (int.TryParse(txtAuthorId.Text, out int authorId))
            {
                using var context = new LibraryContext();
                var repo = new BookRepository(context);

                var author = await repo.GetAuthorByIdAsync(authorId);

                if (author == null)
                {
                    txtAuthorName.Text = "Author not found.";
                    lstAuthorBooks.Items.Clear();
                    return;
                }

                txtAuthorName.Text = author.Name;

                var books = await repo.GetBooksByAuthorAsync(authorId);

                lstAuthorBooks.Items.Clear();
                foreach (var book in books)
                {
                    lstAuthorBooks.Items.Add($"{book.Title} (Qty: {book.Quantity})");
                }

                if (books.Count == 0) lstAuthorBooks.Items.Add("No books found.");
            }
            else
            {
                MessageBox.Show("Please enter a valid numeric Author ID.");
            }
        }

        private void btnCalculateFee_Click(object sender, EventArgs e)
        {
            int daysLate = (int)numDaysLate.Value;
            string memberType = cmbMemberType.SelectedItem?.ToString();

            Member member;

            if (memberType == "Student")
            {
                member = new Member("Test Student", new StudentFeeStrategy());
            }
            else if (memberType == "Faculty")
            {
                member = new Member("Test Faculty", new FacultyFeeStrategy());
            }
            else
            {
                MessageBox.Show("Please select a member type.");
                return;
            }

            decimal fee = member.CalculateFee(daysLate);
            lblFeeResult.Text = $"${fee:0.00}";
        }

        private void btnLoadEligible_Click(object sender, EventArgs e)
        {
            using var context = new LibraryContext();
            var allBooks = context.Books.ToList();

            var eligibleBooks = allBooks.Where(b => b.IsEligibleForCheckout).ToList();

            cmbEligibleBooks.DataSource = eligibleBooks;
            cmbEligibleBooks.DisplayMember = "Title";
            cmbEligibleBooks.ValueMember = "BookId";
        }

        private async void btnCheckout_Click(object sender, EventArgs e)
        {
            if (cmbEligibleBooks.SelectedValue != null)
            {
                int bookId = (int)cmbEligibleBooks.SelectedValue;

                txtLogs.Clear();
                txtLogs.AppendText($"Attempting checkout for Book ID {bookId}...{Environment.NewLine}");
                btnCheckout.Enabled = false;

                try
                {
                    await _checkoutService.CheckoutBookAsync(bookId);
                    txtLogs.AppendText($"Checkout process initiated.{Environment.NewLine}");

                    btnLoadEligible_Click(sender, e);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Checkout Error");
                }
                finally
                {
                    btnCheckout.Enabled = true;
                }
            }
        }

        private void SeedDatabaseIfEmpty()
        {
            using var context = new LibraryContext();
            context.Database.EnsureCreated();

            if (!context.Books.Any())
            {
                var author1 = new Author { Name = "J.K. Rowling" };
                var author2 = new Author { Name = "Robert Martin" };

                var book1 = new Book { Title = "Harry Potter", Isbn = "111", Quantity = 5, Status = "Available", IsReference = false, Year = 2001 };
                var book2 = new Book { Title = "Clean Code", Isbn = "222", Quantity = 3, Status = "Available", IsReference = false, Year = 2008 };
                var book3 = new Book { Title = "Old Encyclopedia", Isbn = "333", Quantity = 1, Status = "Available", IsReference = true, Year = 1995 };

                book1.Authors.Add(author1);
                book2.Authors.Add(author2);
                book3.Authors.Add(author2);

                context.Authors.AddRange(author1, author2);
                context.Books.AddRange(book1, book2, book3);
                context.SaveChanges();
            }
        }
    }
}