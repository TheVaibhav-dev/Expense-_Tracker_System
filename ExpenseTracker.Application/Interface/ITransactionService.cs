using ExpenseTracker.Application.DTO;
using ExpenseTracker.Domain;
using System;
using System.Collections.Generic;
using System.Text;
using System.Transactions;

namespace ExpenseTracker.Application.Interface
{
    public interface ITransactionService
    {
        Task<IEnumerable<tblTransaction>> GetAllAsync();
        Task<List<tblTransaction>> GetByIdAsync(Guid Id);
        Task CreateTranscationAsync(TranscationDTO dTOModel, Guid Id);
        Task<List<tblTransaction>> FilterAsync(Guid userId, TransactionFilter filter);
        Task<object> GetMonthlyReport(Guid userId);
        Task<object> GetCategorySummary(Guid userId);
        Task<List<MonthlyReportDto>> GetMonthlyReportAsync(Guid userId, int year);
        Task<List<CategorySummaryDto>> GetCategorySummaryAsync(Guid userId);
    }
}
