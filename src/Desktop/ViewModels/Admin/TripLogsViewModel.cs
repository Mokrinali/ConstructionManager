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

public partial class TripLogsViewModel(ApiClient api) : ViewModelBase
{
    [ObservableProperty] private ObservableCollection<TripLogDto> _logs = [];
    [ObservableProperty] private ObservableCollection<SiteDto> _sites = [];
    [ObservableProperty] private ObservableCollection<ContractorDto> _contractors = [];
    [ObservableProperty] private ObservableCollection<WorkTypeDto> _workTypes = [];
    [ObservableProperty] private SiteDto? _filterSite;
    [ObservableProperty] private DateTime? _filterFrom = DateTime.Today.AddDays(-30);
    [ObservableProperty] private DateTime? _filterTo = DateTime.Today;
    [ObservableProperty] private bool _isBusy;
    [ObservableProperty] private string _statusMessage = "";
    [ObservableProperty] private bool _isAdding;
    [ObservableProperty] private string _addCode = "";
    [ObservableProperty] private WorkTypeDto? _addWorkType;
    [ObservableProperty] private DateTime _addDate = DateTime.Today;
    [ObservableProperty] private string _addTripCount = "1";

    public async Task LoadAsync()
    {
        IsBusy = true;
        try
        {
            var sites = await api.GetSitesAsync();
            Sites = new ObservableCollection<SiteDto>(sites ?? []);
            var contractors = await api.GetContractorsAsync();
            Contractors = new ObservableCollection<ContractorDto>(contractors ?? []);
            var wt = await api.GetWorkTypesAsync();
            WorkTypes = new ObservableCollection<WorkTypeDto>(wt ?? []);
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
        var data = await api.GetTripLogsAsync(FilterSite?.Id, from, to);
        Logs = new ObservableCollection<TripLogDto>(data ?? []);
        StatusMessage = $"{Logs.Count} ჩანაწერი";
    }

    [RelayCommand] private void StartAdd() { IsAdding = true; AddCode = ""; AddWorkType = WorkTypes.FirstOrDefault(); AddTripCount = "1"; }
    [RelayCommand] private void CancelAdd() { IsAdding = false; }

    [RelayCommand]
    private async Task SaveAdd()
    {
        if (string.IsNullOrWhiteSpace(AddCode) || AddWorkType == null || !int.TryParse(AddTripCount, out var count))
        { StatusMessage = "შეავსეთ ველები"; return; }
        IsBusy = true;
        try
        {
            await api.CreateTripLogAsync(new CreateTripLogRequest(AddCode, AddWorkType.Id, DateOnly.FromDateTime(AddDate.Date), count));
            IsAdding = false;
            await RefreshCore();
            StatusMessage = "დამატებულია";
        }
        catch { StatusMessage = "შეცდომა"; }
        finally { IsBusy = false; }
    }

    [RelayCommand]
    private async Task Delete(TripLogDto log)
    {
        IsBusy = true;
        try { await api.DeleteTripLogAsync(log.Id); await RefreshCore(); StatusMessage = "წაიშალა"; }
        catch { StatusMessage = "შეცდომა"; }
        finally { IsBusy = false; }
    }

    [RelayCommand]
    private async Task ExportExcel()
    {
        IsBusy = true;
        try
        {
            var from = FilterFrom.HasValue ? DateOnly.FromDateTime(FilterFrom.Value.Date) : (DateOnly?)null;
            var to = FilterTo.HasValue ? DateOnly.FromDateTime(FilterTo.Value.Date) : (DateOnly?)null;
            var bytes = await api.ExportTripLogsAsync(FilterSite?.Id, from, to);
            if (bytes != null)
            {
                var path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), $"trips_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");
                await System.IO.File.WriteAllBytesAsync(path, bytes);
                StatusMessage = "Excel შენახულია სამუშაო მაგიდაზე";
            }
        }
        catch { StatusMessage = "Excel export ვერ მოხერხდა"; }
        finally { IsBusy = false; }
    }
}
