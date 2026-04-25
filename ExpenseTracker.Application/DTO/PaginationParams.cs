using ExpenseTracker.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace ExpenseTracker.Application.DTO
{
    public class PaginationParams
    {
        public int PageNumber { get; set; } = 1;

        public int PageSize { get; set; } = 10;
    }
    public class TransactionFilter
    {
        public int PageNumber { get; set; } = 1;

        public int PageSize { get; set; } = 10;
        public Guid? CategoryId { get; set; }

        public DateTime? StartDate { get; set; }

        public DateTime? EndDate { get; set; }

        public TransactionType? Type { get; set; }
        public string SortBy { get; set; }
        public bool Desc { get; set; }
        public string Search { get; set; }
    }
}
