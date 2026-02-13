using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using ExpenseTracker.Core.Entities;

namespace ExpenseTracker.Infrastructure.Models;

public partial class ExpenseTrackerContext : DbContext
{
    public ExpenseTrackerContext()
    {
    }

    public ExpenseTrackerContext(DbContextOptions<ExpenseTrackerContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Account> Accounts { get; set; }

    public virtual DbSet<Attachment> Attachments { get; set; }

    public virtual DbSet<Category> Categories { get; set; }

    public virtual DbSet<CategoryRule> CategoryRules { get; set; }

    public virtual DbSet<Currency> Currencies { get; set; }

    public virtual DbSet<ImportTransactionStaging> ImportTransactionStagings { get; set; }

    public virtual DbSet<Merchant> Merchants { get; set; }

    public virtual DbSet<MonthlyBudget> MonthlyBudgets { get; set; }

    public virtual DbSet<Reconciliation> Reconciliations { get; set; }

    public virtual DbSet<Statement> Statements { get; set; }

    public virtual DbSet<Tag> Tags { get; set; }

    public virtual DbSet<Transaction> Transactions { get; set; }

    public virtual DbSet<TransactionSplit> TransactionSplits { get; set; }

    public virtual DbSet<TransactionTag> TransactionTags { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<UserPreference> UserPreferences { get; set; }

    // OnConfiguring is only used as a fallback if options weren't set by Program.cs.
    // The connection string in Program.cs (from appsettings.json) takes priority.
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlServer("Server=TOMEK;Database=ExpenseTracker;Trusted_Connection=True;TrustServerCertificate=True;");
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Account>(entity =>
        {
            entity.ToTable("Account");

            entity.HasIndex(e => new { e.UserId, e.Name }, "UQ_Account_NamePerUser").IsUnique();

            entity.Property(e => e.CreatedAtUtc)
                .HasPrecision(3)
                .HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.CurrencyCode)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Name).HasMaxLength(80);
            entity.Property(e => e.OpeningBalance).HasColumnType("decimal(19, 4)");
            entity.Property(e => e.Type)
                .HasMaxLength(20)
                .IsUnicode(false);

            entity.HasOne(d => d.CurrencyCodeNavigation).WithMany(p => p.Accounts)
                .HasForeignKey(d => d.CurrencyCode)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Account_Currency");

            entity.HasOne(d => d.User).WithMany(p => p.Accounts)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK_Account_User");
        });

        modelBuilder.Entity<Attachment>(entity =>
        {
            entity.ToTable("Attachment");

            entity.HasIndex(e => e.TransactionId, "IX_Attachment_Txn");

            entity.HasIndex(e => e.UploadedByUserId, "IX_Attachment_User");

            entity.HasIndex(e => e.FileUrl, "UQ_Attachment_FileUrl").IsUnique();

            entity.Property(e => e.ContentType)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.FileName).HasMaxLength(255);
            entity.Property(e => e.FileUrl).HasMaxLength(500);
            entity.Property(e => e.UploadedAtUtc)
                .HasPrecision(3)
                .HasDefaultValueSql("(sysutcdatetime())");

            entity.HasOne(d => d.Transaction).WithMany(p => p.Attachments)
                .HasForeignKey(d => d.TransactionId)
                .HasConstraintName("FK_Attachment_Transaction");

            entity.HasOne(d => d.UploadedByUser).WithMany(p => p.Attachments)
                .HasForeignKey(d => d.UploadedByUserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Attachment_User");
        });

        modelBuilder.Entity<Category>(entity =>
        {
            entity.ToTable("Category");

            entity.HasIndex(e => e.UserId, "IX_Category_User");

            entity.HasIndex(e => new { e.UserId, e.Name }, "UQ_Category_NamePerUser").IsUnique();

            entity.Property(e => e.Color)
                .HasMaxLength(7)
                .IsUnicode(false)
                .HasDefaultValue("#6B7280");
            entity.Property(e => e.CreatedAtUtc)
                .HasPrecision(3)
                .HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.Icon)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("circle");
            entity.Property(e => e.Name).HasMaxLength(100);
            entity.Property(e => e.Type)
                .HasMaxLength(10)
                .IsUnicode(false);

            entity.HasOne(d => d.User).WithMany(p => p.Categories)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK_Category_User");
        });

        modelBuilder.Entity<CategoryRule>(entity =>
        {
            entity.HasKey(e => e.RuleId);

            entity.ToTable("CategoryRule");

            entity.HasIndex(e => e.CategoryId, "IX_Rule_Category");

            entity.HasIndex(e => new { e.UserId, e.Priority }, "IX_Rule_UserPriority");

            entity.HasIndex(e => new { e.UserId, e.MatchField, e.Pattern }, "UQ_Rule_UserFieldPattern").IsUnique();

            entity.Property(e => e.CreatedAtUtc)
                .HasPrecision(3)
                .HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.MatchField)
                .HasMaxLength(12)
                .IsUnicode(false);
            entity.Property(e => e.MatchType)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Pattern).HasMaxLength(120);

            entity.HasOne(d => d.Category).WithMany(p => p.CategoryRules)
                .HasForeignKey(d => d.CategoryId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CategoryRule_Category");

            entity.HasOne(d => d.User).WithMany(p => p.CategoryRules)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK_CategoryRule_User");
        });

        modelBuilder.Entity<Currency>(entity =>
        {
            entity.HasKey(e => e.CurrencyCode);

            entity.ToTable("Currency");

            entity.Property(e => e.CurrencyCode)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Symbol).HasMaxLength(8);
        });

        modelBuilder.Entity<ImportTransactionStaging>(entity =>
        {
            entity.HasKey(e => e.StagingId).HasName("PK_ImportStage");

            entity.ToTable("Import_TransactionStaging");

            entity.HasIndex(e => e.UserId, "IX_Stage_User");

            entity.HasIndex(e => new { e.UserId, e.ExternalRef }, "UX_Stage_User_ExternalRef")
                .IsUnique()
                .HasFilter("([ExternalRef] IS NOT NULL)");

            entity.HasIndex(e => new { e.UserId, e.RawDate, e.RawAmount, e.RawMemo }, "UX_Stage_User_RawKey").IsUnique();

            entity.Property(e => e.ExternalRef)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.LoadedAtUtc)
                .HasPrecision(3)
                .HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.RawAmount).HasMaxLength(40);
            entity.Property(e => e.RawDate).HasMaxLength(40);
            entity.Property(e => e.RawMemo).HasMaxLength(300);
            entity.Property(e => e.RawMerchant).HasMaxLength(120);
            entity.Property(e => e.Source)
                .HasMaxLength(40)
                .IsUnicode(false);

            entity.HasOne(d => d.User).WithMany(p => p.ImportTransactionStagings)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK_ImportStage_User");
        });

        modelBuilder.Entity<Merchant>(entity =>
        {
            entity.ToTable("Merchant");

            entity.HasIndex(e => new { e.UserId, e.Name }, "UQ_Merchant_NamePerUser").IsUnique();

            entity.Property(e => e.Name).HasMaxLength(100);

            entity.HasOne(d => d.User).WithMany(p => p.Merchants)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK_Merchant_User");
        });

        modelBuilder.Entity<MonthlyBudget>(entity =>
        {
            entity.HasKey(e => e.BudgetId);

            entity.ToTable("MonthlyBudget");

            entity.HasIndex(e => e.CategoryId, "IX_Budget_Category");

            entity.HasIndex(e => new { e.UserId, e.YearMonth }, "IX_Budget_UserMonth");

            entity.HasIndex(e => new { e.UserId, e.CategoryId, e.YearMonth }, "UQ_Budget_UserCategoryMonth").IsUnique();

            entity.Property(e => e.Amount).HasColumnType("decimal(19, 4)");
            entity.Property(e => e.CreatedAtUtc)
                .HasPrecision(3)
                .HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.YearMonth)
                .HasMaxLength(7)
                .IsUnicode(false)
                .IsFixedLength();

            entity.HasOne(d => d.Category).WithMany(p => p.MonthlyBudgets)
                .HasForeignKey(d => d.CategoryId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Budget_Category");

            entity.HasOne(d => d.User).WithMany(p => p.MonthlyBudgets)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK_Budget_User");
        });

        modelBuilder.Entity<Reconciliation>(entity =>
        {
            entity.HasKey(e => e.TransactionId);

            entity.ToTable("Reconciliation");

            entity.HasIndex(e => e.StatementId, "IX_Recon_StatementId");

            entity.HasIndex(e => e.ClearedByUserId, "IX_Recon_UserId");

            entity.Property(e => e.TransactionId).ValueGeneratedNever();
            entity.Property(e => e.ClearedAtUtc)
                .HasPrecision(3)
                .HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.IsCleared).HasDefaultValue(true);
            entity.Property(e => e.Notes).HasMaxLength(300);

            entity.HasOne(d => d.ClearedByUser).WithMany(p => p.Reconciliations)
                .HasForeignKey(d => d.ClearedByUserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Recon_User");

            entity.HasOne(d => d.Statement).WithMany(p => p.Reconciliations)
                .HasForeignKey(d => d.StatementId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Recon_Statement");

            entity.HasOne(d => d.Transaction).WithOne(p => p.Reconciliation)
                .HasForeignKey<Reconciliation>(d => d.TransactionId)
                .HasConstraintName("FK_Recon_Transaction");
        });

        modelBuilder.Entity<Statement>(entity =>
        {
            entity.ToTable("Statement");

            entity.HasIndex(e => e.AccountId, "IX_Statement_AccountId");

            entity.HasIndex(e => new { e.AccountId, e.PeriodStart, e.PeriodEnd }, "UQ_Statement_PerAccountPeriod").IsUnique();

            entity.Property(e => e.ClosingBalance).HasColumnType("decimal(19, 4)");
            entity.Property(e => e.CreatedAtUtc)
                .HasPrecision(3)
                .HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.OpeningBalance).HasColumnType("decimal(19, 4)");
            entity.Property(e => e.Status)
                .HasMaxLength(12)
                .IsUnicode(false);
            entity.Property(e => e.UpdatedAtUtc)
                .HasPrecision(3)
                .HasDefaultValueSql("(sysutcdatetime())");

            entity.HasOne(d => d.Account).WithMany(p => p.Statements)
                .HasForeignKey(d => d.AccountId)
                .HasConstraintName("FK_Statement_Account");
        });

        modelBuilder.Entity<Tag>(entity =>
        {
            entity.ToTable("Tag");

            entity.HasIndex(e => new { e.UserId, e.Name }, "UQ_Tag_NamePerUser").IsUnique();

            entity.Property(e => e.Name).HasMaxLength(50);

            entity.HasOne(d => d.User).WithMany(p => p.Tags)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK_Tag_User");
        });

        modelBuilder.Entity<Transaction>(entity =>
        {
            entity.ToTable("Transaction");

            entity.HasIndex(e => new { e.AccountId, e.OccurredAt }, "IX_Txn_AccountDate");

            entity.HasIndex(e => new { e.CategoryId, e.OccurredAt }, "IX_Txn_CategoryDate").HasFilter("([CategoryId] IS NOT NULL)");

            entity.HasIndex(e => new { e.UserId, e.OccurredAt }, "IX_Txn_UserDate");

            entity.HasIndex(e => new { e.TransferGroupId, e.AccountId }, "UX_Txn_TransferPair")
                .IsUnique()
                .HasFilter("([TransferGroupId] IS NOT NULL)");

            entity.Property(e => e.Amount).HasColumnType("decimal(19, 4)");
            entity.Property(e => e.BookedAtUtc)
                .HasPrecision(3)
                .HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.ExternalRef)
                .HasMaxLength(80)
                .IsUnicode(false);
            entity.Property(e => e.Memo).HasMaxLength(300);
            entity.Property(e => e.Type)
                .HasMaxLength(10)
                .IsUnicode(false);

            entity.HasOne(d => d.Account).WithMany(p => p.Transactions)
                .HasForeignKey(d => d.AccountId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Transaction_Account");

            entity.HasOne(d => d.Category).WithMany(p => p.Transactions)
                .HasForeignKey(d => d.CategoryId)
                .HasConstraintName("FK_Transaction_Category");

            entity.HasOne(d => d.Merchant).WithMany(p => p.Transactions)
                .HasForeignKey(d => d.MerchantId)
                .HasConstraintName("FK_Transaction_Merchant");

            entity.HasOne(d => d.User).WithMany(p => p.Transactions)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK_Transaction_User");
        });

        modelBuilder.Entity<TransactionSplit>(entity =>
        {
            entity.HasKey(e => e.SplitId);

            entity.ToTable("TransactionSplit", tb => tb.HasTrigger("tr_Split_TotalMatchesTxn"));

            entity.HasIndex(e => e.TransactionId, "IX_Split_Txn");

            entity.Property(e => e.Amount).HasColumnType("decimal(19, 4)");

            entity.HasOne(d => d.Category).WithMany(p => p.TransactionSplits)
                .HasForeignKey(d => d.CategoryId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Split_Category");

            entity.HasOne(d => d.Transaction).WithMany(p => p.TransactionSplits)
                .HasForeignKey(d => d.TransactionId)
                .HasConstraintName("FK_Split_Transaction");
        });

        modelBuilder.Entity<TransactionTag>(entity =>
        {
            entity.ToTable("TransactionTag", tb => tb.HasTrigger("tr_TTag_UserConsistency"));

            entity.HasIndex(e => e.TagId, "IX_TTag_TagId");

            entity.HasIndex(e => e.TransactionId, "IX_TTag_TransactionId");

            entity.HasIndex(e => e.UserId, "IX_TTag_UserId");

            entity.HasIndex(e => new { e.TransactionId, e.TagId }, "UX_TTag_Txn_Tag").IsUnique();

            entity.HasOne(d => d.Tag).WithMany(p => p.TransactionTags)
                .HasForeignKey(d => d.TagId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TTag_Tag");

            entity.HasOne(d => d.Transaction).WithMany(p => p.TransactionTags)
                .HasForeignKey(d => d.TransactionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TTag_Transaction");

            entity.HasOne(d => d.User).WithMany(p => p.TransactionTags)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK_TTag_User");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("User");

            entity.HasIndex(e => e.Email, "UQ_User_Email").IsUnique();

            entity.Property(e => e.CreatedAtUtc)
                .HasPrecision(3)
                .HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.DisplayName).HasMaxLength(100);
            entity.Property(e => e.Email)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.PasswordHash).HasMaxLength(256);
        });

        modelBuilder.Entity<UserPreference>(entity =>
        {
            entity.HasKey(e => e.UserId);

            entity.ToTable("UserPreference");

            entity.HasIndex(e => e.BaseCurrencyCode, "IX_UserPref_Currency");

            entity.Property(e => e.UserId).ValueGeneratedNever();
            entity.Property(e => e.BaseCurrencyCode)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.CreatedAtUtc)
                .HasPrecision(3)
                .HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.Theme)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.TimeZone).HasMaxLength(100);
            entity.Property(e => e.UpdatedAtUtc)
                .HasPrecision(3)
                .HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.WeekStart)
                .HasMaxLength(3)
                .IsUnicode(false);

            entity.HasOne(d => d.BaseCurrencyCodeNavigation).WithMany(p => p.UserPreferences)
                .HasForeignKey(d => d.BaseCurrencyCode)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_UserPref_Currency");

            entity.HasOne(d => d.DefaultAccount).WithMany(p => p.UserPreferences)
                .HasForeignKey(d => d.DefaultAccountId)
                .HasConstraintName("FK_UserPref_Account");

            entity.HasOne(d => d.User).WithOne(p => p.UserPreference)
                .HasForeignKey<UserPreference>(d => d.UserId)
                .HasConstraintName("FK_UserPref_User");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
