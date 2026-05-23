using FluentValidation;
using FinanceControl.Application.DTOs.Category;

namespace FinanceControl.Application.Validators
{
    public class CreateCategoryDtoValidator : AbstractValidator<CreateCategoryDto>
    {
        public CreateCategoryDtoValidator()
        {
            RuleFor(x => x.Name).NotEmpty();
            RuleFor(x => x.Type).InclusiveBetween(0, 1);
        }
    }
}
