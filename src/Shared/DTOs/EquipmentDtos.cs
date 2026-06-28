namespace ConstructionManager.Shared.DTOs;

public record EquipmentDto(
    int Id,
    string PlateNumber,
    string? Description,
    int ContractorId,
    string ContractorName,
    int SiteId,
    string SiteName,
    DateTime CreatedAt);

public record CreateEquipmentRequest(
    string PlateNumber,
    string? Description,
    int ContractorId,
    int SiteId);

public record UpdateEquipmentRequest(
    string PlateNumber,
    string? Description,
    int ContractorId,
    int SiteId);

public record EquipmentLogDto(
    int Id,
    int EquipmentId,
    string PlateNumber,
    string ContractorName,
    string SiteName,
    DateTime EntryTime,
    DateTime? ExitTime,
    string? EntryPhotoPath,
    string? ExitPhotoPath,
    double? OvertimeHours);

public record EquipmentEntryRequest(
    string ContractorCode,
    string PlateNumber,
    string? EntryPhotoBase64);

public record EquipmentExitRequest(
    string ContractorCode,
    string PlateNumber,
    string? ExitPhotoBase64);

public record EquipmentLogsFilter(
    int? SiteId,
    int? ContractorId,
    DateOnly? Date,
    DateOnly? From,
    DateOnly? To);
