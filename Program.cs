using ExpenseTrackerApi.Data;
using ExpenseTrackerApi.Models;
using Microsoft.EntityFrameworkCore;
using ExpenseTrackerApi.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddDbContext<ExpenseDbContext> (options => 
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
);

builder.Services.AddScoped<ExpenseService>();
var app = builder.Build();

// Get all expenses
// app.MapGet("api/expenses",() =>
// {
//     return Results.Ok(expenses);
// });

// Get expenses by ID
app.MapGet("api/expenses/{id}",async(int id,ExpenseService expenseService) =>
{
    var expense = await expenseService.GetByIdAsync(id);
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
            async (
                ExpenseService expenseService,
                string? category,
                int page = 1,
                int pageSize = 10,
                string? sortBy = "id",
                string? sortOrder = "asc"
            ) =>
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

    var response = await expenseService.GetAllAsync(
        category,
        page,
        pageSize,
        sortBy,
        sortOrder
    );

    return Results.Ok(response);
});

// Post a new expense
app.MapPost("api/expenses", async(Expenses expense,ExpenseService expenseService) =>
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

    var createdExpense = await expenseService.CreateAsync(expense);

    return Results.Created(
        $"api/expenses/{createdExpense.Id}",createdExpense
    );
});

// Delete an expense
app.MapDelete("api/expenses/{id}",async (int id,ExpenseService expenseService) =>
{
    var result = await expenseService.DeleteAsync(id);

    if (!result)
    {
        return Results.NotFound(
            new {error = $"Expense with ID {id} not found"}
        );
    }

    return Results.NoContent();
});

// Update an expense
app.MapPut("api/expenses/{id}",async (int id, Expenses updatedExpense,ExpenseService expenseService) =>
{
    var existExpense = await expenseService.FindForUpdateAsync(id);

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

    var updatedExpenses = await expenseService.UpdateAsync(
        existExpense, 
        updatedExpense
        );

    return Results.Ok(updatedExpenses);
});

app.Run();
