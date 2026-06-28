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
public class EquipmentController(AppDbContext db, ExcelService excel, IWebHostEnvironment env) : ControllerBase
{
    private string PhotosDir => Path.Combine(env.ContentRootPath, "Photos");

    private static EquipmentLogDto ToLogDto(EquipmentLog log) => new(
        log.Id, log.EquipmentId, log.Equipment.PlateNumber,
        log.Equipment.Contractor.Name, log.Equipment.Site.Name,
        log.EntryTime, log.ExitTime, log.EntryPhotoPath, log.ExitPhotoPath, log.OvertimeHours);

    [HttpGet]
    [Authorize]
    public async Task<List<EquipmentDto>> GetAll([FromQuery] int? siteId, [FromQuery] int? contractorId)
    {
        var query = db.Equipment.Include(e => e.Contractor).Include(e => e.Site).AsQueryable();
        if (siteId.HasValue) query = query.Where(e => e.SiteId == siteId.Value);
        if (contractorId.HasValue) query = query.Where(e => e.ContractorId == contractorId.Value);
        return await query.OrderBy(e => e.PlateNumber)
            .Select(e => new EquipmentDto(e.Id, e.PlateNumber, e.Description, e.ContractorId,
                e.Contractor.Name, e.SiteId, e.Site.Name, e.CreatedAt))
            .ToListAsync();
    }

    [HttpPost]
    [Authorize]
    public async Task<ActionResult<EquipmentDto>> Create(CreateEquipmentRequest req)
    {
        if (await db.Equipment.AnyAsync(e => e.PlateNumber == req.PlateNumber))
            return Conflict(new ErrorResponse("ამ ნომრის ტექნიკა უკვე არსებობს"));

        var eq = new Equipment
        {
            PlateNumber = req.PlateNumber,
            Description = req.Description,
            ContractorId = req.ContractorId,
            SiteId = req.SiteId
        };
        db.Equipment.Add(eq);
        await db.SaveChangesAsync();
        await db.Entry(eq).Reference(e => e.Contractor).LoadAsync();
        await db.Entry(eq).Reference(e => e.Site).LoadAsync();
        return CreatedAtAction(nameof(GetAll), new EquipmentDto(eq.Id, eq.PlateNumber, eq.Description,
            eq.ContractorId, eq.Contractor.Name, eq.SiteId, eq.Site.Name, eq.CreatedAt));
    }

    [HttpPut("{id}")]
    [Authorize]
    public async Task<ActionResult<EquipmentDto>> Update(int id, UpdateEquipmentRequest req)
    {
        var eq = await db.Equipment.Include(e => e.Contractor).Include(e => e.Site).FirstOrDefaultAsync(e => e.Id == id);
        if (eq == null) return NotFound();
        eq.PlateNumber = req.PlateNumber;
        eq.Description = req.Description;
        eq.ContractorId = req.ContractorId;
        eq.SiteId = req.SiteId;
        await db.SaveChangesAsync();
        return new EquipmentDto(eq.Id, eq.PlateNumber, eq.Description, eq.ContractorId, eq.Contractor.Name, eq.SiteId, eq.Site.Name, eq.CreatedAt);
    }

    [HttpDelete("{id}")]
    [Authorize]
    public async Task<IActionResult> Delete(int id)
    {
        var eq = await db.Equipment.FindAsync(id);
        if (eq == null) return NotFound();
        db.Equipment.Remove(eq);
        await db.SaveChangesAsync();
        return NoContent();
    }

    // Kiosk endpoints (no auth required)
    [HttpPost("entry")]
    public async Task<ActionResult<EquipmentLogDto>> Entry(EquipmentEntryRequest req)
    {
        var contractor = await db.Contractors.FirstOrDefaultAsync(c => c.Code == req.ContractorCode);
        if (contractor == null) return NotFound(new ErrorResponse("კონტრაქტორი ვერ მოიძებნა"));

        var equipment = await db.Equipment
            .Include(e => e.Contractor)
            .Include(e => e.Site)
            .FirstOrDefaultAsync(e => e.PlateNumber == req.PlateNumber && e.ContractorId == contractor.Id);
        if (equipment == null) return NotFound(new ErrorResponse("ტექნიკა ვერ მოიძებნა ამ კონტრაქტორისთვის"));

        var openLog = await db.EquipmentLogs
            .FirstOrDefaultAsync(l => l.EquipmentId == equipment.Id && l.ExitTime == null);
        if (openLog != null) return Conflict(new ErrorResponse("ტექნიკა უკვე შემოსულია"));

        string? photoPath = null;
        if (!string.IsNullOrEmpty(req.EntryPhotoBase64))
            photoPath = await SavePhoto(req.EntryPhotoBase64, "entry");

        var now = DateTime.UtcNow;
        var log = new EquipmentLog
        {
            EquipmentId = equipment.Id,
            EntryTime = now,
            EntryPhotoPath = photoPath
        };
        db.EquipmentLogs.Add(log);
        await db.SaveChangesAsync();
        log.Equipment = equipment;
        return Ok(ToLogDto(log));
    }

    [HttpPost("exit")]
    public async Task<ActionResult<EquipmentLogDto>> Exit(EquipmentExitRequest req)
    {
        var contractor = await db.Contractors.FirstOrDefaultAsync(c => c.Code == req.ContractorCode);
        if (contractor == null) return NotFound(new ErrorResponse("კონტრაქტორი ვერ მოიძებნა"));

        var equipment = await db.Equipment
            .Include(e => e.Contractor)
            .Include(e => e.Site)
            .FirstOrDefaultAsync(e => e.PlateNumber == req.PlateNumber && e.ContractorId == contractor.Id);
        if (equipment == null) return NotFound(new ErrorResponse("ტექნიკა ვერ მოიძებნა"));

        var openLog = await db.EquipmentLogs
            .FirstOrDefaultAsync(l => l.EquipmentId == equipment.Id && l.ExitTime == null);
        if (openLog == null) return BadRequest(new ErrorResponse("ტექნიკა შემოსული არ არის"));

        string? photoPath = null;
        if (!string.IsNullOrEmpty(req.ExitPhotoBase64))
            photoPath = await SavePhoto(req.ExitPhotoBase64, "exit");

        var now = DateTime.UtcNow;
        openLog.ExitTime = now;
        openLog.ExitPhotoPath = photoPath;

        // Overtime after 18:00 Tbilisi time
        var tbilisiZone = TimeZoneInfo.FindSystemTimeZoneById("Georgian Standard Time");
        var exitLocal = TimeZoneInfo.ConvertTimeFromUtc(now, tbilisiZone);
        if (exitLocal.Hour >= 18)
            openLog.OvertimeHours = (exitLocal - exitLocal.Date.AddHours(18)).TotalHours;

        await db.SaveChangesAsync();
        openLog.Equipment = equipment;
        return Ok(ToLogDto(openLog));
    }

    [HttpGet("logs")]
    [Authorize]
    public async Task<List<EquipmentLogDto>> GetLogs([FromQuery] int? siteId, [FromQuery] int? contractorId,
        [FromQuery] DateOnly? from, [FromQuery] DateOnly? to)
    {
        var query = db.EquipmentLogs
            .Include(l => l.Equipment).ThenInclude(e => e.Contractor)
            .Include(l => l.Equipment).ThenInclude(e => e.Site)
            .AsQueryable();

        if (siteId.HasValue) query = query.Where(l => l.Equipment.SiteId == siteId.Value);
        if (contractorId.HasValue) query = query.Where(l => l.Equipment.ContractorId == contractorId.Value);
        if (from.HasValue) query = query.Where(l => DateOnly.FromDateTime(l.EntryTime) >= from.Value);
        if (to.HasValue) query = query.Where(l => DateOnly.FromDateTime(l.EntryTime) <= to.Value);

        return await query.OrderByDescending(l => l.EntryTime).Select(l => ToLogDto(l)).ToListAsync();
    }

    [HttpGet("logs/export")]
    [Authorize]
    public async Task<IActionResult> ExportLogs([FromQuery] int? siteId, [FromQuery] DateOnly? from, [FromQuery] DateOnly? to)
    {
        var logs = await GetLogs(siteId, null, from, to);
        var bytes = excel.GenerateEquipmentLogsExcel(logs, "ტექნიკის ლოგები");
        return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "equipment_logs.xlsx");
    }

    private async Task<string> SavePhoto(string base64, string type)
    {
        var dir = Path.Combine(PhotosDir, type);
        Directory.CreateDirectory(dir);
        var fileName = $"{Guid.NewGuid()}.jpg";
        var path = Path.Combine(dir, fileName);
        var bytes = Convert.FromBase64String(base64.Contains(',') ? base64.Split(',')[1] : base64);
        await System.IO.File.WriteAllBytesAsync(path, bytes);
        return $"Photos/{type}/{fileName}";
    }
}
