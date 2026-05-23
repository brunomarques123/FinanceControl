using System;

namespace FinanceControl.Application.DTOs.Income
{
    public class CreateUpdateIncomeDto
    {
        public Guid? AccountId { get; set; }
        public decimal Amount { get; set; }
        public string Source { get; set; } = null!;
        public DateTime Date { get; set; }
        public string? Notes { get; set; }
    }
}
