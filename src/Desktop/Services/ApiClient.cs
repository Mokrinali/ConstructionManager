using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using ConstructionManager.Shared.DTOs;

namespace ConstructionManager.Desktop.Services;

public class ApiClient
{
    private readonly HttpClient _http;
    private static readonly JsonSerializerOptions JsonOpts = new()
    {
        PropertyNameCaseInsensitive = true,
        Converters = { new System.Text.Json.Serialization.JsonStringEnumConverter() }
    };

    public string? Token { get; private set; }
    public string? Username { get; private set; }

    public ApiClient(string baseUrl = "http://localhost:5295")
    {
        _http = new HttpClient { BaseAddress = new Uri(baseUrl) };
    }

    public void SetBaseUrl(string url) => _http.BaseAddress = new Uri(url);

    private void SetAuth() =>
        _http.DefaultRequestHeaders.Authorization =
            Token != null ? new AuthenticationHeaderValue("Bearer", Token) : null;

    public async Task<(bool Success, string? Error)> LoginAsync(string username, string password)
    {
        var resp = await _http.PostAsJsonAsync("api/auth/login", new LoginRequest(username, password));
        if (!resp.IsSuccessStatusCode)
        {
            var err = await resp.Content.ReadFromJsonAsync<ErrorResponse>(JsonOpts);
            return (false, err?.Message ?? "შეცდომა");
        }
        var result = await resp.Content.ReadFromJsonAsync<LoginResponse>(JsonOpts);
        Token = result!.Token;
        Username = result.Username;
        SetAuth();
        return (true, null);
    }

    public void Logout()
    {
        Token = null;
        Username = null;
        _http.DefaultRequestHeaders.Authorization = null;
    }

    public bool IsLoggedIn => Token != null;

    // Sites
    public Task<List<SiteDto>?> GetSitesAsync() =>
        _http.GetFromJsonAsync<List<SiteDto>>("api/sites", JsonOpts);

    public Task<HttpResponseMessage> CreateSiteAsync(CreateSiteRequest req) =>
        _http.PostAsJsonAsync("api/sites", req);

    public Task<HttpResponseMessage> UpdateSiteAsync(int id, UpdateSiteRequest req) =>
        _http.PutAsJsonAsync($"api/sites/{id}", req);

    public Task<HttpResponseMessage> DeleteSiteAsync(int id) =>
        _http.DeleteAsync($"api/sites/{id}");

    // Contractors
    public Task<List<ContractorDto>?> GetContractorsAsync(int? siteId = null) =>
        _http.GetFromJsonAsync<List<ContractorDto>>(
            siteId.HasValue ? $"api/contractors?siteId={siteId}" : "api/contractors", JsonOpts);

    public Task<HttpResponseMessage> CreateContractorAsync(CreateContractorRequest req) =>
        _http.PostAsJsonAsync("api/contractors", req);

    public Task<HttpResponseMessage> UpdateContractorAsync(int id, UpdateContractorRequest req) =>
        _http.PutAsJsonAsync($"api/contractors/{id}", req);

    public Task<HttpResponseMessage> DeleteContractorAsync(int id) =>
        _http.DeleteAsync($"api/contractors/{id}");

    // Equipment
    public Task<List<EquipmentDto>?> GetEquipmentAsync(int? siteId = null) =>
        _http.GetFromJsonAsync<List<EquipmentDto>>(
            siteId.HasValue ? $"api/equipment?siteId={siteId}" : "api/equipment", JsonOpts);

    public Task<HttpResponseMessage> CreateEquipmentAsync(CreateEquipmentRequest req) =>
        _http.PostAsJsonAsync("api/equipment", req);

    public Task<HttpResponseMessage> UpdateEquipmentAsync(int id, UpdateEquipmentRequest req) =>
        _http.PutAsJsonAsync($"api/equipment/{id}", req);

    public Task<HttpResponseMessage> DeleteEquipmentAsync(int id) =>
        _http.DeleteAsync($"api/equipment/{id}");

    // Equipment kiosk (no auth)
    public async Task<(EquipmentLogDto? Log, string? Error)> EquipmentEntryAsync(EquipmentEntryRequest req)
    {
        var savedAuth = _http.DefaultRequestHeaders.Authorization;
        _http.DefaultRequestHeaders.Authorization = null;
        var resp = await _http.PostAsJsonAsync("api/equipment/entry", req);
        _http.DefaultRequestHeaders.Authorization = savedAuth;
        if (!resp.IsSuccessStatusCode)
        {
            var err = await resp.Content.ReadFromJsonAsync<ErrorResponse>(JsonOpts);
            return (null, err?.Message ?? "შეცდომა");
        }
        return (await resp.Content.ReadFromJsonAsync<EquipmentLogDto>(JsonOpts), null);
    }

    public async Task<(EquipmentLogDto? Log, string? Error)> EquipmentExitAsync(EquipmentExitRequest req)
    {
        var savedAuth = _http.DefaultRequestHeaders.Authorization;
        _http.DefaultRequestHeaders.Authorization = null;
        var resp = await _http.PostAsJsonAsync("api/equipment/exit", req);
        _http.DefaultRequestHeaders.Authorization = savedAuth;
        if (!resp.IsSuccessStatusCode)
        {
            var err = await resp.Content.ReadFromJsonAsync<ErrorResponse>(JsonOpts);
            return (null, err?.Message ?? "შეცდომა");
        }
        return (await resp.Content.ReadFromJsonAsync<EquipmentLogDto>(JsonOpts), null);
    }

    public Task<List<EquipmentLogDto>?> GetEquipmentLogsAsync(int? siteId = null, DateOnly? from = null, DateOnly? to = null)
    {
        var q = $"api/equipment/logs?";
        if (siteId.HasValue) q += $"siteId={siteId}&";
        if (from.HasValue) q += $"from={from}&";
        if (to.HasValue) q += $"to={to}&";
        return _http.GetFromJsonAsync<List<EquipmentLogDto>>(q, JsonOpts);
    }

    public async Task<byte[]?> ExportEquipmentLogsAsync(int? siteId, DateOnly? from, DateOnly? to)
    {
        var q = $"api/equipment/logs/export?";
        if (siteId.HasValue) q += $"siteId={siteId}&";
        if (from.HasValue) q += $"from={from}&";
        if (to.HasValue) q += $"to={to}&";
        var resp = await _http.GetAsync(q);
        return resp.IsSuccessStatusCode ? await resp.Content.ReadAsByteArrayAsync() : null;
    }

    // Work Types
    public Task<List<WorkTypeDto>?> GetWorkTypesAsync(int? siteId = null) =>
        _http.GetFromJsonAsync<List<WorkTypeDto>>(
            siteId.HasValue ? $"api/trips/worktypes?siteId={siteId}" : "api/trips/worktypes", JsonOpts);

    public Task<HttpResponseMessage> CreateWorkTypeAsync(CreateWorkTypeRequest req) =>
        _http.PostAsJsonAsync("api/trips/worktypes", req);

    public Task<HttpResponseMessage> DeleteWorkTypeAsync(int id) =>
        _http.DeleteAsync($"api/trips/worktypes/{id}");

    // Trip Logs
    public Task<List<TripLogDto>?> GetTripLogsAsync(int? siteId = null, DateOnly? from = null, DateOnly? to = null)
    {
        var q = $"api/trips/logs?";
        if (siteId.HasValue) q += $"siteId={siteId}&";
        if (from.HasValue) q += $"from={from}&";
        if (to.HasValue) q += $"to={to}&";
        return _http.GetFromJsonAsync<List<TripLogDto>>(q, JsonOpts);
    }

    public Task<HttpResponseMessage> CreateTripLogAsync(CreateTripLogRequest req) =>
        _http.PostAsJsonAsync("api/trips/logs", req);

    public Task<HttpResponseMessage> DeleteTripLogAsync(int id) =>
        _http.DeleteAsync($"api/trips/logs/{id}");

    public async Task<byte[]?> ExportTripLogsAsync(int? siteId, DateOnly? from, DateOnly? to)
    {
        var q = $"api/trips/logs/export?";
        if (siteId.HasValue) q += $"siteId={siteId}&";
        if (from.HasValue) q += $"from={from}&";
        if (to.HasValue) q += $"to={to}&";
        var resp = await _http.GetAsync(q);
        return resp.IsSuccessStatusCode ? await resp.Content.ReadAsByteArrayAsync() : null;
    }

    // Employees
    public Task<List<EmployeeDto>?> GetEmployeesAsync(int? siteId = null) =>
        _http.GetFromJsonAsync<List<EmployeeDto>>(
            siteId.HasValue ? $"api/employees?siteId={siteId}" : "api/employees", JsonOpts);

    public Task<HttpResponseMessage> CreateEmployeeAsync(CreateEmployeeRequest req) =>
        _http.PostAsJsonAsync("api/employees", req);

    public Task<HttpResponseMessage> UpdateEmployeeAsync(int id, UpdateEmployeeRequest req) =>
        _http.PutAsJsonAsync($"api/employees/{id}", req);

    public Task<HttpResponseMessage> DeleteEmployeeAsync(int id) =>
        _http.DeleteAsync($"api/employees/{id}");

    // Attendance kiosk (no auth)
    public async Task<(CheckInOutResponse? Result, string? Error)> CheckInOutAsync(string personalId)
    {
        var savedAuth = _http.DefaultRequestHeaders.Authorization;
        _http.DefaultRequestHeaders.Authorization = null;
        var resp = await _http.PostAsJsonAsync("api/attendance/checkinout", new CheckInOutRequest(personalId));
        _http.DefaultRequestHeaders.Authorization = savedAuth;
        if (!resp.IsSuccessStatusCode)
        {
            var err = await resp.Content.ReadFromJsonAsync<ErrorResponse>(JsonOpts);
            return (null, err?.Message ?? "შეცდომა");
        }
        return (await resp.Content.ReadFromJsonAsync<CheckInOutResponse>(JsonOpts), null);
    }

    public Task<List<AttendanceLogDto>?> GetAttendanceLogsAsync(int? siteId = null, DateOnly? from = null, DateOnly? to = null)
    {
        var q = $"api/attendance?";
        if (siteId.HasValue) q += $"siteId={siteId}&";
        if (from.HasValue) q += $"from={from}&";
        if (to.HasValue) q += $"to={to}&";
        return _http.GetFromJsonAsync<List<AttendanceLogDto>>(q, JsonOpts);
    }

    public async Task<byte[]?> ExportAttendanceAsync(int? siteId, DateOnly? from, DateOnly? to)
    {
        var q = $"api/attendance/export?";
        if (siteId.HasValue) q += $"siteId={siteId}&";
        if (from.HasValue) q += $"from={from}&";
        if (to.HasValue) q += $"to={to}&";
        var resp = await _http.GetAsync(q);
        return resp.IsSuccessStatusCode ? await resp.Content.ReadAsByteArrayAsync() : null;
    }

    // Payroll
    public Task<PayrollReportDto?> GetPayrollAsync(DateOnly from, DateOnly to) =>
        _http.GetFromJsonAsync<PayrollReportDto>($"api/payroll?from={from}&to={to}", JsonOpts);

    public async Task<byte[]?> ExportPayrollAsync(DateOnly from, DateOnly to)
    {
        var resp = await _http.GetAsync($"api/payroll/export?from={from}&to={to}");
        return resp.IsSuccessStatusCode ? await resp.Content.ReadAsByteArrayAsync() : null;
    }

    public Task<HttpResponseMessage> SeedEmployeesAsync(List<SeedEmployeeRequest> employees) =>
        _http.PostAsJsonAsync("api/employees/seed", employees, JsonOpts);
}
