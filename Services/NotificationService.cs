using System;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LibraryManagementSystem.Services
{
    public class NotificationService
    {
        public void Subscribe(LibraryCheckoutService checkoutService)
        {
            checkoutService.OnBookCheckedOut += HandleBookCheckedOut;
        }

        private async void HandleBookCheckedOut(object sender, BookCheckedOutEventArgs e)
        {
            LogTransaction(e.BookId, e.CheckoutTime);
            await SendEmailNotificationAsync(e);
        }

        private async Task SendEmailNotificationAsync(BookCheckedOutEventArgs e)
        {
            await Task.Delay(3000);

            string emailSubject = $"Checkout Confirmation: {e.Title}";
            string emailBody = $"Dear Library Member,\n\n" +
                               $"This is an automated confirmation that you have successfully checked out:\n" +
                               $"- Title: {e.Title}\n" +
                               $"- Author: {e.AuthorName}\n" +
                               $"- Time: {e.CheckoutTime}\n\n" +
                               $"Enjoy your reading!\n" +
                               $"--------------------------------------------------\n\n";

            File.AppendAllText("simulated_emails.log", $"SUBJECT: {emailSubject}\n{emailBody}");

            MessageBox.Show($"Email confirmation for '{e.Title}' has been sent successfully!",
                            "Email Sent",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
        }

        private void LogTransaction(int bookId, DateTime time)
        {
            string logMessage = $"Book {bookId} checked out at {time}\n";
            File.AppendAllText("transactions.log", logMessage);
        }
    }
}