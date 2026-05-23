using System;
using FinanceControl.Domain.Enums;

namespace FinanceControl.Application.DTOs.Expense
{
    public class CreateUpdateExpenseDto
    {
        public Guid? AccountId { get; set; }
        public Guid CategoryId { get; set; }
        public string Description { get; set; } = null!;
        public decimal Amount { get; set; }
        public DateTime Date { get; set; }
        public ExpenseType ExpenseType { get; set; }
        public string? Notes { get; set; }
    }
}
