using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DeltaX.FAQ.Data;
using DeltaX.FAQ.Models;

namespace DeltaX.FAQ.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TagsController : ControllerBase
{
    private readonly AppDbContext _db;
    public TagsController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> Get() => Ok(await _db.Tags.ToListAsync());

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateTagDto dto)
    {
        var tag = new Tag { Name = dto.Name };
        _db.Tags.Add(tag);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(Get), new { id = tag.Id }, tag);
    }
}