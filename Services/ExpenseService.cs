using ExpenseTrackerApi.Data;
using ExpenseTrackerApi.Models;
using ExpenseTrackerApi.DTOS;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTrackerApi.Services;

public class ExpenseService
{
    private readonly ExpenseDbContext _db;

    public ExpenseService(ExpenseDbContext db)
    {
        _db = db;
    }

    public async Task<Expenses?> GetByIdAsync(int id)
    {
        return await _db.Expenses
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.Id == id);
    }

    public async Task<PagedExpenseResponse> GetAllAsync(
        string? category,
        int page,
        int pageSize,
        string? sortBy,
        string? sortOrder
    )
    {
        IQueryable<Expenses> query = _db.Expenses.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(category))
        {
            query = query.Where(e => EF.Functions.ILike(e.Category, category));
        }

        var totalCount = await query.CountAsync();
        var ascending = sortOrder == "asc";

        query = sortBy switch
        {
            "amount" => ascending 
            ? query.OrderBy(e => e.Amount)
            : query.OrderByDescending(e => e.Amount),
            "title" => ascending
            ? query.OrderBy(e => e.Title)
            : query.OrderByDescending(e => e.Title),
            _ => ascending
            ? query.OrderBy(e => e.Id)
            : query.OrderByDescending(e => e.Id)
        };

        var pageExpenses = await query
        .Skip((page - 1) * pageSize)
        .Take(pageSize)
        .ToListAsync();

        return new PagedExpenseResponse
        {
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount,
            TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize),
            SortBy = sortBy ?? "id",
            SortOrder = sortOrder ?? "asc",
            Data = pageExpenses
        };
    }

    public async Task<Expenses> CreateAsync(Expenses expenses)
    {
        _db.Expenses.Add(expenses);
        await _db.SaveChangesAsync();
        return expenses;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var expense = await _db.Expenses.FirstOrDefaultAsync(e => e.Id == id);

        if (expense == null)
        {
            return false;
        }

        _db.Expenses.Remove(expense);
        await _db.SaveChangesAsync();

        return true;
    }

    public async Task<Expenses> UpdateAsync(
        Expenses existingExpense,
        Expenses updatedExpense)
    {
        existingExpense.Title = updatedExpense.Title;
        existingExpense.Amount = updatedExpense.Amount;
        existingExpense.Category = updatedExpense.Category;

        await _db.SaveChangesAsync();

        return existingExpense;
    }

    public async Task<Expenses?> FindForUpdateAsync(int id)
    {
        return await _db.Expenses.FirstOrDefaultAsync(e => e.Id == id);
    }
    
}