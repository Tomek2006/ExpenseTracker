namespace ExpenseTracker.Core.DTOs.Category
{
    public class UpdateCategoryDto
    {
        public string Name { get; set; } = null!;
        public string? Color { get; set; }
        public string? Icon { get; set; }
    }
}
