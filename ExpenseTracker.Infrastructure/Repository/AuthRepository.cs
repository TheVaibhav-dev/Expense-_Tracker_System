using ExpenseTracker.Application.Interface;
using ExpenseTracker.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace ExpenseTracker.Infrastructure.Repository
{
    public class AuthRepository : GeneriicRepository<tblUser>,IAuthRepository
    {
        public AuthRepository(ExpenseTrackerDbContext context) : base(context)
        {
            
        }
    }
}
