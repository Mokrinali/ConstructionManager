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
    [RelayCommand] private void ShowSites() { ActiveSection = "sites"; CurrentView = new SitesViewModel(_api); }
    [RelayCommand] private void ShowContractors() { ActiveSection = "contractors"; CurrentView = new ContractorsViewModel(_api); }
    [RelayCommand] private void ShowEquipment() { ActiveSection = "equipment"; CurrentView = new EquipmentAdminViewModel(_api); }
    [RelayCommand] private void ShowEquipmentLogs() { ActiveSection = "equip-logs"; CurrentView = new EquipmentLogsViewModel(_api); }
    [RelayCommand] private void ShowTripLogs() { ActiveSection = "trip-logs"; CurrentView = new TripLogsViewModel(_api); }
    [RelayCommand] private void ShowEmployees() { ActiveSection = "employees"; CurrentView = new EmployeesViewModel(_api); }
    [RelayCommand] private void ShowAttendanceLogs() { ActiveSection = "attend-logs"; CurrentView = new AttendanceLogsViewModel(_api); }
    [RelayCommand] private void ShowSalaryReport() { ActiveSection = "salary"; CurrentView = new SalaryReportViewModel(_api); }

    public event Action? LogoutRequested;

    [RelayCommand]
    private void Logout()
    {
        _api.Logout();
        LogoutRequested?.Invoke();
    }
}


