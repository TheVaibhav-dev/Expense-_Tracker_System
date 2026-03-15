using System;
using System.Collections.Generic;
using System.Text;

namespace ExpenseTracker.Domain
{
    public class tblUser
    {
        public Guid Id { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }
        public ICollection<tblTransaction> Transactions { get; set; }
        public string Role { get; set; } = "User";
        public bool IsActive { get; set; }
        public long Idcreated { get; set; }
        public DateTime Datecreated { get; set; }
    }
}
