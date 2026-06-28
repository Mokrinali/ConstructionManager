using System.Threading.Tasks;
using System;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ConstructionManager.Desktop.Services;

namespace ConstructionManager.Desktop.ViewModels;

public partial class LoginViewModel(ApiClient api) : ViewModelBase
{
    [ObservableProperty] private string _username = "";
    [ObservableProperty] private string _password = "";
    [ObservableProperty] private string _errorMessage = "";
    [ObservableProperty] private bool _isBusy;
    [ObservableProperty] private string _serverUrl = "http://localhost:5295";

    public event Action? LoginSuccessful;

    [RelayCommand]
    private async Task Login()
    {
        if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(Password))
        {
            ErrorMessage = "áƒ¨áƒ”áƒ˜áƒ§áƒ•áƒáƒœáƒ”áƒ— áƒ›áƒáƒ›áƒ®áƒ›áƒáƒ áƒ”áƒ‘áƒ”áƒšáƒ˜ áƒ“áƒ áƒžáƒáƒ áƒáƒšáƒ˜";
            return;
        }

        IsBusy = true;
        ErrorMessage = "";
        api.SetBaseUrl(ServerUrl);

        try
        {
            var (success, error) = await api.LoginAsync(Username, Password);
            if (success)
                LoginSuccessful?.Invoke();
            else
                ErrorMessage = error ?? "áƒ¨áƒ”áƒªáƒ“áƒáƒ›áƒ";
        }
        catch (Exception ex)
        {
            ErrorMessage = $"áƒ¡áƒ”áƒ áƒ•áƒ”áƒ áƒ—áƒáƒœ áƒ™áƒáƒ•áƒ¨áƒ˜áƒ áƒ˜ áƒ•áƒ”áƒ  áƒ›áƒáƒ®áƒ”áƒ áƒ®áƒ“áƒ: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }
}


