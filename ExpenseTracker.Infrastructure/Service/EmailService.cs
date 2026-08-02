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
        MailMessage message = new MailMessage();

        message.From = new MailAddress(
            _settings.Email,
            "Expense Tracker Team"
        );

        message.To.Add(toEmail);

        message.Subject = "Welcome to Expense Tracker 🎉";

        message.IsBodyHtml = true;

        message.Body = $@"
                            <html>
                            <body style='font-family:Arial,Helvetica,sans-serif;font-size:15px;color:#333;'>

                                <h2 style='color:#2E86C1;'>Welcome to Expense Tracker!</h2>

                                <p>Hi <b>{name}</b>,</p>

                                <p>
                                    Thank you for registering with <b>Expense Tracker</b>.
                                    Your account has been created successfully.
                                </p>

                                <hr/>

                                <p><b>Login Details</b></p>

                                <table cellpadding='5'>
                                    <tr>
                                        <td><b>Email:</b></td>
                                        <td>{toEmail}</td>
                                    </tr>
                                </table>

                                <p>
                                    You can now log in and start managing your expenses,
                                    tracking your income, and organizing your finances.
                                </p>

                                <p>
                                    If you did not create this account, please ignore this email
                                    or contact our support team.
                                </p>

                                <br/>

                                <p>Best Regards,</p>

                                <b>Expense Tracker Team</b>

                                <hr/>

                                <small>
                                    This is an automated email. Please do not reply.
                                </small>

                            </body>
                            </html>";

        using (var smtp = new SmtpClient(_settings.Host, _settings.Port))
        {
            smtp.UseDefaultCredentials = false;
            smtp.Credentials = new NetworkCredential(_settings.Email, _settings.Password);
            smtp.DeliveryMethod = SmtpDeliveryMethod.Network;
            smtp.EnableSsl = true;

            smtp.Send(message);
        }
    }
}