using AutoMapper;
using FinanceControl.Application.Common;
using FinanceControl.Application.DTOs.Income;
using FinanceControl.Application.Interfaces;
using FinanceControl.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace FinanceControl.Infrastructure.Services
{
    public class IncomeService : IIncomeService
    {
        private readonly FinanceDbContext _db;
        private readonly IMapper _mapper;
        public IncomeService(FinanceDbContext db, IMapper mapper)
        {
            _db = db;
            _mapper = mapper;
        }
        public async Task<PagedResult<IncomeDto>> GetPagedAsync(PagingParams paging, IncomeFilterDto? filter = null)
        {
            var query = _db.Incomes.AsNoTracking();
            if (filter != null)
            {
                if (filter.DateFrom.HasValue) query = query.Where(i => i.Date >= filter.DateFrom.Value);
                if (filter.DateTo.HasValue) query = query.Where(i => i.Date <= filter.DateTo.Value);
                if (filter.AccountId.HasValue) query = query.Where(i => i.AccountId == filter.AccountId.Value);
            }
            var total = await query.CountAsync();
            var items = await query.OrderByDescending(i => i.Date).Skip((paging.Page - 1) * paging.PageSize).Take(paging.PageSize).ToListAsync();
            return new PagedResult<IncomeDto>
            {
                Items = _mapper.Map<List<IncomeDto>>(items),
                TotalCount = total,
                Page = paging.Page,
                PageSize = paging.PageSize
            };
        }
        public async Task<List<IncomeDto>> GetAllAsync()
        {
            var list = await _db.Incomes.AsNoTracking().ToListAsync();
            return _mapper.Map<List<IncomeDto>>(list);
        }
        public async Task<IncomeDto?> GetByIdAsync(Guid id)
        {
            var item = await _db.Incomes.FindAsync(id);
            if (item == null) return null;
            return _mapper.Map<IncomeDto>(item);
        }
        public async Task<IncomeDto> CreateAsync(CreateUpdateIncomeDto dto)
        {
            var entity = _mapper.Map<Domain.Entities.Income>(dto);
            _db.Incomes.Add(entity);
            await _db.SaveChangesAsync();
            return _mapper.Map<IncomeDto>(entity);
        }
        public async Task<IncomeDto?> UpdateAsync(Guid id, CreateUpdateIncomeDto dto)
        {
            var entity = await _db.Incomes.FindAsync(id);
            if (entity == null) return null;
            entity.AccountId = dto.AccountId;
            entity.Amount = dto.Amount;
            entity.Source = dto.Source;
            entity.Date = dto.Date;
            entity.Notes = dto.Notes;
            await _db.SaveChangesAsync();
            return _mapper.Map<IncomeDto>(entity);
        }
        public async Task<bool> DeleteAsync(Guid id)
        {
            var entity = await _db.Incomes.FindAsync(id);
            if (entity == null) return false;
            _db.Incomes.Remove(entity);
            await _db.SaveChangesAsync();
            return true;
        }
    }
}
