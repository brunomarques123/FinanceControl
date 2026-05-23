using System;
using FinanceControl.Domain.Enums;

namespace FinanceControl.Domain.Entities
{
    public class Expense : BaseEntity
    {
        public Guid? AccountId { get; set; }
        public Account? Account { get; set; }
        public Guid CategoryId { get; set; }
        public Category? Category { get; set; }
        public string Description { get; set; } = null!;
        public decimal Amount { get; set; }
        public DateTime Date { get; set; }
        public ExpenseType ExpenseType { get; set; }
        public string? Notes { get; set; }
    }
}
