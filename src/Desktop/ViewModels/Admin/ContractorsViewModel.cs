using System.Linq;
using System.Threading.Tasks;
using System;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ConstructionManager.Desktop.Services;
using ConstructionManager.Shared.DTOs;

namespace ConstructionManager.Desktop.ViewModels.Admin;

public partial class ContractorsViewModel(ApiClient api) : ViewModelBase
{
    [ObservableProperty] private ObservableCollection<ContractorDto> _contractors = [];
    [ObservableProperty] private ObservableCollection<SiteDto> _sites = [];
    [ObservableProperty] private ContractorDto? _selectedContractor;
    [ObservableProperty] private bool _isBusy;
    [ObservableProperty] private string _statusMessage = "";
    [ObservableProperty] private bool _isEditing;

    [ObservableProperty] private string _editCode = "";
    [ObservableProperty] private string _editName = "";
    [ObservableProperty] private ContractorType _editType = ContractorType.Individual;
    [ObservableProperty] private ContractorMode _editMode = ContractorMode.Daily;
    [ObservableProperty] private string _editDailyRate = "";
    [ObservableProperty] private SiteDto? _editSite;

    public ContractorType[] ContractorTypes { get; } = Enum.GetValues<ContractorType>();
    public ContractorMode[] ContractorModes { get; } = Enum.GetValues<ContractorMode>();

    public async Task LoadAsync()
    {
        IsBusy = true;
        try
        {
            var sites = await api.GetSitesAsync();
            Sites = new ObservableCollection<SiteDto>(sites ?? []);
            var data = await api.GetContractorsAsync();
            Contractors = new ObservableCollection<ContractorDto>(data ?? []);
        }
        catch (Exception ex) { StatusMessage = $"შეცდომა: {ex.Message}"; }
        finally { IsBusy = false; }
    }

    [RelayCommand]
    private void StartNew()
    {
        SelectedContractor = null;
        EditCode = EditName = EditDailyRate = "";
        EditType = ContractorType.Individual;
        EditMode = ContractorMode.Daily;
        EditSite = Sites.FirstOrDefault();
        IsEditing = true;
    }

    [RelayCommand]
    private void StartEdit(ContractorDto c)
    {
        SelectedContractor = c;
        EditCode = c.Code;
        EditName = c.Name;
        EditType = c.Type;
        EditMode = c.Mode;
        EditDailyRate = c.DailyRate?.ToString() ?? "";
        EditSite = Sites.FirstOrDefault(s => s.Id == c.SiteId);
        IsEditing = true;
    }

    [RelayCommand]
    private async Task Save()
    {
        if (string.IsNullOrWhiteSpace(EditName) || EditSite == null) { StatusMessage = "შეავსეთ სავალდებული ველები"; return; }
        decimal? rate = decimal.TryParse(EditDailyRate, out var r) ? r : null;
        IsBusy = true;
        try
        {
            if (SelectedContractor == null)
                await api.CreateContractorAsync(new CreateContractorRequest(EditCode, EditName, EditType, EditMode, rate, EditSite.Id));
            else
                await api.UpdateContractorAsync(SelectedContractor.Id, new UpdateContractorRequest(EditName, EditType, EditMode, rate, EditSite.Id));
            IsEditing = false;
            await LoadAsync();
            StatusMessage = "შენახულია";
        }
        catch { StatusMessage = "შეცდომა"; }
        finally { IsBusy = false; }
    }

    [RelayCommand] private void Cancel() { IsEditing = false; }

    [RelayCommand]
    private async Task Delete(ContractorDto c)
    {
        IsBusy = true;
        try { await api.DeleteContractorAsync(c.Id); await LoadAsync(); StatusMessage = "წაიშალა"; }
        catch { StatusMessage = "შეცდომა"; }
        finally { IsBusy = false; }
    }
}
