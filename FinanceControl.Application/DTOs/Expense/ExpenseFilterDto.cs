using System;
using FinanceControl.Domain.Enums;

namespace FinanceControl.Application.DTOs.Expense
{
    public class ExpenseFilterDto
    {
        public Guid? CategoryId { get; set; }
        public ExpenseType? ExpenseType { get; set; }
        public DateTime? DateFrom { get; set; }
        public DateTime? DateTo { get; set; }
    }
}