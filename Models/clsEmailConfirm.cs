using Microsoft.AspNetCore.Identity.UI.Services;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;

namespace TestCoreApp.Models
{
    public class clsEmailConfirm : IEmailSender
    {
        public async Task SendEmailAsync(string email, string subject, string htmlMessage)
        {
            var fMail = "salahahmedsalahs.a.s@gmail.com";
            var fPassword = "iimzyupyhrurueii"; 

            using (var theMsg = new MailMessage())
            {
                theMsg.From = new MailAddress(fMail);
                theMsg.Subject = subject;
                theMsg.To.Add(email);
                theMsg.Body = $"<html><body>{htmlMessage}</body></html>";
                theMsg.IsBodyHtml = true;

                using (var smtpClient = new SmtpClient("smtp.gmail.com", 587))
                {
                    smtpClient.EnableSsl = true;
                    smtpClient.Credentials = new NetworkCredential(fMail, fPassword);

                    await smtpClient.SendMailAsync(theMsg);
                }
            }
        }
    }
}
