using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace Dashboard_Razor.Pages;

public class IndexModel : PageModel
{
    public List<int> Month { get; set; } = new();
    public List<decimal> TotalSales { get; set; } = new();

    private readonly DbContext _context;

    public IndexModel(DbContext context)
    {
        _context = context;
    }

    public void OnGet()
    {
        var data = _context.Empty;
    }
}
