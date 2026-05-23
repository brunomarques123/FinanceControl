using FluentValidation;
using FinanceControl.Application.DTOs.Income;

namespace FinanceControl.Application.Validators
{
    public class CreateUpdateIncomeDtoValidator : AbstractValidator<CreateUpdateIncomeDto>
    {
        public CreateUpdateIncomeDtoValidator()
        {
            RuleFor(x => x.Amount).GreaterThan(0);
            RuleFor(x => x.Source).NotEmpty();
            RuleFor(x => x.Date).NotEmpty();
        }
    }
}
