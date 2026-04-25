using ExpenseTracker.Application.DTO;
using ExpenseTracker.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace ExpenseTracker.Application.Interface
{
    public interface ICategoryService
    {
        Task CreateAsync(CategoryDTO dto, Guid userId);
        Task<List<tblCategory>> GetAllAsync(Guid userId);
    }
}
