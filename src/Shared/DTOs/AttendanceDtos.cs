namespace ConstructionManager.Shared.DTOs;

public record AttendanceLogDto(
    int Id,
    int EmployeeId,
    string PersonalId,
    string FullName,
    string SiteName,
    DateTime CheckInTime,
    DateTime? CheckOutTime,
    double? WorkedHours,
    DateOnly Date);

public record CheckInOutRequest(string PersonalId);

public record CheckInOutResponse(string Message, bool IsCheckIn, string EmployeeName, DateTime Time);

public record AttendanceFilter(
    int? SiteId,
    int? EmployeeId,
    DateOnly? Date,
    DateOnly? From,
    DateOnly? To);
