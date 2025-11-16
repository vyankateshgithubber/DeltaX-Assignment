
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using DeltaX.FAQ.Data;
using DeltaX.FAQ.Models;
using Models = DeltaX.FAQ.Models;
using DeltaX.FAQ.Services;

namespace DeltaX.FAQ.Controllers;

[ApiController]
[Route("api/[controller]")]
public class FAQsController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly IAIService _ai;

    public FAQsController(AppDbContext db, IAIService ai)
    {
        _db = db;
        _ai = ai;
    }

    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] string? q, [FromQuery] int? categoryId)
    {
        IQueryable<Models.FAQ> query = _db.FAQs
            .Include(f => f.Category)
            .Include(f => f.CreatedBy)
            .Include(f => f.UpdatedBy)
            .Include(f => f.FAQTags).ThenInclude(ft => ft.Tag);
        if (!string.IsNullOrWhiteSpace(q)) query = query.Where(f => f.Question.Contains(q) || (f.Answer ?? "").Contains(q));
        if (categoryId.HasValue) query = query.Where(f => f.CategoryId == categoryId.Value);
        var list = await query.Take(100).ToListAsync();
        return Ok(list.Select(f => new FAQResponse(f)));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> Get(int id)
    {
        var item = await _db.FAQs
            .Include(f => f.Category)
            .Include(f => f.CreatedBy)
            .Include(f => f.UpdatedBy)
            .Include(f => f.FAQTags).ThenInclude(ft => ft.Tag)
            .FirstOrDefaultAsync(f => f.Id == id);
        if (item == null) return NotFound();
        return Ok(new FAQResponse(item));
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateFAQRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Question)) return BadRequest("Question is required");
        if (request.CategoryId <= 0) return BadRequest("Valid CategoryId is required");
        if (request.CreatedById <= 0) return BadRequest("Valid CreatedById is required");

        // Check if category exists
        var category = await _db.Categories.FindAsync(request.CategoryId);
        if (category == null) return BadRequest("Category not found");

        // Check if user exists
        var user = await _db.Users.FindAsync(request.CreatedById);
        if (user == null) return BadRequest("User not found");

        var faq = new Models.FAQ
        {
            Question = request.Question,
            Answer = request.Answer,
            CategoryId = request.CategoryId,
            CreatedById = request.CreatedById
        };

        _db.FAQs.Add(faq);
        await _db.SaveChangesAsync();
        
        // Attach tags if provided
        if (request.TagIds != null && request.TagIds.Length > 0)
        {
            foreach (var tagId in request.TagIds.Distinct())
            {
                var tag = await _db.Tags.FindAsync(tagId);
                if (tag == null) continue;
                _db.FAQTags.Add(new Models.FAQTag { FAQId = faq.Id, TagId = tagId });
            }
            await _db.SaveChangesAsync();
        }
        
        var result = await _db.FAQs
            .Include(f => f.Category)
            .Include(f => f.CreatedBy)
            .FirstOrDefaultAsync(f => f.Id == faq.Id);
        
        return CreatedAtAction(nameof(Get), new { id = faq.Id }, new FAQResponse(result!));
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateFAQRequest request)
    {
        var existing = await _db.FAQs.FindAsync(id);
        if (existing == null) return NotFound("FAQ not found");

        if (string.IsNullOrWhiteSpace(request.Question)) return BadRequest("Question is required");
        if (request.CategoryId <= 0) return BadRequest("Valid CategoryId is required");

        // Check if category exists
        var category = await _db.Categories.FindAsync(request.CategoryId);
        if (category == null) return BadRequest("Category not found");

        // Check if updated by user exists (if provided)
        if (request.UpdatedById.HasValue && request.UpdatedById > 0)
        {
            var user = await _db.Users.FindAsync(request.UpdatedById);
            if (user == null) return BadRequest("User not found");
            existing.UpdatedById = request.UpdatedById;
        }

        existing.Question = request.Question;
        existing.Answer = request.Answer;
        existing.CategoryId = request.CategoryId;
        
        await _db.SaveChangesAsync();
        
        var result = await _db.FAQs
            .Include(f => f.Category)
            .Include(f => f.CreatedBy)
            .Include(f => f.UpdatedBy)
            .FirstOrDefaultAsync(f => f.Id == id);
        
        return Ok(new FAQResponse(result!));
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var existing = await _db.FAQs.FindAsync(id);
        if (existing == null) return NotFound();
        _db.FAQs.Remove(existing);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpPost("suggest")]
    public async Task<IActionResult> Suggest([FromBody] SuggestRequest req, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(req.Question)) return BadRequest("Question is required");
        var draft = await _ai.GenerateDraftAsync(req.Question, ct);
        return Ok(draft);
    }

    public record SuggestRequest(string Question);

    // DTOs for FAQ operations
    public record CreateFAQRequest(
        string Question,
        string? Answer,
        int CategoryId,
        int CreatedById,
        int[]? TagIds = null
    );

    public record UpdateFAQRequest(
        string Question,
        string? Answer,
        int CategoryId,
        int? UpdatedById = null
    );

    public record FAQResponse(
        int Id,
        string Question,
        string? Answer,
        CategoryInfo Category,
        UserInfo CreatedBy,
        UserInfo? UpdatedBy,
        List<TagInfo> Tags
    )
    {
        public FAQResponse(Models.FAQ faq) : this(
            faq.Id,
            faq.Question,
            faq.Answer,
            new CategoryInfo(faq.Category!.Id, faq.Category!.Name),
            new UserInfo(faq.CreatedBy!.Id, faq.CreatedBy!.Name, faq.CreatedBy!.Email),
            faq.UpdatedBy != null ? new UserInfo(faq.UpdatedBy.Id, faq.UpdatedBy.Name, faq.UpdatedBy.Email) : null,
            faq.FAQTags?.Select(ft => new TagInfo(ft.Tag!.Id, ft.Tag!.Name)).ToList() ?? new()
        )
        {
        }
    }

    public record CategoryInfo(int Id, string Name);
    public record UserInfo(int Id, string Name, string Email);
    public record TagInfo(int Id, string Name);
}
