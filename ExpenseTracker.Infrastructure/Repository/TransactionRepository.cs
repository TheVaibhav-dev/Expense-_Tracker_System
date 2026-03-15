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
    }
}
