using FinanceControl.Application.Common;
using FinanceControl.Application.DTOs.CreditCard;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace FinanceControl.Application.Interfaces
{
    public interface ICreditCardService
    {
        Task<PagedResult<CreditCardDto>> GetPagedAsync(PagingParams paging);
        Task<List<CreditCardDto>> GetAllAsync();
        Task<CreditCardDto?> GetByIdAsync(Guid id);
        Task<CreditCardDto> CreateAsync(CreateCreditCardDto dto);
        Task<CreditCardDto?> UpdateAsync(Guid id, UpdateCreditCardDto dto);
        Task<bool> DeleteAsync(Guid id);
    }
}
