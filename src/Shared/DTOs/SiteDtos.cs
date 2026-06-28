namespace ConstructionManager.Shared.DTOs;

public record SiteDto(int Id, string Name, string? Address, DateTime CreatedAt);

public record CreateSiteRequest(string Name, string? Address);

public record UpdateSiteRequest(string Name, string? Address);
