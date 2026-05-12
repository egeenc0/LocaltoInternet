using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LocalToInternetAPI.Data;
using LocalToInternetAPI.Models;

namespace LocalToInternetAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EntriesController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var entries = await db.Entries.OrderByDescending(e => e.SyncedAt).ToListAsync();
        return Ok(entries);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Entry entry)
    {
        entry.SyncedAt = DateTime.UtcNow;
        db.Entries.Add(entry);
        await db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetAll), new { id = entry.Id }, entry);
    }

    [HttpPost("bulk")]
    public async Task<IActionResult> BulkCreate([FromBody] List<Entry> entries)
    {
        foreach (var entry in entries)
            entry.SyncedAt = DateTime.UtcNow;

        db.Entries.AddRange(entries);
        await db.SaveChangesAsync();
        return Ok(new { synced = entries.Count });
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var entry = await db.Entries.FindAsync(id);
        if (entry is null) return NotFound();
        db.Entries.Remove(entry);
        await db.SaveChangesAsync();
        return NoContent();
    }
}
