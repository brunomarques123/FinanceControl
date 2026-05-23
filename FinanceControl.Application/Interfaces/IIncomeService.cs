using FinanceControl.Application.Common;
using FinanceControl.Application.DTOs.Income;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace FinanceControl.Application.Interfaces
{
    public interface IIncomeService
    {
        Task<PagedResult<IncomeDto>> GetPagedAsync(PagingParams paging, IncomeFilterDto? filter = null);
        Task<List<IncomeDto>> GetAllAsync();
        Task<IncomeDto?> GetByIdAsync(Guid id);
        Task<IncomeDto> CreateAsync(CreateUpdateIncomeDto dto);
        Task<IncomeDto?> UpdateAsync(Guid id, CreateUpdateIncomeDto dto);
        Task<bool> DeleteAsync(Guid id);
    }
}
