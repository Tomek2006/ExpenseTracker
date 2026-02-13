using ExpenseTracker.Core.DTOs.Transaction;
using ExpenseTracker.Core.Entities;
using ExpenseTracker.Core.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ExpenseTracker.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TransactionsController : ControllerBase
{
    private readonly ITransactionRepository _transactionRepo;
    private readonly ITagRepository _tagRepo;
    private const int UserId = 1;

    public TransactionsController(
        ITransactionRepository transactionRepo,
        ITagRepository tagRepo)
    {
        _transactionRepo = transactionRepo;
        _tagRepo = tagRepo;
    }

    private static TransactionDto MapToDto(Transaction t)
    {
        return new TransactionDto
        {
            TransactionId = t.TransactionId,
            AccountId = t.AccountId,
            AccountName = t.Account?.Name ?? "",
            CategoryId = t.CategoryId,
            CategoryName = t.Category?.Name,
            MerchantId = t.MerchantId,
            MerchantName = t.Merchant?.Name,
            OccurredAt = t.OccurredAt,
            Amount = t.Amount,
            Memo = t.Memo,
            Type = t.Type,
            IsPending = t.IsPending,
            Tags = t.TransactionTags?.Select(tt => tt.Tag?.Name ?? "").ToList() ?? new List<string>()
        };
    }

    [HttpGet]
    public async Task<IActionResult> GetTransactions(
        [FromQuery] int? accountId,
        [FromQuery] int? categoryId,
        [FromQuery] DateOnly? startDate,
        [FromQuery] DateOnly? endDate,
        [FromQuery] string? type)
    {
        var transactions = await _transactionRepo.GetUserTransactionsAsync(
            UserId, accountId, categoryId, startDate, endDate, type);

        return Ok(transactions.Select(MapToDto));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetTransaction(long id)
    {
        var transaction = await _transactionRepo.GetByIdAsync(id, UserId);
        if (transaction == null) return NotFound();
        return Ok(MapToDto(transaction));
    }

    [HttpPost]
    public async Task<IActionResult> CreateTransaction([FromBody] CreateTransactionDto dto)
    {
        var amount = dto.Amount;
        if (dto.Type == "EXPENSE" && amount > 0)
            amount = -amount;
        if (dto.Type == "INCOME" && amount < 0)
            amount = Math.Abs(amount);

        var transaction = new Transaction
        {
            UserId = UserId,
            AccountId = dto.AccountId,
            CategoryId = dto.CategoryId,
            MerchantId = dto.MerchantId,
            OccurredAt = dto.OccurredAt,
            Amount = amount,
            Memo = dto.Memo,
            Type = dto.Type,
            IsPending = dto.IsPending
        };

        foreach (var tagId in dto.TagIds)
        {
            transaction.TransactionTags.Add(new TransactionTag
            {
                UserId = UserId,
                TagId = tagId
            });
        }

        var created = await _transactionRepo.CreateAsync(transaction);
        return CreatedAtAction(nameof(GetTransaction), new { id = created.TransactionId }, MapToDto(created));
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateTransaction(long id, [FromBody] UpdateTransactionDto dto)
    {
        var transaction = await _transactionRepo.GetByIdAsync(id, UserId);
        if (transaction == null) return NotFound();

        var amount = dto.Amount;
        if (dto.Type == "EXPENSE" && amount > 0) amount = -amount;
        if (dto.Type == "INCOME" && amount < 0) amount = Math.Abs(amount);

        transaction.AccountId = dto.AccountId;
        transaction.CategoryId = dto.CategoryId;
        transaction.MerchantId = dto.MerchantId;
        transaction.OccurredAt = dto.OccurredAt;
        transaction.Amount = amount;
        transaction.Memo = dto.Memo;
        transaction.Type = dto.Type;
        transaction.IsPending = dto.IsPending;

        transaction.TransactionTags.Clear();
        foreach (var tagId in dto.TagIds)
        {
            transaction.TransactionTags.Add(new TransactionTag
            {
                UserId = UserId,
                TagId = tagId
            });
        }

        await _transactionRepo.UpdateAsync(transaction);

        // Reload with navigation properties
        var updated = await _transactionRepo.GetByIdAsync(id, UserId);
        return Ok(MapToDto(updated!));
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteTransaction(long id)
    {
        var success = await _transactionRepo.DeleteAsync(id, UserId);
        if (!success) return NotFound();
        return NoContent();
    }

    [HttpGet("summary")]
    public async Task<IActionResult> GetMonthlySummary(
        [FromQuery] int year,
        [FromQuery] int month)
    {
        var (totalIncome, totalExpenses) = await _transactionRepo.GetMonthlySummaryAsync(
            UserId, year, month);

        return Ok(new
        {
            totalIncome,
            totalExpenses,
            netAmount = totalIncome - totalExpenses
        });
    }

    [HttpGet("category-breakdown")]
    public async Task<IActionResult> GetCategoryBreakdown(
        [FromQuery] DateOnly startDate,
        [FromQuery] DateOnly endDate)
    {
        var breakdown = await _transactionRepo.GetCategoryBreakdownAsync(
            UserId, startDate, endDate);

        return Ok(breakdown.Select(b => new
        {
            categoryName = b.CategoryName,
            color = b.Color,
            amount = b.Amount
        }));
    }
}
