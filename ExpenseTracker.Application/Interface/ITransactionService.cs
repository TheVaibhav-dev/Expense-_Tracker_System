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
    }
}
