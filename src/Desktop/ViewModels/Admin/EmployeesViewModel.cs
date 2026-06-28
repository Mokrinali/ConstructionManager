using System.Linq;
using System.Threading.Tasks;
using System;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ConstructionManager.Desktop.Services;
using ConstructionManager.Shared.DTOs;

namespace ConstructionManager.Desktop.ViewModels.Admin;

public partial class EmployeesViewModel(ApiClient api) : ViewModelBase
{
    [ObservableProperty] private ObservableCollection<EmployeeDto> _employees = [];
    [ObservableProperty] private ObservableCollection<SiteDto> _sites = [];
    [ObservableProperty] private EmployeeDto? _selectedEmployee;
    [ObservableProperty] private bool _isBusy;
    [ObservableProperty] private string _statusMessage = "";
    [ObservableProperty] private bool _isEditing;

    [ObservableProperty] private string _editPersonalId = "";
    [ObservableProperty] private string _editFullName = "";
    [ObservableProperty] private string _editPosition = "";
    [ObservableProperty] private EmploymentType _editType = EmploymentType.Hourly;
    [ObservableProperty] private string _editHourlyRate = "";
    [ObservableProperty] private string _editFixedSalary = "";
    [ObservableProperty] private string _editIban = "";
    [ObservableProperty] private string _editContract = "";
    [ObservableProperty] private SiteDto? _editSite;

    public EmploymentType[] EmploymentTypes { get; } = Enum.GetValues<EmploymentType>();

    public async Task LoadAsync()
    {
        IsBusy = true;
        var sites = await api.GetSitesAsync();
        Sites = new ObservableCollection<SiteDto>(sites ?? []);
        var data = await api.GetEmployeesAsync();
        Employees = new ObservableCollection<EmployeeDto>(data ?? []);
        IsBusy = false;
    }

    [RelayCommand]
    private void StartNew()
    {
        SelectedEmployee = null;
        EditPersonalId = EditFullName = EditPosition = EditHourlyRate = EditFixedSalary = EditIban = EditContract = "";
        EditType = EmploymentType.Hourly;
        EditSite = Sites.FirstOrDefault();
        IsEditing = true;
    }

    [RelayCommand]
    private void StartEdit(EmployeeDto e)
    {
        SelectedEmployee = e;
        EditPersonalId = e.PersonalId;
        EditFullName = e.FullName;
        EditPosition = e.Position ?? "";
        EditType = e.EmploymentType;
        EditHourlyRate = e.HourlyRate?.ToString() ?? "";
        EditFixedSalary = e.FixedSalary?.ToString() ?? "";
        EditIban = e.Iban ?? "";
        EditContract = e.ContractNumber ?? "";
        EditSite = Sites.FirstOrDefault(s => s.Id == e.SiteId);
        IsEditing = true;
    }

    [RelayCommand]
    private async Task Save()
    {
        if (string.IsNullOrWhiteSpace(EditFullName) || EditSite == null || string.IsNullOrWhiteSpace(EditPersonalId))
        { StatusMessage = "áƒ¨áƒ”áƒáƒ•áƒ¡áƒ”áƒ— áƒ¡áƒáƒ•áƒáƒšáƒ“áƒ”áƒ‘áƒ£áƒšáƒ áƒ•áƒ”áƒšáƒ”áƒ‘áƒ˜"; return; }
        decimal? hr = decimal.TryParse(EditHourlyRate, out var h) ? h : null;
        decimal? fs = decimal.TryParse(EditFixedSalary, out var f) ? f : null;
        IsBusy = true;
        try
        {
            if (SelectedEmployee == null)
                await api.CreateEmployeeAsync(new CreateEmployeeRequest(EditPersonalId, EditFullName, EditPosition, EditType, hr, fs, EditIban, EditContract, EditSite.Id));
            else
                await api.UpdateEmployeeAsync(SelectedEmployee.Id, new UpdateEmployeeRequest(EditFullName, EditPosition, EditType, hr, fs, EditIban, EditContract, EditSite.Id));
            IsEditing = false;
            await LoadAsync();
            StatusMessage = "áƒ¨áƒ”áƒœáƒáƒ®áƒ£áƒšáƒ˜áƒ";
        }
        catch { StatusMessage = "áƒ¨áƒ”áƒªáƒ“áƒáƒ›áƒ"; }
        finally { IsBusy = false; }
    }

    [RelayCommand] private void Cancel() { IsEditing = false; }

    [RelayCommand]
    private async Task Delete(EmployeeDto e)
    {
        IsBusy = true;
        try { await api.DeleteEmployeeAsync(e.Id); await LoadAsync(); StatusMessage = "áƒ¬áƒáƒ˜áƒ¨áƒáƒšáƒ"; }
        catch { StatusMessage = "áƒ¨áƒ”áƒªáƒ“áƒáƒ›áƒ"; }
        finally { IsBusy = false; }
    }
}


