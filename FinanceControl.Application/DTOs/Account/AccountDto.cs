using System;

namespace FinanceControl.Application.DTOs.Account
{
    public class AccountDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = null!;
        public string? BankName { get; set; }
        public decimal Balance { get; set; }
    }
}
