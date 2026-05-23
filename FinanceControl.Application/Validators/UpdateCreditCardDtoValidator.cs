using FluentValidation;
using FinanceControl.Application.DTOs.CreditCard;

namespace FinanceControl.Application.Validators
{
    public class UpdateCreditCardDtoValidator : AbstractValidator<UpdateCreditCardDto>
    {
        public UpdateCreditCardDtoValidator()
        {
            RuleFor(x => x.Name).NotEmpty();
            RuleFor(x => x.Limit).GreaterThanOrEqualTo(0);
            RuleFor(x => x.ClosingDay).InclusiveBetween(1,31);
            RuleFor(x => x.DueDay).InclusiveBetween(1,31);
        }
    }
}
