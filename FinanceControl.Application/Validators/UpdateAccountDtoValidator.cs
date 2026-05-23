using FluentValidation;
using FinanceControl.Application.DTOs.Account;

namespace FinanceControl.Application.Validators
{
    public class UpdateAccountDtoValidator : AbstractValidator<UpdateAccountDto>
    {
        public UpdateAccountDtoValidator()
        {
            RuleFor(x => x.Name).NotEmpty();
            RuleFor(x => x.Balance).GreaterThanOrEqualTo(0);
        }
    }
}
