using ExpenseTracker.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace ExpenseTracker.Application.Interface
{
    public interface ITranscationRepository : IGenericRepository<tblTransaction>
    {
        Task<List<tblTransaction>> GetByUserIdAsync(Guid userId);
    }
}
