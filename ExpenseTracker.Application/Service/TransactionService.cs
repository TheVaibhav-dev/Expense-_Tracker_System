using AutoMapper;
using ExpenseTracker.Application.DTO;
using ExpenseTracker.Application.Interface;
using ExpenseTracker.Application.Security;
using ExpenseTracker.Domain;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Text;
using System.Transactions;

namespace ExpenseTracker.Application.Service
{
    public class TransactionService : ITransactionService
    {
        private readonly ITranscationRepository _transcationRepository;
        private readonly IMapper _mapper;
        private readonly ILogger<TransactionService> _logger;
        public TransactionService(ITranscationRepository transcationRepository, IMapper mapper, ILogger<TransactionService> logger)
        {
            _transcationRepository = transcationRepository;
            _mapper = mapper;
            _logger = logger;
        }
        public async Task<IEnumerable<tblTransaction>> GetAllAsync()
            => await _transcationRepository.GetAllAsync();
        public async Task<List<tblTransaction>> GetByIdAsync(Guid Id)
            => await _transcationRepository.GetByUserIdAsync(Id);
        public async Task CreateTranscationAsync(TranscationDTO dTOModel,Guid Id)
        {
            try
            {
                if (dTOModel.Amount > 100000)
                {
                    _logger.LogError("Budget limit exceeded for user {UserId}", Id);
                    throw new Exception("Budget limit exceeded");
                }
                var transcation = _mapper.Map<tblTransaction>(dTOModel);
                transcation.Id = Guid.NewGuid();
                transcation.UserId = Id;
                transcation.IsActive = true;
                transcation.Idcreated = 1;
                transcation.Datecreated = DateTime.Now;
                await _transcationRepository.AddAsync(transcation);
                _logger.LogInformation("Creating transaction for user {UserId}", Id);
            }
            catch (Exception ex) {
                _logger.LogError(ex, "Error while creating transaction for user {UserId}", Id);
                throw new Exception(ex.ToString());
            }
        }
        public async Task<List<tblTransaction>> FilterAsync(Guid userId, TransactionFilter filter)
            => await _transcationRepository.FilterAsync(userId,filter);

        public async Task<object> GetMonthlyReport(Guid userId)
            => await _transcationRepository.GetMonthlyReport(userId);
        public async Task<object> GetCategorySummary(Guid userId)
            => await _transcationRepository.GetCategorySummary(userId);
        public async Task<List<MonthlyReportDto>> GetMonthlyReportAsync(Guid userId, int year)
            => await _transcationRepository.GetMonthlyReportAsync(userId, year);
        public async Task<List<CategorySummaryDto>> GetCategorySummaryAsync(Guid userId)
            => await _transcationRepository.GetCategorySummaryAsync(userId);
    }
}
