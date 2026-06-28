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
public class EmployeesController(AppDbContext db) : ControllerBase
{
    private static EmployeeDto ToDto(Employee e) => new(
        e.Id, e.PersonalId, e.FullName, e.Position, e.EmploymentType,
        e.HourlyRate, e.FixedSalary, e.Iban, e.ContractNumber,
        e.SiteId, e.Site.Name, e.CreatedAt);

    [HttpGet]
    public async Task<List<EmployeeDto>> GetAll([FromQuery] int? siteId)
    {
        var query = db.Employees.Include(e => e.Site).AsQueryable();
        if (siteId.HasValue) query = query.Where(e => e.SiteId == siteId.Value);
        return await query.OrderBy(e => e.FullName).Select(e => ToDto(e)).ToListAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<EmployeeDto>> Get(int id)
    {
        var e = await db.Employees.Include(e => e.Site).FirstOrDefaultAsync(e => e.Id == id);
        if (e == null) return NotFound();
        return ToDto(e);
    }

    [HttpPost]
    public async Task<ActionResult<EmployeeDto>> Create(CreateEmployeeRequest req)
    {
        if (await db.Employees.AnyAsync(e => e.PersonalId == req.PersonalId))
            return Conflict(new ErrorResponse("ამ პირადი ნომრით თანამშრომელი უკვე არსებობს"));

        var emp = new Employee
        {
            PersonalId = req.PersonalId,
            FullName = req.FullName,
            Position = req.Position,
            EmploymentType = req.EmploymentType,
            HourlyRate = req.HourlyRate,
            FixedSalary = req.FixedSalary,
            Iban = req.Iban,
            ContractNumber = req.ContractNumber,
            SiteId = req.SiteId
        };
        db.Employees.Add(emp);
        await db.SaveChangesAsync();
        await db.Entry(emp).Reference(e => e.Site).LoadAsync();
        return CreatedAtAction(nameof(Get), new { id = emp.Id }, ToDto(emp));
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<EmployeeDto>> Update(int id, UpdateEmployeeRequest req)
    {
        var emp = await db.Employees.Include(e => e.Site).FirstOrDefaultAsync(e => e.Id == id);
        if (emp == null) return NotFound();
        emp.FullName = req.FullName;
        emp.Position = req.Position;
        emp.EmploymentType = req.EmploymentType;
        emp.HourlyRate = req.HourlyRate;
        emp.FixedSalary = req.FixedSalary;
        emp.Iban = req.Iban;
        emp.ContractNumber = req.ContractNumber;
        emp.SiteId = req.SiteId;
        await db.SaveChangesAsync();
        return ToDto(emp);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var emp = await db.Employees.FindAsync(id);
        if (emp == null) return NotFound();
        db.Employees.Remove(emp);
        await db.SaveChangesAsync();
        return NoContent();
    }
}
