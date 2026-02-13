using ExpenseTracker.Core.Entities;
using ExpenseTracker.Infrastructure.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTracker.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SeedController : ControllerBase
{
    private readonly ExpenseTrackerContext _context;

    public SeedController(ExpenseTrackerContext context)
    {
        _context = context;
    }

    [HttpPost]
    public async Task<IActionResult> SeedData()
    {
        if (await _context.Users.AnyAsync())
        {
            return Ok(new { message = "Data already exists. Seed skipped." });
        }

        var user = new User
        {
            Email = "tomek@local.app",
            DisplayName = "Tomek"
        };
        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        var checking = new Account
        {
            UserId = user.UserId,
            Name = "TD Chequing",
            Type = "CHECKING",
            CurrencyCode = "CAD",
            OpeningBalance = 2500.00m
        };
        var savings = new Account
        {
            UserId = user.UserId,
            Name = "Savings",
            Type = "SAVINGS",
            CurrencyCode = "CAD",
            OpeningBalance = 10000.00m
        };
        var credit = new Account
        {
            UserId = user.UserId,
            Name = "Visa Credit Card",
            Type = "CREDIT",
            CurrencyCode = "CAD",
            OpeningBalance = -450.00m
        };
        _context.Accounts.AddRange(checking, savings, credit);
        await _context.SaveChangesAsync();

        var groceries = new Category { UserId = user.UserId, Name = "Groceries", Type = "EXPENSE", Color = "#22C55E", Icon = "cart" };
        var rent = new Category { UserId = user.UserId, Name = "Rent", Type = "EXPENSE", Color = "#EF4444", Icon = "home" };
        var utilities = new Category { UserId = user.UserId, Name = "Utilities", Type = "EXPENSE", Color = "#F59E0B", Icon = "zap" };
        var transport = new Category { UserId = user.UserId, Name = "Transportation", Type = "EXPENSE", Color = "#3B82F6", Icon = "car" };
        var entertainment = new Category { UserId = user.UserId, Name = "Entertainment", Type = "EXPENSE", Color = "#8B5CF6", Icon = "film" };
        var dining = new Category { UserId = user.UserId, Name = "Dining Out", Type = "EXPENSE", Color = "#EC4899", Icon = "utensils" };
        var salary = new Category { UserId = user.UserId, Name = "Salary", Type = "INCOME", Color = "#10B981", Icon = "briefcase" };
        var freelance = new Category { UserId = user.UserId, Name = "Freelance", Type = "INCOME", Color = "#06B6D4", Icon = "laptop" };

        _context.Categories.AddRange(groceries, rent, utilities, transport, entertainment, dining, salary, freelance);
        await _context.SaveChangesAsync();

        var walmart = new Merchant { UserId = user.UserId, Name = "Walmart" };
        var nofrills = new Merchant { UserId = user.UserId, Name = "No Frills" };
        var netflix = new Merchant { UserId = user.UserId, Name = "Netflix" };
        var uber = new Merchant { UserId = user.UserId, Name = "Uber" };
        var timhortons = new Merchant { UserId = user.UserId, Name = "Tim Hortons" };

        _context.Merchants.AddRange(walmart, nofrills, netflix, uber, timhortons);
        await _context.SaveChangesAsync();

        var tagRecurring = new Tag { UserId = user.UserId, Name = "recurring" };
        var tagEssential = new Tag { UserId = user.UserId, Name = "essential" };
        var tagFun = new Tag { UserId = user.UserId, Name = "fun" };

        _context.Tags.AddRange(tagRecurring, tagEssential, tagFun);
        await _context.SaveChangesAsync();

        var today = DateOnly.FromDateTime(DateTime.Today);
        var firstOfMonth = new DateOnly(today.Year, today.Month, 1);

        var transactions = new List<Transaction>
        {
            new Transaction
            {
                UserId = user.UserId, AccountId = checking.AccountId,
                CategoryId = salary.CategoryId, OccurredAt = firstOfMonth,
                Amount = 3200.00m, Type = "INCOME", Memo = "Monthly salary"
            },
            new Transaction
            {
                UserId = user.UserId, AccountId = checking.AccountId,
                CategoryId = rent.CategoryId, OccurredAt = firstOfMonth.AddDays(1),
                Amount = -1200.00m, Type = "EXPENSE", Memo = "Monthly rent"
            },
            new Transaction
            {
                UserId = user.UserId, AccountId = checking.AccountId,
                CategoryId = groceries.CategoryId, MerchantId = walmart.MerchantId,
                OccurredAt = firstOfMonth.AddDays(3),
                Amount = -85.47m, Type = "EXPENSE", Memo = "Weekly groceries"
            },
            new Transaction
            {
                UserId = user.UserId, AccountId = checking.AccountId,
                CategoryId = groceries.CategoryId, MerchantId = nofrills.MerchantId,
                OccurredAt = firstOfMonth.AddDays(7),
                Amount = -62.30m, Type = "EXPENSE", Memo = "Groceries"
            },
            new Transaction
            {
                UserId = user.UserId, AccountId = checking.AccountId,
                CategoryId = utilities.CategoryId, OccurredAt = firstOfMonth.AddDays(5),
                Amount = -145.00m, Type = "EXPENSE", Memo = "Hydro bill"
            },
            new Transaction
            {
                UserId = user.UserId, AccountId = checking.AccountId,
                CategoryId = transport.CategoryId, MerchantId = uber.MerchantId,
                OccurredAt = firstOfMonth.AddDays(4),
                Amount = -18.50m, Type = "EXPENSE", Memo = "Uber to downtown"
            },
            new Transaction
            {
                UserId = user.UserId, AccountId = credit.AccountId,
                CategoryId = entertainment.CategoryId, MerchantId = netflix.MerchantId,
                OccurredAt = firstOfMonth.AddDays(1),
                Amount = -16.99m, Type = "EXPENSE", Memo = "Netflix subscription"
            },
            new Transaction
            {
                UserId = user.UserId, AccountId = credit.AccountId,
                CategoryId = dining.CategoryId, MerchantId = timhortons.MerchantId,
                OccurredAt = firstOfMonth.AddDays(6),
                Amount = -12.45m, Type = "EXPENSE", Memo = "Coffee and sandwich"
            },
            new Transaction
            {
                UserId = user.UserId, AccountId = checking.AccountId,
                CategoryId = freelance.CategoryId, OccurredAt = firstOfMonth.AddDays(8),
                Amount = 500.00m, Type = "INCOME", Memo = "Website project"
            },
            new Transaction
            {
                UserId = user.UserId, AccountId = checking.AccountId,
                CategoryId = groceries.CategoryId, MerchantId = walmart.MerchantId,
                OccurredAt = firstOfMonth.AddDays(10),
                Amount = -93.22m, Type = "EXPENSE", Memo = "Weekly groceries"
            }
        };

        _context.Transactions.AddRange(transactions);
        await _context.SaveChangesAsync();

        var yearMonth = $"{today.Year:D4}-{today.Month:D2}";
        var budgets = new List<MonthlyBudget>
        {
            new MonthlyBudget { UserId = user.UserId, CategoryId = groceries.CategoryId, YearMonth = yearMonth, Amount = 400.00m },
            new MonthlyBudget { UserId = user.UserId, CategoryId = rent.CategoryId, YearMonth = yearMonth, Amount = 1200.00m },
            new MonthlyBudget { UserId = user.UserId, CategoryId = utilities.CategoryId, YearMonth = yearMonth, Amount = 200.00m },
            new MonthlyBudget { UserId = user.UserId, CategoryId = entertainment.CategoryId, YearMonth = yearMonth, Amount = 50.00m },
            new MonthlyBudget { UserId = user.UserId, CategoryId = dining.CategoryId, YearMonth = yearMonth, Amount = 100.00m },
            new MonthlyBudget { UserId = user.UserId, CategoryId = transport.CategoryId, YearMonth = yearMonth, Amount = 150.00m }
        };

        _context.MonthlyBudgets.AddRange(budgets);
        await _context.SaveChangesAsync();

        return Ok(new
        {
            message = "Seed data created successfully!",
            userId = user.UserId,
            accounts = 3,
            categories = 8,
            merchants = 5,
            tags = 3,
            transactions = transactions.Count,
            budgets = budgets.Count
        });
    }
}
