using System;
using System.Collections.Generic;
using System.Text;
using System.Transactions;

namespace ExpenseTracker.Domain
{
    public class tblUser
    {
        public Guid Id { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }
        public ICollection<Transaction> Transactions { get; set; }
        public bool IsActive { get; set; }
        public long Idcreated { get; set; }
        public DateTime Datecreated { get; set; }
    }
}
