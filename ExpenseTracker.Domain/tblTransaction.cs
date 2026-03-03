using System;
using System.Collections.Generic;
using System.Text;

namespace ExpenseTracker.Domain
{
    public class tblTransaction
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public decimal Amount { get; set; }
        public DateTime Date { get; set; }
        public TransactionType Type { get; set; }

        public Guid CategoryId { get; set; }
        public tblCategory Category { get; set; }

        public Guid UserId { get; set; }
        public tblUser User { get; set; }
        public bool IsActive { get; set; }
        public long Idcreated { get; set; }
        public DateTime Datecreated { get; set; }
    }
}
