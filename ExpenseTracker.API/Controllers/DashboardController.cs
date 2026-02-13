using ExpenseTracker.Core.DTOs.Dashboard;
using ExpenseTracker.Core.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ExpenseTracker.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DashboardController : ControllerBase
{
    private readonly ITransactionRepository _transactionRepo;
    private readonly IMonthlyBudgetRepository _budgetRepo;
    private readonly IAccountRepository _accountRepo;
    private const int UserId = 1;

    public DashboardController(
        ITransactionRepository transactionRepo,
        IMonthlyBudgetRepository budgetRepo,
        IAccountRepository accountRepo)
    {
        _transactionRepo = transactionRepo;
        _budgetRepo = budgetRepo;
        _accountRepo = accountRepo;
    }

    [HttpGet]
    public async Task<IActionResult> GetDashboard(
        [FromQuery] int year,
        [FromQuery] int month)
    {
        var startDate = new DateOnly(year, month, 1);
        var endDate = startDate.AddMonths(1).AddDays(-1);
        var yearMonth = $"{year:D4}-{month:D2}";

        var (totalIncome, totalExpenses) = await _transactionRepo
            .GetMonthlySummaryAsync(UserId, year, month);

        var categoryBreakdown = await _transactionRepo
            .GetCategoryBreakdownAsync(UserId, startDate, endDate);

        var dailySpending = await _transactionRepo
            .GetDailySpendingAsync(UserId, year, month);

        var recentTransactions = await _transactionRepo
            .GetRecentTransactionsAsync(UserId, 10);

        var accounts = await _accountRepo.GetUserAccountsAsync(UserId);

        var dashboard = new DashboardDto
        {
            TotalIncome = totalIncome,
            TotalExpenses = totalExpenses,
            NetAmount = totalIncome - totalExpenses,

            CategoryBreakdown = categoryBreakdown.Select(c => new CategoryBreakdownItem
            {
                CategoryName = c.CategoryName,
                Color = c.Color,
                Amount = c.Amount
            }).ToList(),

            DailySpending = dailySpending.Select(d => new DailySpendingItem
            {
                Date = d.Date,
                Amount = d.Amount
            }).ToList(),

            RecentTransactions = recentTransactions.Select(t => new RecentTransactionItem
            {
                TransactionId = t.TransactionId,
                OccurredAt = t.OccurredAt,
                Amount = t.Amount,
                Type = t.Type,
                CategoryName = t.Category?.Name,
                Memo = t.Memo,
                AccountName = t.Account?.Name ?? ""
            }).ToList(),

            AccountBalances = accounts.Select(a => new AccountBalanceItem
            {
                AccountId = a.AccountId,
                Name = a.Name,
                Type = a.Type,
                Balance = a.OpeningBalance, // TODO: add transaction sums for real balance
                CurrencySymbol = a.CurrencyCodeNavigation?.Symbol ?? "$"
            }).ToList()
        };

        return Ok(dashboard);
    }
}
