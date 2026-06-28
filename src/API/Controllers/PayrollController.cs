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
public class PayrollController(AppDbContext db, ExcelService excel) : ControllerBase
{
    private const decimal TaxFactor = 0.784m;

    [HttpGet]
    public async Task<PayrollReportDto> Get([FromQuery] DateOnly from, [FromQuery] DateOnly to)
    {
        var employees = await db.Employees
            .Include(e => e.Site)
            .Include(e => e.AttendanceLogs.Where(a => a.Date >= from && a.Date <= to && a.CheckOutTime != null))
            .OrderBy(e => e.FullName)
            .ToListAsync();

        var entries = employees.Select(CalcEntry).ToList();

        return new PayrollReportDto(from, to, entries,
            entries.Sum(x => x.Net),
            entries.Sum(x => x.Gross));
    }

    [HttpGet("export")]
    public async Task<IActionResult> Export([FromQuery] DateOnly from, [FromQuery] DateOnly to)
    {
        var report = await Get(from, to);
        var bytes = excel.GeneratePayrollExcel(report);
        return File(bytes,
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            $"payroll_{from:yyyy-MM-dd}_{to:yyyy-MM-dd}.xlsx");
    }

    private PayrollEntryDto CalcEntry(Employee e)
    {
        var totalHours = (decimal)e.AttendanceLogs
            .Where(a => a.CheckOutTime.HasValue)
            .Sum(a => (a.CheckOutTime!.Value - a.CheckInTime).TotalHours);

        decimal net, gross, rate;

        if (e.FixedSalary.HasValue && e.FixedSalary > 0)
        {
            rate = e.FixedSalary.Value;
            net = e.FixedSalary.Value;
            gross = net;
        }
        else
        {
            rate = e.HourlyRate ?? 0;
            net = Math.Round(rate * totalHours, 2);
            gross = e.EmploymentType == EmploymentType.IndividualEntrepreneur
                ? net
                : (net > 0 ? Math.Round(net / TaxFactor, 2) : 0);
        }

        return new PayrollEntryDto(
            e.Id, e.FullName, e.PersonalId, e.Iban, e.Position,
            e.Site.Name, e.EmploymentType,
            rate, Math.Round(totalHours, 2), net, gross);
    }
}
