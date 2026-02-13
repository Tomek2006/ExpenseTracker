using ExpenseTracker.Core.DTOs.Account;
using ExpenseTracker.Core.Entities;
using ExpenseTracker.Core.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ExpenseTracker.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AccountsController : ControllerBase
{
    private readonly IAccountRepository _accountRepo;
    private const int UserId = 1;

    public AccountsController(IAccountRepository accountRepo)
    {
        _accountRepo = accountRepo;
    }

    private static AccountDto MapToDto(Account account)
    {
        return new AccountDto
        {
            AccountId = account.AccountId,
            Name = account.Name,
            Type = account.Type,
            OpeningBalance = account.OpeningBalance,
            CurrencyCode = account.CurrencyCode,
            CurrencySymbol = account.CurrencyCodeNavigation?.Symbol ?? "",
            IsArchived = account.IsArchived,
            CreatedAtUtc = account.CreatedAtUtc
        };
    }

    [HttpGet]
    public async Task<IActionResult> GetAccounts()
    {
        var accounts = await _accountRepo.GetUserAccountsAsync(UserId);
        var accountDtos = accounts.Select(MapToDto).ToList();
        return Ok(accountDtos);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetAccount(int id)
    {
        var account = await _accountRepo.GetSpecificAccountAsync(id, UserId);

        if (account == null)
        {
            return NotFound();
        }

        return Ok(MapToDto(account));
    }

    [HttpPost]
    public async Task<IActionResult> CreateAccount([FromBody] CreateAccountDto dto)
    {
        var account = new Account
        {
            UserId = UserId,
            Name = dto.Name,
            Type = dto.Type,
            CurrencyCode = dto.CurrencyCode,
            OpeningBalance = dto.OpeningBalance
        };

        var created = await _accountRepo.CreateAccountAsync(account);
        var full = await _accountRepo.GetSpecificAccountAsync(created.AccountId, UserId);

        return CreatedAtAction(
            nameof(GetAccount),
            new { id = created.AccountId },
            MapToDto(full!));
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateAccount(int id, [FromBody] UpdateAccountDto dto)
    {
        var account = await _accountRepo.GetSpecificAccountAsync(id, UserId);
        if (account == null) return NotFound();

        account.Name = dto.Name;
        account.Type = dto.Type;
        account.OpeningBalance = dto.OpeningBalance;

        var success = await _accountRepo.UpdateAccountAsync(account);
        if (!success) return NotFound();

        var updated = await _accountRepo.GetSpecificAccountAsync(id, UserId);
        return Ok(MapToDto(updated!));
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteAccount(int id)
    {
        var account = await _accountRepo.GetSpecificAccountAsync(id, UserId);
        if (account == null) return NotFound();

        // Soft delete
        account.IsArchived = true;
        var success = await _accountRepo.UpdateAccountAsync(account);
        if (!success) return NotFound();

        return NoContent();
    }
}
