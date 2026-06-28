using System.Threading.Tasks;
using System;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ConstructionManager.Desktop.Services;

namespace ConstructionManager.Desktop.ViewModels;

public partial class AttendanceKioskViewModel(ApiClient api) : ViewModelBase
{
    [ObservableProperty] private string _personalId = "";
    [ObservableProperty] private string _statusMessage = "";
    [ObservableProperty] private bool _isSuccess;
    [ObservableProperty] private bool _isBusy;
    [ObservableProperty] private bool _showResult;
    [ObservableProperty] private string _employeeName = "";
    [ObservableProperty] private string _actionTime = "";
    [ObservableProperty] private string _actionLabel = "";

    [RelayCommand]
    private async Task Submit()
    {
        if (string.IsNullOrWhiteSpace(PersonalId) || PersonalId.Trim().Length != 11)
        {
            IsSuccess = false;
            StatusMessage = "áƒžáƒ˜áƒ áƒáƒ“áƒ˜ áƒœáƒáƒ›áƒ”áƒ áƒ˜ áƒ£áƒœáƒ“áƒ áƒ˜áƒ§áƒáƒ¡ 11 áƒªáƒ˜áƒ¤áƒ áƒ˜";
            ShowResult = true;
            return;
        }

        IsBusy = true;
        ShowResult = false;
        try
        {
            var (result, error) = await api.CheckInOutAsync(PersonalId.Trim());
            if (result != null)
            {
                IsSuccess = true;
                EmployeeName = result.EmployeeName;
                ActionLabel = result.IsCheckIn ? "áƒ¨áƒ”áƒ›áƒáƒ¡áƒ•áƒšáƒ" : "áƒ’áƒáƒ¡áƒ•áƒšáƒ";
                StatusMessage = $"âœ“ {result.Message}";
                ActionTime = result.Time.ToLocalTime().ToString("HH:mm:ss");
            }
            else
            {
                IsSuccess = false;
                EmployeeName = "";
                StatusMessage = $"âœ— {error}";
            }
        }
        catch { IsSuccess = false; StatusMessage = "âœ— áƒ¡áƒ”áƒ áƒ•áƒ”áƒ áƒ—áƒáƒœ áƒ™áƒáƒ•áƒ¨áƒ˜áƒ áƒ˜ áƒ•áƒ”áƒ  áƒ›áƒáƒ®áƒ”áƒ áƒ®áƒ“áƒ"; }
        finally { IsBusy = false; ShowResult = true; PersonalId = ""; }
    }
}


