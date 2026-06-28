using ConstructionManager.API.Data;
using ConstructionManager.API.Models;
using ConstructionManager.Shared.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ConstructionManager.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class SitesController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<List<SiteDto>> GetAll()
    {
        return await db.Sites
            .OrderBy(s => s.Name)
            .Select(s => new SiteDto(s.Id, s.Name, s.Address, s.CreatedAt))
            .ToListAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<SiteDto>> Get(int id)
    {
        var s = await db.Sites.FindAsync(id);
        if (s == null) return NotFound();
        return new SiteDto(s.Id, s.Name, s.Address, s.CreatedAt);
    }

    [HttpPost]
    public async Task<ActionResult<SiteDto>> Create(CreateSiteRequest req)
    {
        var site = new Site { Name = req.Name, Address = req.Address };
        db.Sites.Add(site);
        await db.SaveChangesAsync();
        return CreatedAtAction(nameof(Get), new { id = site.Id },
            new SiteDto(site.Id, site.Name, site.Address, site.CreatedAt));
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<SiteDto>> Update(int id, UpdateSiteRequest req)
    {
        var site = await db.Sites.FindAsync(id);
        if (site == null) return NotFound();
        site.Name = req.Name;
        site.Address = req.Address;
        await db.SaveChangesAsync();
        return new SiteDto(site.Id, site.Name, site.Address, site.CreatedAt);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var site = await db.Sites.FindAsync(id);
        if (site == null) return NotFound();
        db.Sites.Remove(site);
        await db.SaveChangesAsync();
        return NoContent();
    }
}
