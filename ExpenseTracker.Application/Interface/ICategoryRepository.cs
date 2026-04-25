using ExpenseTracker.Application.DTO;
using ExpenseTracker.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace ExpenseTracker.Application.Interface
{
    public interface ICategoryRepository : IGenericRepository<tblCategory>
    {
        Task CreateAsync(CategoryDTO dto, Guid userId);
        Task<List<tblCategory>> GetAllAsync(Guid userId);
    }
}
