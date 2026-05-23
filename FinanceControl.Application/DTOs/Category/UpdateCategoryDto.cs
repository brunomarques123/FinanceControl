using FinanceControl.Domain.Enums;

namespace FinanceControl.Application.DTOs.Category
{
    public class UpdateCategoryDto
    {
        public string Name { get; set; } = null!;
        public CategoryType Type { get; set; }
    }
}
