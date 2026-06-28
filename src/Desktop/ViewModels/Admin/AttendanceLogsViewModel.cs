using System.Linq;
using System.IO;
using System.Threading.Tasks;
using System;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ConstructionManager.Desktop.Services;
using ConstructionManager.Shared.DTOs;

namespace ConstructionManager.Desktop.ViewModels.Admin;

public partial class AttendanceLogsViewModel(ApiClient api) : ViewModelBase
{
    [ObservableProperty] private ObservableCollection<AttendanceLogDto> _logs = [];
    [ObservableProperty] private ObservableCollection<SiteDto> _sites = [];
    [ObservableProperty] private SiteDto? _filterSite;
    [ObservableProperty] private DateTime? _filterFrom = DateTime.Today.AddDays(-30);
    [ObservableProperty] private DateTime? _filterTo = DateTime.Today;
    [ObservableProperty] private bool _isBusy;
    [ObservableProperty] private string _statusMessage = "";

    public async Task LoadAsync()
    {
        IsBusy = true;
        try
        {
            var sites = await api.GetSitesAsync();
            Sites = new ObservableCollection<SiteDto>(sites ?? []);
            await RefreshCore();
        }
        catch (Exception ex) { StatusMessage = $"შეცდომა: {ex.Message}"; }
        finally { IsBusy = false; }
    }

    [RelayCommand]
    private async Task Refresh()
    {
        IsBusy = true;
        try { await RefreshCore(); }
        catch (Exception ex) { StatusMessage = $"შეცდომა: {ex.Message}"; }
        finally { IsBusy = false; }
    }

    private async Task RefreshCore()
    {
        var from = FilterFrom.HasValue ? DateOnly.FromDateTime(FilterFrom.Value.Date) : (DateOnly?)null;
        var to = FilterTo.HasValue ? DateOnly.FromDateTime(FilterTo.Value.Date) : (DateOnly?)null;
        var data = await api.GetAttendanceLogsAsync(FilterSite?.Id, from, to);
        Logs = new ObservableCollection<AttendanceLogDto>(data ?? []);
        StatusMessage = $"{Logs.Count} ჩანაწერი";
    }

    [RelayCommand]
    private async Task ExportExcel()
    {
        IsBusy = true;
        try
        {
            var from = FilterFrom.HasValue ? DateOnly.FromDateTime(FilterFrom.Value.Date) : (DateOnly?)null;
            var to = FilterTo.HasValue ? DateOnly.FromDateTime(FilterTo.Value.Date) : (DateOnly?)null;
            var bytes = await api.ExportAttendanceAsync(FilterSite?.Id, from, to);
            if (bytes != null)
            {
                var path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), $"attendance_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");
                await System.IO.File.WriteAllBytesAsync(path, bytes);
                StatusMessage = "Excel შენახულია სამუშაო მაგიდაზე";
            }
        }
        catch { StatusMessage = "Excel export ვერ მოხერხდა"; }
        finally { IsBusy = false; }
    }
}
