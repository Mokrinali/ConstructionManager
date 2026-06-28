namespace ConstructionManager.Shared.DTOs;

public enum ContractorType { Individual, Company }
public enum ContractorMode { Daily, Trip }

public record ContractorDto(
    int Id,
    string Code,
    string Name,
    ContractorType Type,
    ContractorMode Mode,
    decimal? DailyRate,
    int SiteId,
    string SiteName,
    DateTime CreatedAt);

public record CreateContractorRequest(
    string Code,
    string Name,
    ContractorType Type,
    ContractorMode Mode,
    decimal? DailyRate,
    int SiteId);

public record UpdateContractorRequest(
    string Name,
    ContractorType Type,
    ContractorMode Mode,
    decimal? DailyRate,
    int SiteId);
