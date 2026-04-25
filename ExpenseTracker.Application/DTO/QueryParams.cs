using ExpenseTracker.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace ExpenseTracker.Application.DTO
{
    public class QueryParams
    {
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string Search { get; set; }
        public Guid? CategoryId { get; set; }
        public TransactionType? Type { get; set; }
        public string SortBy { get; set; }
        public bool Desc { get; set; }
    }
}
