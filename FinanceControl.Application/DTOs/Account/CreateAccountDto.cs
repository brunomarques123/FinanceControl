namespace FinanceControl.Application.DTOs.Account
{
    public class CreateAccountDto
    {
        public string Name { get; set; } = null!;
        public string? BankName { get; set; }
        public decimal Balance { get; set; }
    }
}
