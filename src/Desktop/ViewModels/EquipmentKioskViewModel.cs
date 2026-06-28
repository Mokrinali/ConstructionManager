using System.Threading.Tasks;
using System;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ConstructionManager.Desktop.Services;
using ConstructionManager.Shared.DTOs;

namespace ConstructionManager.Desktop.ViewModels;

public partial class EquipmentKioskViewModel(ApiClient api) : ViewModelBase
{
    [ObservableProperty] private string _contractorCode = "";
    [ObservableProperty] private string _plateNumber = "";
    [ObservableProperty] private string _statusMessage = "";
    [ObservableProperty] private bool _isSuccess;
    [ObservableProperty] private bool _isBusy;
    [ObservableProperty] private bool _showResult;
    [ObservableProperty] private string _lastAction = "";
    [ObservableProperty] private string _lastTime = "";

    [RelayCommand]
    private async Task Entry()
    {
        if (!Validate()) return;
        IsBusy = true;
        ShowResult = false;
        try
        {
            var (log, error) = await api.EquipmentEntryAsync(new EquipmentEntryRequest(ContractorCode.Trim(), PlateNumber.Trim().ToUpper(), null));
            if (log != null)
            {
                IsSuccess = true;
                StatusMessage = $"âœ“ áƒ¨áƒ”áƒ›áƒáƒ¡áƒ•áƒšáƒ áƒ“áƒáƒ¤áƒ˜áƒ¥áƒ¡áƒ˜áƒ áƒ“áƒ";
                LastAction = $"{log.PlateNumber} â€” {log.ContractorName}";
                LastTime = log.EntryTime.ToLocalTime().ToString("HH:mm:ss");
            }
            else
            {
                IsSuccess = false;
                StatusMessage = $"âœ— {error}";
            }
        }
        catch { IsSuccess = false; StatusMessage = "âœ— áƒ¡áƒ”áƒ áƒ•áƒ”áƒ áƒ—áƒáƒœ áƒ™áƒáƒ•áƒ¨áƒ˜áƒ áƒ˜ áƒ•áƒ”áƒ  áƒ›áƒáƒ®áƒ”áƒ áƒ®áƒ“áƒ"; }
        finally { IsBusy = false; ShowResult = true; Clear(); }
    }

    [RelayCommand]
    private async Task Exit()
    {
        if (!Validate()) return;
        IsBusy = true;
        ShowResult = false;
        try
        {
            var (log, error) = await api.EquipmentExitAsync(new EquipmentExitRequest(ContractorCode.Trim(), PlateNumber.Trim().ToUpper(), null));
            if (log != null)
            {
                IsSuccess = true;
                StatusMessage = $"âœ“ áƒ’áƒáƒ¡áƒ•áƒšáƒ áƒ“áƒáƒ¤áƒ˜áƒ¥áƒ¡áƒ˜áƒ áƒ“áƒ";
                LastAction = $"{log.PlateNumber} â€” {log.ContractorName}";
                LastTime = log.ExitTime!.Value.ToLocalTime().ToString("HH:mm:ss");
            }
            else
            {
                IsSuccess = false;
                StatusMessage = $"âœ— {error}";
            }
        }
        catch { IsSuccess = false; StatusMessage = "âœ— áƒ¡áƒ”áƒ áƒ•áƒ”áƒ áƒ—áƒáƒœ áƒ™áƒáƒ•áƒ¨áƒ˜áƒ áƒ˜ áƒ•áƒ”áƒ  áƒ›áƒáƒ®áƒ”áƒ áƒ®áƒ“áƒ"; }
        finally { IsBusy = false; ShowResult = true; Clear(); }
    }

    private bool Validate()
    {
        if (string.IsNullOrWhiteSpace(ContractorCode) || string.IsNullOrWhiteSpace(PlateNumber))
        {
            IsSuccess = false;
            StatusMessage = "áƒ¨áƒ”áƒ˜áƒ§áƒ•áƒáƒœáƒ”áƒ— áƒ™áƒáƒ“áƒ˜ áƒ“áƒ áƒœáƒáƒ›áƒ”áƒ áƒ˜";
            ShowResult = true;
            return false;
        }
        return true;
    }

    private void Clear()
    {
        ContractorCode = "";
        PlateNumber = "";
    }
}


