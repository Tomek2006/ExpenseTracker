namespace ExpenseTracker.Core.DTOs.Category
{
    public class CategoryDto
    {
        public int CategoryId { get; set; }
        public string Name { get; set; } = null!;
        public string Type { get; set; } = null!;
        public string Color { get; set; } = null!;
        public string Icon { get; set; } = null!;
        public bool IsArchived { get; set; }
        public DateTime CreatedAtUtc { get; set; }
    }
}
