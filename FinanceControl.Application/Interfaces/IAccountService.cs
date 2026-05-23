using FinanceControl.Application.DTOs.Account;
using FinanceControl.Application.Common;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace FinanceControl.Application.Interfaces
{
    public interface IAccountService
    {
        Task<PagedResult<AccountDto>> GetPagedAsync(PagingParams paging);
        Task<List<AccountDto>> GetAllAsync();
        Task<AccountDto?> GetByIdAsync(Guid id);
        Task<AccountDto> CreateAsync(CreateAccountDto dto);
        Task<AccountDto?> UpdateAsync(Guid id, UpdateAccountDto dto);
        Task<bool> DeleteAsync(Guid id);
    }
}
