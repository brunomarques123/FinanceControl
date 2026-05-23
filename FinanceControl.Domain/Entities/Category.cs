using FinanceControl.Domain.Enums;
using System.Collections.Generic;

namespace FinanceControl.Domain.Entities
{
    public class Category : BaseEntity
    {
        public string Name { get; set; } = null!;
        public CategoryType Type { get; set; }
        public ICollection<Expense>? Expenses { get; set; }
    }
}
