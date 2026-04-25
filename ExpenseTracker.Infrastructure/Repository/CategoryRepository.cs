using ExpenseTracker.Application.DTO;
using ExpenseTracker.Application.Interface;
using ExpenseTracker.Domain;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace ExpenseTracker.Infrastructure.Repository
{
    public class CategoryRepository : GeneriicRepository<tblCategory>, ICategoryRepository
    {
        public CategoryRepository(ExpenseTrackerDbContext context) : base(context)
        {

        }
        public async Task CreateAsync(CategoryDTO dto, Guid userId)
        {
            var category = new tblCategory
            {
                Id = Guid.NewGuid(),
                Name = dto.Name,
                UserId = userId,
                IsActive = true,
                Datecreated = DateTime.Now
            };

            await _context.tblCategories.AddAsync(category);
            await _context.SaveChangesAsync();
        }
        public async Task<List<tblCategory>> GetAllAsync(Guid userId)
        {
            return await _context.tblCategories
                .Where(x => x.UserId == userId)
                .ToListAsync();
        }
    }
}
