using ExpenseTracker.Core.DTOs.Category;
using ExpenseTracker.Core.Entities;
using ExpenseTracker.Core.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ExpenseTracker.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoriesController : ControllerBase
{
    private readonly ICategoryRepository _categoryRepo;
    private const int UserId = 1;

    public CategoriesController(ICategoryRepository categoryRepo)
    {
        _categoryRepo = categoryRepo;
    }

    private static CategoryDto MapToDto(Category category)
    {
        return new CategoryDto
        {
            CategoryId = category.CategoryId,
            Name = category.Name,
            Type = category.Type,
            Color = category.Color,
            Icon = category.Icon,
            IsArchived = category.IsArchived,
            CreatedAtUtc = category.CreatedAtUtc
        };
    }

    [HttpGet]
    public async Task<IActionResult> GetCategories()
    {
        var categories = await _categoryRepo.GetUserCategoriesAsync(UserId);
        return Ok(categories.Select(MapToDto));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetCategory(int id)
    {
        var category = await _categoryRepo.GetByIdAsync(id, UserId);
        if (category == null) return NotFound();
        return Ok(MapToDto(category));
    }

    [HttpPost]
    public async Task<IActionResult> CreateCategory([FromBody] CreateCategoryDto dto)
    {
        var category = new Category
        {
            UserId = UserId,
            Name = dto.Name,
            Type = dto.Type,
            Color = dto.Color ?? "#6B7280",
            Icon = dto.Icon ?? "circle"
        };

        var created = await _categoryRepo.CreateAsync(category);
        return CreatedAtAction(nameof(GetCategory), new { id = created.CategoryId }, MapToDto(created));
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateCategory(int id, [FromBody] UpdateCategoryDto dto)
    {
        var category = await _categoryRepo.GetByIdAsync(id, UserId);
        if (category == null) return NotFound();

        category.Name = dto.Name;
        if (dto.Color != null) category.Color = dto.Color;
        if (dto.Icon != null) category.Icon = dto.Icon;

        await _categoryRepo.UpdateAsync(category);

        var updated = await _categoryRepo.GetByIdAsync(id, UserId);
        return Ok(MapToDto(updated!));
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteCategory(int id)
    {
        var success = await _categoryRepo.ArchiveAsync(id, UserId);
        if (!success) return NotFound();
        return NoContent();
    }
}
