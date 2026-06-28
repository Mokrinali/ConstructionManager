using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;

namespace ConstructionManager.Desktop.Views;

public partial class LoginWindow : Window
{
    public LoginWindow() => InitializeComponent();

    private void OnExitClick(object sender, RoutedEventArgs e) => Close();
    private void OnDragWindow(object sender, PointerPressedEventArgs e) => BeginMoveDrag(e);
}
