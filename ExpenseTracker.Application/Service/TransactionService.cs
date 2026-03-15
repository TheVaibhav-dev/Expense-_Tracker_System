using ExpenseTracker.Application.DTO;
using ExpenseTracker.Application.Interface;
using ExpenseTracker.Application.Security;
using ExpenseTracker.Domain;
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
        public TransactionService(ITranscationRepository transcationRepository)
        {
            _transcationRepository = transcationRepository;
        }
        public async Task<IEnumerable<tblTransaction>> GetAllAsync()
            => await _transcationRepository.GetAllAsync();
        public async Task<List<tblTransaction>> GetByIdAsync(Guid Id)
            => await _transcationRepository.GetByUserIdAsync(Id);
        public async Task CreateTranscationAsync(TranscationDTO dTOModel,Guid Id)
        {

            var transcation = new tblTransaction
            {
                Id = Guid.NewGuid(),
                Title = dTOModel.Title,
                Amount = dTOModel.Amount,
                Date = dTOModel.Date,
                Type = dTOModel.Type,
                CategoryId = dTOModel.CategoryId,
                UserId = Id,
                IsActive = true,
                Idcreated = 1,
                Datecreated = DateTime.Now,
            };
            await _transcationRepository.AddAsync(transcation);
        }
    }
}
