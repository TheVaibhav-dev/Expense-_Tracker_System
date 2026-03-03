using ExpenseTracker.Domain;
using ExpenseTracker.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTracker.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TransactionsController : ControllerBase
    {
        private readonly ExpenseTrackerDbContext _context;
        public TransactionsController(ExpenseTrackerDbContext context)
        {
            _context = context;
        }
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var transcations = await _context.tblTransactions.ToListAsync();
            return Ok(transcations);
        }
        [HttpPost]
        public async Task<IActionResult> Create(tblTransaction transaction)
        {
            _context.tblTransactions.Add(transaction);
            await _context.SaveChangesAsync();
            return Ok(transaction);
        }
    }
}
