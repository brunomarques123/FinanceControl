using FluentValidation;
using FinanceControl.Application.DTOs.Account;

namespace FinanceControl.Application.Validators
{
    public class CreateAccountDtoValidator : AbstractValidator<CreateAccountDto>
    {
        public CreateAccountDtoValidator()
        {
            RuleFor(x => x.Name).NotEmpty();
            RuleFor(x => x.Balance).GreaterThanOrEqualTo(0);
        }
    }
}
