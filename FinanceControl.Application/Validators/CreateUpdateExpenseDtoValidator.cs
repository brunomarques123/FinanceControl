using FluentValidation;
using FinanceControl.Application.DTOs.Expense;

namespace FinanceControl.Application.Validators
{
    public class CreateUpdateExpenseDtoValidator : AbstractValidator<CreateUpdateExpenseDto>
    {
        public CreateUpdateExpenseDtoValidator()
        {
            RuleFor(x => x.Description).NotEmpty();
            RuleFor(x => x.Amount).GreaterThan(0);
            RuleFor(x => x.Date).NotEmpty();
            RuleFor(x => x.ExpenseType).IsInEnum();
            RuleFor(x => x.CategoryId).NotEmpty();
        }
    }
}
