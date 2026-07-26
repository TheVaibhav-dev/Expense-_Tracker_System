using ExpenseTracker.Application.Common;
using ExpenseTracker.Application.DTO;
using ExpenseTracker.Application.Interface;
using ExpenseTracker.Domain;
using ExpenseTracker.Infrastructure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Serilog.Context;
using System.Security.Claims;
using static System.Net.WebRequestMethods;

namespace ExpenseTracker.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    //[Authorize]
    public class TransactionsController : ControllerBase
    {
        private readonly ITransactionService _transactionService;
        private readonly ILogger<TransactionsController> _logger;

        public TransactionsController(ITransactionService transactionService, ILogger<TransactionsController> logger)
        {
            _transactionService = transactionService;
            _logger = logger;
        }

        [HttpGet("all")]
        public async Task<IActionResult> GetAll()
        {
            var transactions = await _transactionService.GetAllAsync();
            return Ok(new ApiResponse<IEnumerable<tblTransaction>>(true,"Data fetched",transactions));
        }

        [HttpGet("user")]
        //[ApiVersion("1.0")]
        //[Route("api/v{version:apiVersion}/[controller]")]
        public async Task<IActionResult> GetUserTransactions()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            LogContext.PushProperty("UserId", userId);
            var transactions = await _transactionService.GetByIdAsync(Guid.Parse(userId));
            if (transactions== null)
            {
                return NotFound(new ApiResponse<object>(
                    false,
                    "Transaction not found",
                    null
                ));
            }

            return Ok(new ApiResponse<List<tblTransaction>>(
                true,
                "Transaction found",
                transactions
            ));
        }
        [HttpGet("paged")]
        public async Task<IActionResult> GetPaged([FromQuery] TransactionFilter param)
        {
            var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);

            var data = await _transactionService.FilterAsync(userId, param);

            var totalRecords = data.Count;
            //var totalRecords = await _context.tblTransactions.Where(x => x.UserId == userId).CountAsync();
            return Ok(new PagedResponse<List<tblTransaction>>(
                true,
                "Filtered data fetched",
                data,
                param.PageNumber,
                param.PageSize,
                totalRecords
            ));
        }
        [HttpPost("CreateTransaction")]
        public async Task<IActionResult> Create(TranscationDTO dto)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            LogContext.PushProperty("UserId", userId);
            await _transactionService.CreateTranscationAsync(dto, Guid.Parse(userId));
            _logger.LogInformation("API called: Create Transaction");
            return Ok(new ApiResponse<string>(true, "Transaction added successfully", null));
        }
        [Authorize]
        [HttpGet("monthly-report")]
        //Monthly report for a specific year API
        public async Task<IActionResult> GetMonthlyReport(int year)
        {
            var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);

            var report = await _transactionService.GetMonthlyReportAsync(userId,year);

            return Ok(new ApiResponse<List<MonthlyReportDto>>(
                true,
                "Monthly report fetched successfully",
                report
            ));
        }
        [Authorize]
        [HttpGet("category-summary")]
        // Category Name API
        public async Task<IActionResult> GetCategorySummary()
        {
            var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);

            var result = await _transactionService.GetCategorySummaryAsync(userId);

            return Ok(new ApiResponse<List<CategorySummaryDto>>(
                true,
                "Category summary fetched successfully",
                result
            ));
        }
    }
}
