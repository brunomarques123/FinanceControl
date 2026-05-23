using FluentValidation;
using FinanceControl.Application.DTOs.Expense;

namespace FinanceControl.Application.Validators
{
    public class CreateExpenseDtoValidator : AbstractValidator<CreateExpenseDto>
    {
        public CreateExpenseDtoValidator()
        {
            RuleFor(x => x.Description).NotEmpty();
            RuleFor(x => x.Amount).GreaterThan(0);
            RuleFor(x => x.Date).NotEmpty();
            RuleFor(x => x.ExpenseType).InclusiveBetween(0,1);
            RuleFor(x => x.CategoryId).NotEmpty();
        }
    }
}
