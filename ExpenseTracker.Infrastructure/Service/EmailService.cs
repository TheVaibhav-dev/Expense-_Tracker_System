using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Options;
using ExpenseTracker.Application.Model;
using ExpenseTracker.Application.Interface;
public class EmailService : IEmailService
{
    private readonly EmailSettings _settings;

    public EmailService(IOptions<EmailSettings> settings)
    {
        _settings = settings.Value;
    }

    public void SendEmail(string toEmail, string name, string password)
    {
        MailMessage message = new MailMessage(_settings.Email, toEmail);

        message.Subject = "USERID and PASSWORD";
        message.Body = $"Dear {name},<br><br>Your LoginID is <b>{toEmail}</b> and password is <b>{password}</b>.<br><br>Thank you.";
        message.IsBodyHtml = true;

        SmtpClient smtp = new SmtpClient(_settings.Host, _settings.Port);
        smtp.Credentials = new NetworkCredential(_settings.Email, _settings.Password);
        smtp.EnableSsl = true;

        smtp.Send(message);
    }
}