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
public class AttendanceController(AppDbContext db, ExcelService excel) : ControllerBase
{
    private static AttendanceLogDto ToDto(AttendanceLog a) => new(
        a.Id, a.EmployeeId, a.Employee.PersonalId, a.Employee.FullName,
        a.Employee.Site.Name, a.CheckInTime, a.CheckOutTime,
        a.CheckOutTime.HasValue ? (a.CheckOutTime.Value - a.CheckInTime).TotalHours : null,
        a.Date);

    // Public kiosk endpoint
    [HttpPost("checkinout")]
    public async Task<ActionResult<CheckInOutResponse>> CheckInOut(CheckInOutRequest req)
    {
        var employee = await db.Employees
            .Include(e => e.Site)
            .FirstOrDefaultAsync(e => e.PersonalId == req.PersonalId);

        if (employee == null)
            return NotFound(new ErrorResponse("თანამშრომელი ვერ მოიძებნა"));

        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var existing = await db.AttendanceLogs
            .FirstOrDefaultAsync(a => a.EmployeeId == employee.Id && a.Date == today);

        if (existing == null)
        {
            var log = new AttendanceLog
            {
                EmployeeId = employee.Id,
                CheckInTime = DateTime.UtcNow,
                Date = today
            };
            db.AttendanceLogs.Add(log);
            await db.SaveChangesAsync();
            return Ok(new CheckInOutResponse("შემოსვლა დაფიქსირდა", true, employee.FullName, log.CheckInTime));
        }

        if (existing.CheckOutTime.HasValue)
            return Conflict(new ErrorResponse("დღეს უკვე გასულხართ"));

        existing.CheckOutTime = DateTime.UtcNow;
        await db.SaveChangesAsync();
        return Ok(new CheckInOutResponse("გასვლა დაფიქსირდა", false, employee.FullName, existing.CheckOutTime!.Value));
    }

    [HttpGet]
    [Authorize]
    public async Task<List<AttendanceLogDto>> GetLogs([FromQuery] int? siteId, [FromQuery] int? employeeId,
        [FromQuery] DateOnly? from, [FromQuery] DateOnly? to)
    {
        var query = db.AttendanceLogs
            .Include(a => a.Employee).ThenInclude(e => e.Site)
            .AsQueryable();

        if (siteId.HasValue) query = query.Where(a => a.Employee.SiteId == siteId.Value);
        if (employeeId.HasValue) query = query.Where(a => a.EmployeeId == employeeId.Value);
        if (from.HasValue) query = query.Where(a => a.Date >= from.Value);
        if (to.HasValue) query = query.Where(a => a.Date <= to.Value);

        return await query.OrderByDescending(a => a.Date).ThenByDescending(a => a.CheckInTime)
            .Select(a => ToDto(a)).ToListAsync();
    }

    [HttpDelete("{id}")]
    [Authorize]
    public async Task<IActionResult> Delete(int id)
    {
        var log = await db.AttendanceLogs.FindAsync(id);
        if (log == null) return NotFound();
        db.AttendanceLogs.Remove(log);
        await db.SaveChangesAsync();
        return NoContent();
    }

    [HttpGet("export")]
    [Authorize]
    public async Task<IActionResult> Export([FromQuery] int? siteId, [FromQuery] DateOnly? from, [FromQuery] DateOnly? to)
    {
        var logs = await GetLogs(siteId, null, from, to);
        var bytes = excel.GenerateAttendanceExcel(logs, "გამოცხადების ჟურნალი");
        return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "attendance.xlsx");
    }
}
