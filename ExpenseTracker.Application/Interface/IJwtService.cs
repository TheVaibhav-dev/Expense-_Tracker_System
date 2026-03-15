using ExpenseTracker.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace ExpenseTracker.Application.Interface
{
    public interface IJwtService
    {
        string GenerateToken(tblUser user);
    }
}
