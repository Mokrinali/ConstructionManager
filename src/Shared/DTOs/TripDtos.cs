namespace ConstructionManager.Shared.DTOs;

public record WorkTypeDto(int Id, string Name, decimal PricePerTrip, int SiteId, string SiteName);

public record CreateWorkTypeRequest(string Name, decimal PricePerTrip, int SiteId);

public record UpdateWorkTypeRequest(string Name, decimal PricePerTrip, int SiteId);

public record TripLogDto(
    int Id,
    int ContractorId,
    string ContractorName,
    int WorkTypeId,
    string WorkTypeName,
    DateOnly Date,
    int TripCount,
    decimal TotalAmount,
    DateTime CreatedAt);

public record CreateTripLogRequest(
    string ContractorCode,
    int WorkTypeId,
    DateOnly Date,
    int TripCount);

public record TripLogsFilter(
    int? SiteId,
    int? ContractorId,
    DateOnly? From,
    DateOnly? To);
