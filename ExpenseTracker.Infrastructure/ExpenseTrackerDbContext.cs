using ExpenseTracker.Domain;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace ExpenseTracker.Infrastructure
{
    public class ExpenseTrackerDbContext : DbContext
    {
        public ExpenseTrackerDbContext(DbContextOptions<ExpenseTrackerDbContext> options) : base(options)
        {
            
        }
        public DbSet<tblUser> tblUsers{ get; set; }
        public DbSet<tblCategory> tblCategories{ get; set; }
        public DbSet<tblTransaction> tblTransactions{ get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Fix decimal precision warning
            modelBuilder.Entity<tblTransaction>()
                .Property(t => t.Amount)
                .HasPrecision(18, 2);

            // FIX multiple cascade path issue
            modelBuilder.Entity<tblTransaction>()
                .HasOne(t => t.User)
                .WithMany()
                .HasForeignKey(t => t.UserId)
                .OnDelete(DeleteBehavior.Restrict); // 👈 Important

            base.OnModelCreating(modelBuilder);
        }
        public DbSet<tblRefreshToken> tblRefreshTokens { get; set; }
    }
}
