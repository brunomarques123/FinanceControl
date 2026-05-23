using System;

namespace FinanceControl.Application.DTOs.CreditCard
{
    public class UpdateCreditCardDto
    {
        public string Name { get; set; } = null!;
        public decimal Limit { get; set; }
        public int ClosingDay { get; set; }
        public int DueDay { get; set; }
    }
}
