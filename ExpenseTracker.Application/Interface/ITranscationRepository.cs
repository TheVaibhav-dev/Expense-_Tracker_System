using ExpenseTracker.Application.DTO;
using ExpenseTracker.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace ExpenseTracker.Application.Interface
{
    public interface ITranscationRepository : IGenericRepository<tblTransaction>
    {
        Task<List<tblTransaction>> GetByUserIdAsync(Guid userId);
        Task<List<tblTransaction>> FilterAsync(Guid userId, TransactionFilter filter);
        Task<object> GetMonthlyReport(Guid userId);
        Task<object> GetCategorySummary(Guid userId);
        Task<List<MonthlyReportDto>> GetMonthlyReportAsync(Guid userId, int year);
        Task<List<CategorySummaryDto>> GetCategorySummaryAsync(Guid userId);
    }
}
