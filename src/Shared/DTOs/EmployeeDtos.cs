namespace ConstructionManager.Shared.DTOs;

public enum EmploymentType { Hourly, Fixed, IndividualEntrepreneur }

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

public record SeedEmployeeRequest(
    string PersonalId,
    string FullName,
    string? Position,
    EmploymentType EmploymentType,
    decimal? HourlyRate,
    decimal? FixedSalary,
    string? Iban,
    string? ContractNumber,
    string SiteName);

public record PayrollEntryDto(
    int EmployeeId,
    string FullName,
    string PersonalId,
    string? Iban,
    string? Position,
    string SiteName,
    EmploymentType EmploymentType,
    decimal Rate,
    decimal TotalHours,
    decimal Net,
    decimal Gross);

public record PayrollReportDto(
    DateOnly From,
    DateOnly To,
    List<PayrollEntryDto> Entries,
    decimal TotalNet,
    decimal TotalGross);
