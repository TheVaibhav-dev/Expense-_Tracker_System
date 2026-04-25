using ExpenseTracker.Application.DTO;
using ExpenseTracker.Application.Interface;
using ExpenseTracker.Domain;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace ExpenseTracker.Infrastructure.Repository
{
    public class TransactionRepository : GeneriicRepository<tblTransaction>, ITranscationRepository
    {
        public TransactionRepository(ExpenseTrackerDbContext context) : base(context)
        {
            
        }
        public async Task<List<tblTransaction>> GetByUserIdAsync(Guid userId)
        {
            return await _context.tblTransactions
                .Where(t => t.UserId == userId)
                .ToListAsync();
        }
        public async Task<List<tblTransaction>> FilterAsync(Guid userId, TransactionFilter filter)
        {
            var query = _context.tblTransactions
                .Where(x => x.UserId == userId);

            // Filtering
            if (filter.CategoryId.HasValue)
                query = query.Where(x => x.CategoryId == filter.CategoryId.Value);

            if (filter.StartDate.HasValue)
                query = query.Where(x => x.Date >= filter.StartDate.Value);

            if (filter.EndDate.HasValue)
                query = query.Where(x => x.Date <= filter.EndDate.Value);

            if (filter.Type.HasValue)
                query = query.Where(x => x.Type == filter.Type.Value);

            // Search
            if (!string.IsNullOrWhiteSpace(filter.Search))
                query = query.Where(x => x.Title.Contains(filter.Search));

            // Sorting
            query = filter.SortBy?.ToLower() switch
            {
                "amount" => filter.Desc
                    ? query.OrderByDescending(x => x.Amount)
                    : query.OrderBy(x => x.Amount),

                "date" => filter.Desc
                    ? query.OrderByDescending(x => x.Date)
                    : query.OrderBy(x => x.Date),

                _ => query.OrderByDescending(x => x.Date)
            };

            // Pagination
            query = query
                .Skip((filter.PageNumber - 1) * filter.PageSize)
                .Take(filter.PageSize);

            return await query.ToListAsync();
        }
        public async Task<object> GetMonthlyReport(Guid userId)
        {
            var data = await _context.tblTransactions
                .Where(x => x.UserId == userId)
                .GroupBy(x => new { x.Date.Year, x.Date.Month })
                .Select(g => new
                {
                    g.Key.Year,
                    g.Key.Month,
                    TotalIncome = g.Where(x => x.Type == TransactionType.Income).Sum(x => x.Amount),
                    TotalExpense = g.Where(x => x.Type == TransactionType.Expense).Sum(x => x.Amount)
                })
                .ToListAsync();

            return data;
        }
        public async Task<object> GetCategorySummary(Guid userId)
        {
            return await _context.tblTransactions
                .Where(x => x.UserId == userId)
                .GroupBy(x => x.Category.Name)
                .Select(g => new
                {
                    Category = g.Key,
                    Total = g.Sum(x => x.Amount)
                })
                .ToListAsync();
        }
        public async Task<List<MonthlyReportDto>> GetMonthlyReportAsync(Guid userId, int year)
        {
            var data = await _context.tblTransactions
                .Where(x => x.UserId == userId && x.Date.Year == year)
                .GroupBy(x => new { x.Date.Year, x.Date.Month })
                .Select(g => new MonthlyReportDto
                {
                    Year = g.Key.Year,
                    Month = g.Key.Month,

                    TotalIncome = g
                        .Where(x => x.Type == TransactionType.Income)
                        .Sum(x => x.Amount),

                    TotalExpense = g
                        .Where(x => x.Type == TransactionType.Expense)
                        .Sum(x => x.Amount),

                    Balance = g
                        .Where(x => x.Type == TransactionType.Income)
                        .Sum(x => x.Amount)
                        -
                        g.Where(x => x.Type == TransactionType.Expense)
                        .Sum(x => x.Amount)
                })
                .OrderByDescending(x => x.Year)
                .ThenByDescending(x => x.Month)
                .ToListAsync();

            return data;
        }
        public async Task<List<CategorySummaryDto>> GetCategorySummaryAsync(Guid userId)
        {
            var data = await _context.tblTransactions
                .Where(x => x.UserId == userId && x.Type == TransactionType.Expense)
                .GroupBy(x => x.Category.Name)
                .Select(g => new CategorySummaryDto
                {
                    CategoryName = g.Key,
                    TotalAmount = g.Sum(x => x.Amount)
                })
                .OrderByDescending(x => x.TotalAmount)
                .ToListAsync();

            return data;
        }
    }
}
