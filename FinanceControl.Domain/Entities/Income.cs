using System;

namespace FinanceControl.Domain.Entities
{
    public class Income : BaseEntity
    {
        public Guid? AccountId { get; set; }
        public Account? Account { get; set; }
        public decimal Amount { get; set; }
        public string Source { get; set; } = null!;
        public DateTime Date { get; set; }
        public string? Notes { get; set; }
    }
}
