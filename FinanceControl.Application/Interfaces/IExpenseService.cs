using FinanceControl.Application.Common;
using FinanceControl.Application.DTOs.Expense;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace FinanceControl.Application.Interfaces
{
    public interface IExpenseService
    {
        Task<PagedResult<ExpenseDto>> GetPagedAsync(PagingParams paging, ExpenseFilterDto? filter = null);
        Task<List<ExpenseDto>> GetAllAsync();
        Task<ExpenseDto?> GetByIdAsync(Guid id);
        Task<ExpenseDto> CreateAsync(CreateUpdateExpenseDto dto);
        Task<ExpenseDto?> UpdateAsync(Guid id, CreateUpdateExpenseDto dto);
        Task<bool> DeleteAsync(Guid id);
    }
}
