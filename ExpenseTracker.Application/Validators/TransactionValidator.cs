using ExpenseTracker.Application.DTO;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace ExpenseTracker.Application.Validators
{
    public class TransactionValidator : AbstractValidator<TranscationDTO>
    {
        public TransactionValidator()
        {
            RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Title is required");

            RuleFor(x => x.Amount)
                .GreaterThan(0).WithMessage("Amount must be greater than 0");

            RuleFor(x => x.Date)
                .LessThanOrEqualTo(DateTime.Now)
                .WithMessage("Future date is not allowed");

            RuleFor(x => x.CategoryId)
                .NotEmpty().WithMessage("Category is required");
        }
    }
}
