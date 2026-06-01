using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SplitPay.API.Data;
using SplitPay.Shared.Models;

namespace SplitPay.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GroupsController : ControllerBase
{
    private readonly AppDbContext _db;
    public GroupsController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetAll() =>
        Ok(await _db.Groups.ToListAsync());

    [HttpPost]
    public async Task<IActionResult> Create(Group group)
    {
        _db.Groups.Add(group);
        await _db.SaveChangesAsync();
        return Ok(group);
    }

    [HttpPost("join/{code}")]
    public async Task<IActionResult> Join(string code, [FromBody] int userId)
    {
        var group = await _db.Groups.FirstOrDefaultAsync(g => g.JoinCode == code);
        if (group == null) return NotFound("Invalid code");

        var member = new GroupMember { GroupId = group.Id, UserId = userId };
        _db.GroupMembers.Add(member);
        await _db.SaveChangesAsync();
        return Ok(group);
    }
}