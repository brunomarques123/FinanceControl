using AutoMapper;
using FinanceControl.Application.Common;
using FinanceControl.Application.DTOs.CreditCard;
using FinanceControl.Application.Interfaces;
using FinanceControl.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace FinanceControl.Infrastructure.Services
{
    public class CreditCardService : ICreditCardService
    {
        private readonly FinanceDbContext _db;
        private readonly IMapper _mapper;
        public CreditCardService(FinanceDbContext db, IMapper mapper)
        {
            _db = db;
            _mapper = mapper;
        }
        public async Task<PagedResult<CreditCardDto>> GetPagedAsync(PagingParams paging)
        {
            var query = _db.CreditCards.AsNoTracking();
            var total = await query.CountAsync();
            var items = await query.Skip((paging.Page - 1) * paging.PageSize).Take(paging.PageSize).ToListAsync();
            return new PagedResult<CreditCardDto>
            {
                Items = _mapper.Map<List<CreditCardDto>>(items),
                TotalCount = total,
                Page = paging.Page,
                PageSize = paging.PageSize
            };
        }
        public async Task<List<CreditCardDto>> GetAllAsync()
        {
            var list = await _db.CreditCards.AsNoTracking().ToListAsync();
            return _mapper.Map<List<CreditCardDto>>(list);
        }

        public async Task<CreditCardDto?> GetByIdAsync(Guid id)
        {
            var item = await _db.CreditCards.FindAsync(id);
            if (item == null) return null;
            return _mapper.Map<CreditCardDto>(item);
        }
        public async Task<CreditCardDto> CreateAsync(CreateCreditCardDto dto)
        {
            var entity = _mapper.Map<Domain.Entities.CreditCard>(dto);
            _db.CreditCards.Add(entity);
            await _db.SaveChangesAsync();
            return _mapper.Map<CreditCardDto>(entity);
        }
        public async Task<CreditCardDto?> UpdateAsync(Guid id, UpdateCreditCardDto dto)
        {
            var entity = await _db.CreditCards.FindAsync(id);
            if (entity == null) return null;
            entity.Name = dto.Name;
            entity.Limit = dto.Limit;
            entity.ClosingDay = dto.ClosingDay;
            entity.DueDay = dto.DueDay;
            await _db.SaveChangesAsync();
            return _mapper.Map<CreditCardDto>(entity);
        }
        public async Task<bool> DeleteAsync(Guid id)
        {
            var entity = await _db.CreditCards.FindAsync(id);
            if (entity == null) return false;
            _db.CreditCards.Remove(entity);
            await _db.SaveChangesAsync();
            return true;
        }
    }
}
