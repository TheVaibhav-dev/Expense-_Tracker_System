using System;
using System.Collections.Generic;
using System.Text;

namespace ExpenseTracker.Application.DTO
{
    public class CategorySummaryDto
    {
        public string CategoryName { get; set; }
        public decimal TotalAmount { get; set; }
    }
}
