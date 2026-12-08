
using ExpenseTrackerApi.Models;

namespace ExpenseTrackerApi.DTOS;
public class PagedExpenseResponse
{
    public int Page {get; set;}
    public int PageSize {get; set;}
    public int TotalCount {get; set;}
    public int TotalPages {get;set;}
    public string SortBy {get; set;} = "id";
    public string SortOrder {get;set;} = "asc";
    public List<Expenses> Data {get;set;} = new List<Expenses>();
}