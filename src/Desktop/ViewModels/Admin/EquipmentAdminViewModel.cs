using System.Linq;
using System.Threading.Tasks;
using System;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ConstructionManager.Desktop.Services;
using ConstructionManager.Shared.DTOs;

namespace ConstructionManager.Desktop.ViewModels.Admin;

public partial class EquipmentAdminViewModel(ApiClient api) : ViewModelBase
{
    [ObservableProperty] private ObservableCollection<EquipmentDto> _equipment = [];
    [ObservableProperty] private ObservableCollection<ContractorDto> _contractors = [];
    [ObservableProperty] private ObservableCollection<SiteDto> _sites = [];
    [ObservableProperty] private EquipmentDto? _selectedEquipment;
    [ObservableProperty] private bool _isBusy;
    [ObservableProperty] private string _statusMessage = "";
    [ObservableProperty] private bool _isEditing;

    [ObservableProperty] private string _editPlate = "";
    [ObservableProperty] private string _editDescription = "";
    [ObservableProperty] private ContractorDto? _editContractor;
    [ObservableProperty] private SiteDto? _editSite;

    public async Task LoadAsync()
    {
        IsBusy = true;
        var sites = await api.GetSitesAsync();
        Sites = new ObservableCollection<SiteDto>(sites ?? []);
        var contractors = await api.GetContractorsAsync();
        Contractors = new ObservableCollection<ContractorDto>(contractors ?? []);
        var data = await api.GetEquipmentAsync();
        Equipment = new ObservableCollection<EquipmentDto>(data ?? []);
        IsBusy = false;
    }

    [RelayCommand]
    private void StartNew()
    {
        SelectedEquipment = null;
        EditPlate = EditDescription = "";
        EditContractor = Contractors.FirstOrDefault();
        EditSite = Sites.FirstOrDefault();
        IsEditing = true;
    }

    [RelayCommand]
    private void StartEdit(EquipmentDto e)
    {
        SelectedEquipment = e;
        EditPlate = e.PlateNumber;
        EditDescription = e.Description ?? "";
        EditContractor = Contractors.FirstOrDefault(c => c.Id == e.ContractorId);
        EditSite = Sites.FirstOrDefault(s => s.Id == e.SiteId);
        IsEditing = true;
    }

    [RelayCommand]
    private async Task Save()
    {
        if (string.IsNullOrWhiteSpace(EditPlate) || EditContractor == null || EditSite == null)
        { StatusMessage = "áƒ¨áƒ”áƒáƒ•áƒ¡áƒ”áƒ— áƒ¡áƒáƒ•áƒáƒšáƒ“áƒ”áƒ‘áƒ£áƒšáƒ áƒ•áƒ”áƒšáƒ”áƒ‘áƒ˜"; return; }
        IsBusy = true;
        try
        {
            if (SelectedEquipment == null)
                await api.CreateEquipmentAsync(new CreateEquipmentRequest(EditPlate.ToUpper(), EditDescription, EditContractor.Id, EditSite.Id));
            else
                await api.UpdateEquipmentAsync(SelectedEquipment.Id, new UpdateEquipmentRequest(EditPlate.ToUpper(), EditDescription, EditContractor.Id, EditSite.Id));
            IsEditing = false;
            await LoadAsync();
            StatusMessage = "áƒ¨áƒ”áƒœáƒáƒ®áƒ£áƒšáƒ˜áƒ";
        }
        catch { StatusMessage = "áƒ¨áƒ”áƒªáƒ“áƒáƒ›áƒ"; }
        finally { IsBusy = false; }
    }

    [RelayCommand] private void Cancel() { IsEditing = false; }

    [RelayCommand]
    private async Task Delete(EquipmentDto e)
    {
        IsBusy = true;
        try { await api.DeleteEquipmentAsync(e.Id); await LoadAsync(); StatusMessage = "áƒ¬áƒáƒ˜áƒ¨áƒáƒšáƒ"; }
        catch { StatusMessage = "áƒ¨áƒ”áƒªáƒ“áƒáƒ›áƒ"; }
        finally { IsBusy = false; }
    }
}


