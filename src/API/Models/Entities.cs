using ConstructionManager.Shared.DTOs;

namespace ConstructionManager.API.Models;

public class User
{
    public int Id { get; set; }
    public string Username { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    public string Role { get; set; } = "admin";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class Site
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string? Address { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<Contractor> Contractors { get; set; } = [];
    public ICollection<Employee> Employees { get; set; } = [];
    public ICollection<WorkType> WorkTypes { get; set; } = [];
}

public class Contractor
{
    public int Id { get; set; }
    public string Code { get; set; } = "";
    public string Name { get; set; } = "";
    public ContractorType Type { get; set; }
    public ContractorMode Mode { get; set; }
    public decimal? DailyRate { get; set; }
    public int SiteId { get; set; }
    public Site Site { get; set; } = null!;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<Equipment> Equipment { get; set; } = [];
    public ICollection<TripLog> TripLogs { get; set; } = [];
}

public class Equipment
{
    public int Id { get; set; }
    public string PlateNumber { get; set; } = "";
    public string? Description { get; set; }
    public int ContractorId { get; set; }
    public Contractor Contractor { get; set; } = null!;
    public int SiteId { get; set; }
    public Site Site { get; set; } = null!;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<EquipmentLog> Logs { get; set; } = [];
}

public class EquipmentLog
{
    public int Id { get; set; }
    public int EquipmentId { get; set; }
    public Equipment Equipment { get; set; } = null!;
    public DateTime EntryTime { get; set; }
    public DateTime? ExitTime { get; set; }
    public string? EntryPhotoPath { get; set; }
    public string? ExitPhotoPath { get; set; }
    public double? OvertimeHours { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class WorkType
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public decimal PricePerTrip { get; set; }
    public int SiteId { get; set; }
    public Site Site { get; set; } = null!;

    public ICollection<TripLog> TripLogs { get; set; } = [];
}

public class TripLog
{
    public int Id { get; set; }
    public int ContractorId { get; set; }
    public Contractor Contractor { get; set; } = null!;
    public int WorkTypeId { get; set; }
    public WorkType WorkType { get; set; } = null!;
    public DateOnly Date { get; set; }
    public int TripCount { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class Employee
{
    public int Id { get; set; }
    public string PersonalId { get; set; } = "";
    public string FullName { get; set; } = "";
    public string? Position { get; set; }
    public EmploymentType EmploymentType { get; set; }
    public decimal? HourlyRate { get; set; }
    public decimal? FixedSalary { get; set; }
    public string? Iban { get; set; }
    public string? ContractNumber { get; set; }
    public int SiteId { get; set; }
    public Site Site { get; set; } = null!;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<AttendanceLog> AttendanceLogs { get; set; } = [];
}

public class AttendanceLog
{
    public int Id { get; set; }
    public int EmployeeId { get; set; }
    public Employee Employee { get; set; } = null!;
    public DateTime CheckInTime { get; set; }
    public DateTime? CheckOutTime { get; set; }
    public DateOnly Date { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
