using AutoMapper;
using FinanceControl.Domain.Entities;
using FinanceControl.Application.DTOs.Account;

namespace FinanceControl.Application.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Account, AccountDto>();
            CreateMap<CreateAccountDto, Account>();
            CreateMap<UpdateAccountDto, Account>();

            CreateMap<Domain.Entities.Category, DTOs.Category.CategoryDto>();
            CreateMap<DTOs.Category.CreateCategoryDto, Domain.Entities.Category>();
            CreateMap<DTOs.Category.UpdateCategoryDto, Domain.Entities.Category>();

            CreateMap<Domain.Entities.Income, DTOs.Income.IncomeDto>();
            CreateMap<DTOs.Income.CreateIncomeDto, Domain.Entities.Income>();
            CreateMap<DTOs.Income.CreateUpdateIncomeDto, Domain.Entities.Income>();

            CreateMap<Domain.Entities.Expense, DTOs.Expense.ExpenseDto>();
            CreateMap<DTOs.Expense.CreateExpenseDto, Domain.Entities.Expense>();
            CreateMap<DTOs.Expense.CreateUpdateExpenseDto, Domain.Entities.Expense>();

            CreateMap<Domain.Entities.CreditCard, DTOs.CreditCard.CreditCardDto>();
            CreateMap<DTOs.CreditCard.CreateCreditCardDto, Domain.Entities.CreditCard>();
            CreateMap<DTOs.CreditCard.UpdateCreditCardDto, Domain.Entities.CreditCard>();
        }
    }
}
