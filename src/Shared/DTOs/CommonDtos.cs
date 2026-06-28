namespace ConstructionManager.Shared.DTOs;

public record PagedResult<T>(List<T> Items, int TotalCount, int Page, int PageSize);

public record ErrorResponse(string Message, string? Detail = null);
