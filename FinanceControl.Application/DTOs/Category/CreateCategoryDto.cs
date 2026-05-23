namespace FinanceControl.Application.DTOs.Category
{
    public class CreateCategoryDto
    {
        public string Name { get; set; } = null!;
        public int Type { get; set; } // CategoryType enum value
    }
}
