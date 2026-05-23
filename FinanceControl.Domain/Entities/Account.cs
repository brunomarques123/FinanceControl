using System.Collections.Generic;

namespace FinanceControl.Domain.Entities
{
    public class Account : BaseEntity
    {
        public string Name { get; set; } = null!;
        public string? BankName { get; set; }
        public decimal Balance { get; set; }
        public ICollection<Income>? Incomes { get; set; }
        public ICollection<Expense>? Expenses { get; set; }
    }
}
