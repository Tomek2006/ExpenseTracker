namespace ExpenseTracker.Core.DTOs.Category
{
    public class CreateCategoryDto
    {
        public string Name { get; set; } = null!;
        public string Type { get; set; } = null!;
        public string? Color { get; set; }
        public string? Icon { get; set; }
    }
}
