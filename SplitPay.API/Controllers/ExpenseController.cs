using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SplitPay.API.Data;
using SplitPay.Shared.Models;

namespace SplitPay.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ExpensesController : ControllerBase
{
    private readonly AppDbContext _db;
    public ExpensesController(AppDbContext db) => _db = db;

    [HttpGet("group/{groupId}")]
    public async Task<IActionResult> GetByGroup(int groupId) =>
        Ok(await _db.Expenses.Where(e => e.GroupId == groupId).ToListAsync());

    [HttpPost]
    public async Task<IActionResult> Add(Expense expense)
    {
        _db.Expenses.Add(expense);
        await _db.SaveChangesAsync();
        return Ok(expense);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var e = await _db.Expenses.FindAsync(id);
        if (e == null) return NotFound();
        _db.Expenses.Remove(e);
        await _db.SaveChangesAsync();
        return Ok();
    }
}