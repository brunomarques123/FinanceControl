using AutoMapper;
using FinanceControl.Application.Common;
using FinanceControl.Application.DTOs.Category;
using FinanceControl.Application.Interfaces;
using FinanceControl.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace FinanceControl.Infrastructure.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly FinanceDbContext _db;
        private readonly IMapper _mapper;
        public CategoryService(FinanceDbContext db, IMapper mapper)
        {
            _db = db;
            _mapper = mapper;
        }
        public async Task<PagedResult<CategoryDto>> GetPagedAsync(PagingParams paging, string? search = null)
        {
            var query = _db.Categories.AsNoTracking();
            if (!string.IsNullOrWhiteSpace(search))
                query = query.Where(c => c.Name.Contains(search));
            var total = await query.CountAsync();
            var items = await query.Skip((paging.Page - 1) * paging.PageSize).Take(paging.PageSize).ToListAsync();
            return new PagedResult<CategoryDto>
            {
                Items = _mapper.Map<List<CategoryDto>>(items),
                TotalCount = total,
                Page = paging.Page,
                PageSize = paging.PageSize
            };
        }
        public async Task<List<CategoryDto>> GetAllAsync()
        {
            var list = await _db.Categories.AsNoTracking().ToListAsync();
            return _mapper.Map<List<CategoryDto>>(list);
        }
        public async Task<CategoryDto?> GetByIdAsync(Guid id)
        {
            var item = await _db.Categories.FindAsync(id);
            if (item == null) return null;
            return _mapper.Map<CategoryDto>(item);
        }
        public async Task<CategoryDto> CreateAsync(CreateCategoryDto dto)
        {
            var entity = _mapper.Map<Domain.Entities.Category>(dto);
            _db.Categories.Add(entity);
            await _db.SaveChangesAsync();
            return _mapper.Map<CategoryDto>(entity);
        }
        public async Task<CategoryDto?> UpdateAsync(Guid id, UpdateCategoryDto dto)
        {
            var entity = await _db.Categories.FindAsync(id);
            if (entity == null) return null;
            entity.Name = dto.Name;
            entity.Type = dto.Type;
            await _db.SaveChangesAsync();
            return _mapper.Map<CategoryDto>(entity);
        }
        public async Task<bool> DeleteAsync(Guid id)
        {
            var entity = await _db.Categories.FindAsync(id);
            if (entity == null) return false;
            _db.Categories.Remove(entity);
            await _db.SaveChangesAsync();
            return true;
        }
    }
}
