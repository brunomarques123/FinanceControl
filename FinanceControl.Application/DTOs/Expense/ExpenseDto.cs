using System;

namespace FinanceControl.Application.DTOs.Expense
{
    public class ExpenseDto
    {
        public Guid Id { get; set; }
        public Guid? AccountId { get; set; }
        public Guid CategoryId { get; set; }
        public string Description { get; set; } = null!;
        public decimal Amount { get; set; }
        public DateTime Date { get; set; }
        public int ExpenseType { get; set; }
        public string? Notes { get; set; }
    }
}
