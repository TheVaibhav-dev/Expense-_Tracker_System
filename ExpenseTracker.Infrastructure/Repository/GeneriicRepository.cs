using ExpenseTracker.Application.Interface;
using ExpenseTracker.Domain;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace ExpenseTracker.Infrastructure.Repository
{
    public class GeneriicRepository<T> : IGenericRepository<T> where T : class
    {
        protected readonly ExpenseTrackerDbContext _context;
        public GeneriicRepository(ExpenseTrackerDbContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<T>> GetAllAsync() { 
            return await _context.Set<T>().ToListAsync();
        }
        public async Task<T> GetByIdAsync(Guid id) { 
            return await _context.Set<T>().FindAsync(id);
        }
        public async Task AddAsync(T entity) { 
            await _context.Set<T>().AddAsync(entity);
            await _context.SaveChangesAsync();
        }
        public void Update(T entity)
        => _context.Set<T>().Update(entity);

        public void Delete(T entity)
            => _context.Set<T>().Remove(entity);
        public async Task<tblUser?> GetByEmailAsync(string Email)
        {
            return await _context.tblUsers.FirstOrDefaultAsync(u => u.Email == Email);
        }
    }
}
