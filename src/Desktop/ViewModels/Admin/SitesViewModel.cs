using System.Linq;
using System.Threading.Tasks;
using System;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ConstructionManager.Desktop.Services;
using ConstructionManager.Shared.DTOs;

namespace ConstructionManager.Desktop.ViewModels.Admin;

public partial class SitesViewModel(ApiClient api) : ViewModelBase
{
    [ObservableProperty] private ObservableCollection<SiteDto> _sites = [];
    [ObservableProperty] private SiteDto? _selectedSite;
    [ObservableProperty] private string _editName = "";
    [ObservableProperty] private string _editAddress = "";
    [ObservableProperty] private bool _isBusy;
    [ObservableProperty] private string _statusMessage = "";
    [ObservableProperty] private bool _isEditing;

    public async Task LoadAsync()
    {
        IsBusy = true;
        try
        {
            var data = await api.GetSitesAsync();
            Sites = new ObservableCollection<SiteDto>(data ?? []);
        }
        catch (Exception ex) { StatusMessage = $"შეცდომა: {ex.Message}"; }
        finally { IsBusy = false; }
    }

    [RelayCommand]
    private void StartNew()
    {
        SelectedSite = null;
        EditName = "";
        EditAddress = "";
        IsEditing = true;
    }

    [RelayCommand]
    private void StartEdit(SiteDto site)
    {
        SelectedSite = site;
        EditName = site.Name;
        EditAddress = site.Address ?? "";
        IsEditing = true;
    }

    [RelayCommand]
    private async Task Save()
    {
        if (string.IsNullOrWhiteSpace(EditName)) { StatusMessage = "სახელი სავალდებულოა"; return; }
        IsBusy = true;
        try
        {
            if (SelectedSite == null)
                await api.CreateSiteAsync(new CreateSiteRequest(EditName, EditAddress));
            else
                await api.UpdateSiteAsync(SelectedSite.Id, new UpdateSiteRequest(EditName, EditAddress));
            IsEditing = false;
            await LoadAsync();
            StatusMessage = "შენახულია";
        }
        catch { StatusMessage = "შეცდომა"; }
        finally { IsBusy = false; }
    }

    [RelayCommand] private void Cancel() { IsEditing = false; }

    [RelayCommand]
    private async Task Delete(SiteDto site)
    {
        IsBusy = true;
        try { await api.DeleteSiteAsync(site.Id); await LoadAsync(); StatusMessage = "წაიშალა"; }
        catch { StatusMessage = "შეცდომა"; }
        finally { IsBusy = false; }
    }
}
