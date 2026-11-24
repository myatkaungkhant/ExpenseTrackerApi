using ExpenseTrackerApi.Data;
using ExpenseTrackerApi.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddDbContext<ExpenseDbContext> (options => 
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
);

var app = builder.Build();

// Get all expenses
// app.MapGet("api/expenses",() =>
// {
//     return Results.Ok(expenses);
// });

// Get expenses by ID
app.MapGet("api/expenses/{id}",async(int id,ExpenseDbContext db) =>
{
    var expense = await db.Expenses.FirstOrDefaultAsync(e => e.Id == id);
    if (expense == null)
    {
        return Results.NotFound(
            new {error = "Expense not found"}
        );
    }
    return Results.Ok(expense);
});

// Filter expenses by category
app.MapGet("api/expenses",
            async (string? category,int page = 1, int pageSize = 10,
            string? sortBy = "Id",string? sortOrder = "asc",ExpenseDbContext db = null!) =>
{
    if (page < 1)
    {
        return Results.BadRequest(
            new {error = "Page must be at least 1."}
        );
    }

    if (pageSize <1 || pageSize > 100)
    {
        return Results.BadRequest(
            new {error = "PageSize must be between 1 and 100."}
        );
    }

    var sortField = (sortBy ?? "Id").Trim().ToLowerInvariant();
    var order = (sortOrder ?? "asc").Trim().ToLowerInvariant();

    if (sortField != "id" &&
        sortField != "title" &&
        sortField != "amount")
    {
        return Results.BadRequest(
            new {error = "SortBy must be id,title or amount."}
        );
    }

    if (order != "asc" && order != "desc")
    {
        return Results.BadRequest(
            new {error = "SortOrder must be asc or desc."}
        );
    }

    IQueryable<Expenses> query = db.Expenses.AsNoTracking();
    if (!string.IsNullOrWhiteSpace(category))
    {
        query = query.Where(
            e => EF.Functions.ILike(e.Category,category)
        );
    }

    var totalCount = await query.CountAsync();

    if (sortField == "amount")
    {
        query = order == "asc"
        ? query.OrderBy(e => e.Amount)
        : query.OrderByDescending(e => e.Amount);
    }
    else if (sortField == "title")
    {
        query = order == "asc"
        ? query.OrderBy(e => e.Title)
        : query.OrderByDescending(e => e.Title);
    }
    else if (sortField == "id")
    {
        query = order == "asc"
        ? query.OrderBy(e => e.Id)
        : query.OrderByDescending(e => e.Id);
    }

    var pageExpenses = await query
        .Skip((page - 1) * pageSize)
        .Take(pageSize)
        .ToListAsync();

    return Results.Ok(
        new
        {
            page,
            pageSize,
            totalCount,
            totalPages = (int)Math.Ceiling(
                totalCount / (double) pageSize
            ),
            sortBy = sortField,
            sortOrder = order,
            data = pageExpenses
        }
    );
});
// Post a new expense
app.MapPost("api/expenses", async(Expenses expense,ExpenseDbContext db) =>
{
    // Add Rules
    // Rule 1: Title should not be empty
    if (string.IsNullOrWhiteSpace(expense.Title))
    {
        return Results.BadRequest(
            new {error = "Title is required"}
        );
    }

    // Rule 2: Amount should not be empty
    if (expense.Amount == null)
    {
        return Results.BadRequest(
            new {error = "Amount is required"}
        );
    }

    // Rule 3: Amount must be greater than 0
    if (expense.Amount <= 0)
    {
        return Results.BadRequest(
            new {error = "Amount must be a positive number"}
        );
    }

    // Rule 4: Category should not be empty
    if (string.IsNullOrWhiteSpace(expense.Category))
    {
        return Results.BadRequest(
            new {error = "Category is required"}
        ); 
    }

    db.Expenses.Add(expense);

    await db.SaveChangesAsync();

    return Results.Created(
        $"api/expenses/{expense.Id}",expense
    );
});

// Delete an expense
app.MapDelete("api/expenses/{id}",async (int id,ExpenseDbContext db) =>
{
    var expense = await db.Expenses.FirstOrDefaultAsync(e => e.Id == id);

    if (expense == null)
    {
        return Results.NotFound(
            new {error = $"Expense with ID {id} not found"}
        );
    }

    db.Expenses.Remove(expense);

    await db.SaveChangesAsync();

    return Results.NoContent();
});

// Update an expense
app.MapPut("api/expenses/{id}",async (int id, Expenses updatedExpense,ExpenseDbContext db) =>
{
    var existExpense = await db.Expenses.FirstOrDefaultAsync(e => e.Id == id);

    if(existExpense == null)
    {
        return Results.NotFound(
            new {error = $"Expense with ID {id} is not found."}
        );
    }

    // Add Rules
    // Rule 1: Title should not be empty
    if (string.IsNullOrWhiteSpace(updatedExpense.Title))
    {
        return Results.BadRequest(
            new {error = "Title is required"}
        );
    }

    // Rule 2: Amount should not be empty
    if (updatedExpense.Amount == null)
    {
        return Results.BadRequest(
            new {error = "Amount is required"}
        );
    }

    // Rule 3: Amount must be greater than 0
    if (updatedExpense.Amount <= 0)
    {
        return Results.BadRequest(
            new {error = "Amount must be a positive number"}
        );
    }

    // Rule 4: Category should not be empty
    if (string.IsNullOrWhiteSpace(updatedExpense.Category))
    {
        return Results.BadRequest(
            new {error = "Category is required"}
        ); 
    }

    existExpense.Title = updatedExpense.Title;
    existExpense.Amount = updatedExpense.Amount;
    existExpense.Category = updatedExpense.Category;

    await db.SaveChangesAsync();

    return Results.Ok(existExpense);
});

app.Run();
