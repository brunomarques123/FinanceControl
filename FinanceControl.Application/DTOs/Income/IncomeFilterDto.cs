using System;

namespace FinanceControl.Application.DTOs.Income
{
    public class IncomeFilterDto
    {
        public DateTime? DateFrom { get; set; }
        public DateTime? DateTo { get; set; }
        public Guid? AccountId { get; set; }
    }
}
