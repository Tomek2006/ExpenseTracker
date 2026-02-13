using ExpenseTracker.Core.DTOs.Budget;
using ExpenseTracker.Core.Entities;
using ExpenseTracker.Core.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ExpenseTracker.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BudgetsController : ControllerBase
{
    private readonly IMonthlyBudgetRepository _budgetRepo;
    private const int UserId = 1;

    public BudgetsController(IMonthlyBudgetRepository budgetRepo)
    {
        _budgetRepo = budgetRepo;
    }

    private static MonthlyBudgetDto MapToDto(MonthlyBudget budget)
    {
        return new MonthlyBudgetDto
        {
            BudgetId = budget.BudgetId,
            CategoryId = budget.CategoryId,
            CategoryName = budget.Category?.Name ?? "",
            CategoryColor = budget.Category?.Color ?? "#6B7280",
            YearMonth = budget.YearMonth,
            Amount = budget.Amount
        };
    }

    [HttpGet]
    public async Task<IActionResult> GetBudgets([FromQuery] string yearMonth)
    {
        var budgets = await _budgetRepo.GetByMonthAsync(UserId, yearMonth);
        return Ok(budgets.Select(MapToDto));
    }

    [HttpPost]
    public async Task<IActionResult> CreateBudget([FromBody] CreateMonthlyBudgetDto dto)
    {
        var budget = new MonthlyBudget
        {
            UserId = UserId,
            CategoryId = dto.CategoryId,
            YearMonth = dto.YearMonth,
            Amount = dto.Amount
        };

        var created = await _budgetRepo.CreateAsync(budget);
        return CreatedAtAction(nameof(GetBudgets), null, MapToDto(created));
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateBudget(int id, [FromBody] UpdateMonthlyBudgetDto dto)
    {
        var budget = await _budgetRepo.GetByIdAsync(id, UserId);
        if (budget == null) return NotFound();

        budget.Amount = dto.Amount;
        await _budgetRepo.UpdateAsync(budget);

        // Reload to get category info
        var updated = await _budgetRepo.GetByIdAsync(id, UserId);
        return Ok(MapToDto(updated!));
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteBudget(int id)
    {
        var success = await _budgetRepo.DeleteAsync(id, UserId);
        if (!success) return NotFound();
        return NoContent();
    }

    [HttpGet("vs-actual")]
    public async Task<IActionResult> GetBudgetVsActual([FromQuery] string yearMonth)
    {
        var results = await _budgetRepo.GetBudgetVsActualAsync(UserId, yearMonth);
        return Ok(results);
    }
}
