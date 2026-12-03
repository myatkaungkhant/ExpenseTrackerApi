using ExpenseTrackerApi.Models;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTrackerApi.Data;

public class ExpenseDbContext : DbContext
{
    public ExpenseDbContext(
        DbContextOptions<ExpenseDbContext> options
    ) : base(options)
    {
    }

    public DbSet<Expenses> Expenses => Set<Expenses>();

// To prevent input amount negative by passing API Validation
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Expenses>()
        .ToTable(table =>
        {
            table.HasCheckConstraint(
                "CK_Expenses_Amount_Positive",
                "\"Amount\" > 0"
            );

            table.HasCheckConstraint(
                "CK_Expenses_Title_NotBlank",
                "length(trim(\"Title\")) > 0"
            );

            table.HasCheckConstraint(
                "CK_Expenses_Category_NotBlank",
                "length(trim(\"Category\")) > 0"
            );
        });
    }
}