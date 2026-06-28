namespace ConstructionManager.Shared.DTOs;

public enum EmploymentType { Hourly, Fixed }

public record EmployeeDto(
    int Id,
    string PersonalId,
    string FullName,
    string? Position,
    EmploymentType EmploymentType,
    decimal? HourlyRate,
    decimal? FixedSalary,
    string? Iban,
    string? ContractNumber,
    int SiteId,
    string SiteName,
    DateTime CreatedAt);

public record CreateEmployeeRequest(
    string PersonalId,
    string FullName,
    string? Position,
    EmploymentType EmploymentType,
    decimal? HourlyRate,
    decimal? FixedSalary,
    string? Iban,
    string? ContractNumber,
    int SiteId);

public record UpdateEmployeeRequest(
    string FullName,
    string? Position,
    EmploymentType EmploymentType,
    decimal? HourlyRate,
    decimal? FixedSalary,
    string? Iban,
    string? ContractNumber,
    int SiteId);
