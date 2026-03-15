using System;
using System.Collections.Generic;
using System.Text;

namespace ExpenseTracker.Application.Interface
{
    public interface IEmailService
    {
        void SendEmail(string toEmail, string name, string password);
    }
}
