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
public class ContractorsController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<List<ContractorDto>> GetAll([FromQuery] int? siteId)
    {
        var query = db.Contractors.Include(c => c.Site).AsQueryable();
        if (siteId.HasValue) query = query.Where(c => c.SiteId == siteId.Value);
        return await query.OrderBy(c => c.Name)
            .Select(c => new ContractorDto(c.Id, c.Code, c.Name, c.Type, c.Mode, c.DailyRate, c.SiteId, c.Site.Name, c.CreatedAt))
            .ToListAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ContractorDto>> Get(int id)
    {
        var c = await db.Contractors.Include(c => c.Site).FirstOrDefaultAsync(c => c.Id == id);
        if (c == null) return NotFound();
        return new ContractorDto(c.Id, c.Code, c.Name, c.Type, c.Mode, c.DailyRate, c.SiteId, c.Site.Name, c.CreatedAt);
    }

    [HttpPost]
    public async Task<ActionResult<ContractorDto>> Create(CreateContractorRequest req)
    {
        if (await db.Contractors.AnyAsync(c => c.Code == req.Code))
            return Conflict(new ErrorResponse("ამ კოდით კონტრაქტორი უკვე არსებობს"));

        var contractor = new Contractor
        {
            Code = req.Code,
            Name = req.Name,
            Type = req.Type,
            Mode = req.Mode,
            DailyRate = req.DailyRate,
            SiteId = req.SiteId
        };
        db.Contractors.Add(contractor);
        await db.SaveChangesAsync();
        await db.Entry(contractor).Reference(c => c.Site).LoadAsync();
        return CreatedAtAction(nameof(Get), new { id = contractor.Id },
            new ContractorDto(contractor.Id, contractor.Code, contractor.Name, contractor.Type,
                contractor.Mode, contractor.DailyRate, contractor.SiteId, contractor.Site.Name, contractor.CreatedAt));
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<ContractorDto>> Update(int id, UpdateContractorRequest req)
    {
        var c = await db.Contractors.Include(c => c.Site).FirstOrDefaultAsync(c => c.Id == id);
        if (c == null) return NotFound();
        c.Name = req.Name;
        c.Type = req.Type;
        c.Mode = req.Mode;
        c.DailyRate = req.DailyRate;
        c.SiteId = req.SiteId;
        await db.SaveChangesAsync();
        await db.Entry(c).Reference(c => c.Site).LoadAsync();
        return new ContractorDto(c.Id, c.Code, c.Name, c.Type, c.Mode, c.DailyRate, c.SiteId, c.Site.Name, c.CreatedAt);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var c = await db.Contractors.FindAsync(id);
        if (c == null) return NotFound();
        db.Contractors.Remove(c);
        await db.SaveChangesAsync();
        return NoContent();
    }
}
