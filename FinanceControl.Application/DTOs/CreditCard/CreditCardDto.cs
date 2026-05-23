using System;

namespace FinanceControl.Application.DTOs.CreditCard
{
    public class CreditCardDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = null!;
        public decimal Limit { get; set; }
        public int ClosingDay { get; set; }
        public int DueDay { get; set; }
        public string? Notes { get; set; }
    }
}
