using AutoMapper;
using FinanceControl.Application.Common;
using FinanceControl.Application.DTOs.Account;
using FinanceControl.Application.Interfaces;
using FinanceControl.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace FinanceControl.Infrastructure.Services
{
    public class AccountService : IAccountService
    {
        private readonly FinanceDbContext _db;
        private readonly IMapper _mapper;
        public AccountService(FinanceDbContext db, IMapper mapper)
        {
            _db = db;
            _mapper = mapper;
        }
        public async Task<PagedResult<AccountDto>> GetPagedAsync(PagingParams paging)
        {
            var query = _db.Accounts.AsNoTracking();
            var total = await query.CountAsync();
            var items = await query.Skip((paging.Page - 1) * paging.PageSize).Take(paging.PageSize).ToListAsync();
            return new PagedResult<AccountDto>
            {
                Items = _mapper.Map<List<AccountDto>>(items),
                TotalCount = total,
                Page = paging.Page,
                PageSize = paging.PageSize
            };
        }
        public async Task<List<AccountDto>> GetAllAsync()
        {
            var accounts = await _db.Accounts.AsNoTracking().ToListAsync();
            return _mapper.Map<List<AccountDto>>(accounts);
        }
        public async Task<AccountDto?> GetByIdAsync(Guid id)
        {
            var account = await _db.Accounts.FindAsync(id);
            if (account == null) return null;
            return _mapper.Map<AccountDto>(account);
        }
        public async Task<AccountDto> CreateAsync(CreateAccountDto dto)
        {
            var entity = _mapper.Map<Domain.Entities.Account>(dto);
            _db.Accounts.Add(entity);
            await _db.SaveChangesAsync();
            return _mapper.Map<AccountDto>(entity);
        }
        public async Task<AccountDto?> UpdateAsync(Guid id, UpdateAccountDto dto)
        {
            var entity = await _db.Accounts.FindAsync(id);
            if (entity == null) return null;
            entity.Name = dto.Name;
            entity.BankName = dto.BankName;
            entity.Balance = dto.Balance;
            await _db.SaveChangesAsync();
            return _mapper.Map<AccountDto>(entity);
        }
        public async Task<bool> DeleteAsync(Guid id)
        {
            var entity = await _db.Accounts.FindAsync(id);
            if (entity == null) return false;
            _db.Accounts.Remove(entity);
            await _db.SaveChangesAsync();
            return true;
        }
    }
}
