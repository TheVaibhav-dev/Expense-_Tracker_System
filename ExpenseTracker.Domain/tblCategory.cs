using System;
using System.Collections.Generic;
using System.Text;

namespace ExpenseTracker.Domain
{
    public class tblCategory
    {
        public Guid Id { get; set; }
        public string Name { get; set; }

        public Guid UserId { get; set; }
        public tblUser User { get; set; }
        public bool IsActive { get; set; }
        public long Idcreated { get; set; }
        public DateTime Datecreated { get; set; }
    }
}
