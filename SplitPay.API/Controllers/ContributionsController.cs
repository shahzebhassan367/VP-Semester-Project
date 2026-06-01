using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SplitPay.API.Data;
using SplitPay.Shared.Models;

namespace SplitPay.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ContributionsController : ControllerBase
{
    private readonly AppDbContext _db;
    public ContributionsController(AppDbContext db) => _db = db;

    [HttpGet("expense/{expenseId}")]
    public async Task<IActionResult> GetByExpense(int expenseId) =>
        Ok(await _db.Contributions.Where(c => c.ExpenseId == expenseId).ToListAsync());

    [HttpPost]
    public async Task<IActionResult> Add(Contribution contribution)
    {
        _db.Contributions.Add(contribution);
        await _db.SaveChangesAsync();
        return Ok(contribution);
    }
}