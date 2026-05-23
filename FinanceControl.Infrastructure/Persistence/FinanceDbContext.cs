using FinanceControl.Application.Interfaces;
using FinanceControl.Domain.Entities;
using FinanceControl.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Threading;
using System.Threading.Tasks;
using System;

namespace FinanceControl.Infrastructure.Persistence
{
    public class FinanceDbContext : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>
    {
        private readonly ICurrentUserService _currentUser;
        public FinanceDbContext(DbContextOptions<FinanceDbContext> options, ICurrentUserService currentUser) : base(options)
        {
            _currentUser = currentUser;
        }

        public DbSet<Account> Accounts { get; set; } = null!;
        public DbSet<Category> Categories { get; set; } = null!;
        public DbSet<Income> Incomes { get; set; } = null!;
        public DbSet<Expense> Expenses { get; set; } = null!;
        public DbSet<CreditCard> CreditCards { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Global query filters for user isolation
            builder.Entity<Account>().HasQueryFilter(a => _currentUser.UserId != null && a.UserId == _currentUser.UserId);
            builder.Entity<Category>().HasQueryFilter(c => _currentUser.UserId != null && c.UserId == _currentUser.UserId);
            builder.Entity<Income>().HasQueryFilter(i => _currentUser.UserId != null && i.UserId == _currentUser.UserId);
            builder.Entity<Expense>().HasQueryFilter(e => _currentUser.UserId != null && e.UserId == _currentUser.UserId);
            builder.Entity<CreditCard>().HasQueryFilter(cc => _currentUser.UserId != null && cc.UserId == _currentUser.UserId);
        }

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            var entries = ChangeTracker.Entries<BaseEntity>();
            foreach (var entry in entries)
            {
                if (entry.State == EntityState.Added) entry.Entity.CreatedAt = DateTime.UtcNow;
                if (entry.State == EntityState.Modified) entry.Entity.UpdatedAt = DateTime.UtcNow;
                if (_currentUser.UserId != null) entry.Entity.UserId = _currentUser.UserId.Value;
            }

            return base.SaveChangesAsync(cancellationToken);
        }
    }
}
