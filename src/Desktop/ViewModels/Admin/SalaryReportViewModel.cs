using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ConstructionManager.Desktop.Services;
using ConstructionManager.Shared.DTOs;

namespace ConstructionManager.Desktop.ViewModels.Admin;

public class PayrollRow
{
    private readonly PayrollEntryDto _d;
    public PayrollRow(PayrollEntryDto d) => _d = d;
    public int EmployeeId => _d.EmployeeId;
    public string FullName => _d.FullName;
    public string PersonalId => _d.PersonalId;
    public string Iban => _d.Iban ?? "";
    public string Position => _d.Position ?? "";
    public string SiteName => _d.SiteName;
    public decimal Rate => _d.Rate;
    public decimal TotalHours => _d.TotalHours;
    public decimal Net => _d.Net;
    public decimal Gross => _d.Gross;
    public string TypeLabel => _d.EmploymentType switch
    {
        EmploymentType.Hourly => "ფიზ. პირი",
        EmploymentType.IndividualEntrepreneur => "ინდ. მეწარმე",
        EmploymentType.Fixed => "ფიქსირებული",
        _ => ""
    };
}

public partial class SalaryReportViewModel : ViewModelBase
{
    private readonly ApiClient _api;

    [ObservableProperty] private DateTimeOffset? _from = new DateTimeOffset(DateTime.Today.AddDays(-30));
    [ObservableProperty] private DateTimeOffset? _to = new DateTimeOffset(DateTime.Today);
    [ObservableProperty] private bool _isBusy;
    [ObservableProperty] private string _statusMessage = "";
    [ObservableProperty] private decimal _totalNet;
    [ObservableProperty] private decimal _totalGross;
    [ObservableProperty] private int _totalEmployees;

    public ObservableCollection<PayrollRow> Entries { get; } = [];

    public SalaryReportViewModel(ApiClient api)
    {
        _api = api;
        _ = LoadAsync();
    }

    [RelayCommand]
    private async Task Refresh() => await LoadAsync();

    private async Task LoadAsync()
    {
        if (From == null || To == null) return;
        IsBusy = true;
        StatusMessage = "";
        try
        {
            var from = DateOnly.FromDateTime(From.Value.DateTime);
            var to = DateOnly.FromDateTime(To.Value.DateTime);
            var report = await _api.GetPayrollAsync(from, to);
            Entries.Clear();
            if (report != null)
            {
                foreach (var e in report.Entries)
                    Entries.Add(new PayrollRow(e));
                TotalNet = report.TotalNet;
                TotalGross = report.TotalGross;
                TotalEmployees = report.Entries.Count;
            }
        }
        catch (Exception ex)
        {
            StatusMessage = $"შეცდომა: {ex.Message}";
        }
        finally { IsBusy = false; }
    }

    [RelayCommand]
    private async Task ExportExcel()
    {
        if (From == null || To == null) return;
        IsBusy = true;
        StatusMessage = "";
        try
        {
            var from = DateOnly.FromDateTime(From.Value.DateTime);
            var to = DateOnly.FromDateTime(To.Value.DateTime);
            var bytes = await _api.ExportPayrollAsync(from, to);
            if (bytes != null)
            {
                var path = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
                    $"payroll_{from:yyyy-MM-dd}_{to:yyyy-MM-dd}.xlsx");
                await File.WriteAllBytesAsync(path, bytes);
                StatusMessage = $"შენახულია სამუშაო მაგიდაზე";
            }
        }
        catch (Exception ex)
        {
            StatusMessage = $"შეცდომა: {ex.Message}";
        }
        finally { IsBusy = false; }
    }
}
