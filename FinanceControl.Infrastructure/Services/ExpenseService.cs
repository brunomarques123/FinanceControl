using AutoMapper;
using FinanceControl.Application.Common;
using FinanceControl.Application.DTOs.Expense;
using FinanceControl.Application.Interfaces;
using FinanceControl.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace FinanceControl.Infrastructure.Services
{
    public class ExpenseService : IExpenseService
    {
        private readonly FinanceDbContext _db;
        private readonly IMapper _mapper;
        public ExpenseService(FinanceDbContext db, IMapper mapper)
        {
            _db = db;
            _mapper = mapper;
        }
        public async Task<PagedResult<ExpenseDto>> GetPagedAsync(PagingParams paging, ExpenseFilterDto? filter = null)
        {
            var query = _db.Expenses.AsNoTracking().Include(e => e.Category).AsQueryable();
            if (filter != null)
            {
                if (filter.CategoryId.HasValue) query = query.Where(e => e.CategoryId == filter.CategoryId.Value);
                if (filter.ExpenseType.HasValue) query = query.Where(e => e.ExpenseType == filter.ExpenseType.Value);
                if (filter.DateFrom.HasValue) query = query.Where(e => e.Date >= filter.DateFrom.Value);
                if (filter.DateTo.HasValue) query = query.Where(e => e.Date <= filter.DateTo.Value);
            }
            var total = await query.CountAsync();
            var items = await query.OrderByDescending(e => e.Date).Skip((paging.Page - 1) * paging.PageSize).Take(paging.PageSize).ToListAsync();
            return new PagedResult<ExpenseDto>
            {
                Items = _mapper.Map<List<ExpenseDto>>(items),
                TotalCount = total,
                Page = paging.Page,
                PageSize = paging.PageSize
            };
        }
        public async Task<List<ExpenseDto>> GetAllAsync()
        {
            var list = await _db.Expenses.Include(e => e.Category).AsNoTracking().ToListAsync();
            return _mapper.Map<List<ExpenseDto>>(list);
        }
        public async Task<ExpenseDto?> GetByIdAsync(Guid id)
        {
            var item = await _db.Expenses.FindAsync(id);
            if (item == null) return null;
            return _mapper.Map<ExpenseDto>(item);
        }

        public async Task<ExpenseDto> CreateAsync(CreateUpdateExpenseDto dto)
        {
            var entity = _mapper.Map<Domain.Entities.Expense>(dto);
            _db.Expenses.Add(entity);
            await _db.SaveChangesAsync();
            return _mapper.Map<ExpenseDto>(entity);
        }
        public async Task<ExpenseDto?> UpdateAsync(Guid id, CreateUpdateExpenseDto dto)
        {
            var entity = await _db.Expenses.FindAsync(id);
            if (entity == null) return null;
            entity.AccountId = dto.AccountId;
            entity.CategoryId = dto.CategoryId;
            entity.Description = dto.Description;
            entity.Amount = dto.Amount;
            entity.Date = dto.Date;
            entity.ExpenseType = dto.ExpenseType;
            entity.Notes = dto.Notes;
            await _db.SaveChangesAsync();
            return _mapper.Map<ExpenseDto>(entity);
        }
        public async Task<bool> DeleteAsync(Guid id)
        {
            var entity = await _db.Expenses.FindAsync(id);
            if (entity == null) return false;
            _db.Expenses.Remove(entity);
            await _db.SaveChangesAsync();
            return true;
        }
    }
}
