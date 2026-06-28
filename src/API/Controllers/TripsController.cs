using ConstructionManager.API.Data;
using ConstructionManager.API.Models;
using ConstructionManager.API.Services;
using ConstructionManager.Shared.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ConstructionManager.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TripsController(AppDbContext db, ExcelService excel) : ControllerBase
{
    [HttpGet("worktypes")]
    public async Task<List<WorkTypeDto>> GetWorkTypes([FromQuery] int? siteId)
    {
        var query = db.WorkTypes.Include(w => w.Site).AsQueryable();
        if (siteId.HasValue) query = query.Where(w => w.SiteId == siteId.Value);
        return await query.OrderBy(w => w.Name)
            .Select(w => new WorkTypeDto(w.Id, w.Name, w.PricePerTrip, w.SiteId, w.Site.Name))
            .ToListAsync();
    }

    [HttpPost("worktypes")]
    public async Task<ActionResult<WorkTypeDto>> CreateWorkType(CreateWorkTypeRequest req)
    {
        var wt = new WorkType { Name = req.Name, PricePerTrip = req.PricePerTrip, SiteId = req.SiteId };
        db.WorkTypes.Add(wt);
        await db.SaveChangesAsync();
        await db.Entry(wt).Reference(w => w.Site).LoadAsync();
        return Ok(new WorkTypeDto(wt.Id, wt.Name, wt.PricePerTrip, wt.SiteId, wt.Site.Name));
    }

    [HttpPut("worktypes/{id}")]
    public async Task<ActionResult<WorkTypeDto>> UpdateWorkType(int id, UpdateWorkTypeRequest req)
    {
        var wt = await db.WorkTypes.Include(w => w.Site).FirstOrDefaultAsync(w => w.Id == id);
        if (wt == null) return NotFound();
        wt.Name = req.Name;
        wt.PricePerTrip = req.PricePerTrip;
        wt.SiteId = req.SiteId;
        await db.SaveChangesAsync();
        return new WorkTypeDto(wt.Id, wt.Name, wt.PricePerTrip, wt.SiteId, wt.Site.Name);
    }

    [HttpDelete("worktypes/{id}")]
    public async Task<IActionResult> DeleteWorkType(int id)
    {
        var wt = await db.WorkTypes.FindAsync(id);
        if (wt == null) return NotFound();
        db.WorkTypes.Remove(wt);
        await db.SaveChangesAsync();
        return NoContent();
    }

    [HttpGet("logs")]
    public async Task<List<TripLogDto>> GetLogs([FromQuery] int? siteId, [FromQuery] int? contractorId,
        [FromQuery] DateOnly? from, [FromQuery] DateOnly? to)
    {
        var query = db.TripLogs
            .Include(t => t.Contractor)
            .Include(t => t.WorkType).ThenInclude(w => w.Site)
            .AsQueryable();

        if (siteId.HasValue) query = query.Where(t => t.WorkType.SiteId == siteId.Value);
        if (contractorId.HasValue) query = query.Where(t => t.ContractorId == contractorId.Value);
        if (from.HasValue) query = query.Where(t => t.Date >= from.Value);
        if (to.HasValue) query = query.Where(t => t.Date <= to.Value);

        return await query.OrderByDescending(t => t.Date)
            .Select(t => new TripLogDto(t.Id, t.ContractorId, t.Contractor.Name,
                t.WorkTypeId, t.WorkType.Name, t.Date, t.TripCount,
                t.TripCount * t.WorkType.PricePerTrip, t.CreatedAt))
            .ToListAsync();
    }

    [HttpPost("logs")]
    public async Task<ActionResult<TripLogDto>> CreateLog(CreateTripLogRequest req)
    {
        var contractor = await db.Contractors.FirstOrDefaultAsync(c => c.Code == req.ContractorCode);
        if (contractor == null) return NotFound(new ErrorResponse("კონტრაქტორი ვერ მოიძებნა"));

        var wt = await db.WorkTypes.FindAsync(req.WorkTypeId);
        if (wt == null) return NotFound(new ErrorResponse("სამუშაო ტიპი ვერ მოიძებნა"));

        var existing = await db.TripLogs.FirstOrDefaultAsync(t =>
            t.ContractorId == contractor.Id && t.WorkTypeId == req.WorkTypeId && t.Date == req.Date);

        if (existing != null)
        {
            existing.TripCount += req.TripCount;
            await db.SaveChangesAsync();
        }
        else
        {
            var log = new TripLog
            {
                ContractorId = contractor.Id,
                WorkTypeId = req.WorkTypeId,
                Date = req.Date,
                TripCount = req.TripCount
            };
            db.TripLogs.Add(log);
            await db.SaveChangesAsync();
        }

        var result = await GetLogs(null, contractor.Id, req.Date, req.Date);
        return Ok(result.First(t => t.WorkTypeId == req.WorkTypeId));
    }

    [HttpDelete("logs/{id}")]
    public async Task<IActionResult> DeleteLog(int id)
    {
        var log = await db.TripLogs.FindAsync(id);
        if (log == null) return NotFound();
        db.TripLogs.Remove(log);
        await db.SaveChangesAsync();
        return NoContent();
    }

    [HttpGet("logs/export")]
    public async Task<IActionResult> ExportLogs([FromQuery] int? siteId, [FromQuery] DateOnly? from, [FromQuery] DateOnly? to)
    {
        var logs = await GetLogs(siteId, null, from, to);
        var bytes = excel.GenerateTripLogsExcel(logs, "რეისების ლოგები");
        return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "trip_logs.xlsx");
    }
}
