using System.Threading.Tasks;
using System;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ConstructionManager.Desktop.Services;
using ConstructionManager.Desktop.ViewModels.Admin;

namespace ConstructionManager.Desktop.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    private readonly ApiClient _api;

    [ObservableProperty] private ViewModelBase? _currentView;
    [ObservableProperty] private string _activeSection = "home";
    [ObservableProperty] private string _username = "";

    public MainViewModel(ApiClient api)
    {
        _api = api;
        Username = api.Username ?? "admin";
        ShowHome();
    }

    [RelayCommand] private void ShowHome() { ActiveSection = "home"; CurrentView = null; }
    [RelayCommand] private void ShowEquipmentKiosk() { ActiveSection = "equip-kiosk"; CurrentView = new EquipmentKioskViewModel(_api); }
    [RelayCommand] private void ShowAttendanceKiosk() { ActiveSection = "attend-kiosk"; CurrentView = new AttendanceKioskViewModel(_api); }

    [RelayCommand]
    private void ShowSites()
    {
        ActiveSection = "sites";
        var vm = new SitesViewModel(_api);
        CurrentView = vm;
        _ = vm.LoadAsync();
    }

    [RelayCommand]
    private void ShowContractors()
    {
        ActiveSection = "contractors";
        var vm = new ContractorsViewModel(_api);
        CurrentView = vm;
        _ = vm.LoadAsync();
    }

    [RelayCommand]
    private void ShowEquipment()
    {
        ActiveSection = "equipment";
        var vm = new EquipmentAdminViewModel(_api);
        CurrentView = vm;
        _ = vm.LoadAsync();
    }

    [RelayCommand]
    private void ShowEquipmentLogs()
    {
        ActiveSection = "equip-logs";
        var vm = new EquipmentLogsViewModel(_api);
        CurrentView = vm;
        _ = vm.LoadAsync();
    }

    [RelayCommand]
    private void ShowTripLogs()
    {
        ActiveSection = "trip-logs";
        var vm = new TripLogsViewModel(_api);
        CurrentView = vm;
        _ = vm.LoadAsync();
    }

    [RelayCommand]
    private void ShowEmployees()
    {
        ActiveSection = "employees";
        var vm = new EmployeesViewModel(_api);
        CurrentView = vm;
        _ = vm.LoadAsync();
    }

    [RelayCommand]
    private void ShowAttendanceLogs()
    {
        ActiveSection = "attend-logs";
        var vm = new AttendanceLogsViewModel(_api);
        CurrentView = vm;
        _ = vm.LoadAsync();
    }

    [RelayCommand]
    private void ShowSalaryReport()
    {
        ActiveSection = "salary";
        CurrentView = new SalaryReportViewModel(_api);
    }

    public event Action? LogoutRequested;

    [RelayCommand]
    private void Logout()
    {
        _api.Logout();
        LogoutRequested?.Invoke();
    }
}
