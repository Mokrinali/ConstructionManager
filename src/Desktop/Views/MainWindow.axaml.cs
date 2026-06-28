using System;
using System.Threading.Tasks;
using Avalonia.Controls;
using ConstructionManager.Desktop.ViewModels;
using AdminVm = ConstructionManager.Desktop.ViewModels.Admin;

namespace ConstructionManager.Desktop.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContextChanged += OnDataContextChanged;
    }

    private void OnDataContextChanged(object? sender, EventArgs e)
    {
        if (DataContext is MainViewModel vm)
            vm.PropertyChanged += async (_, args) =>
            {
                if (args.PropertyName == nameof(MainViewModel.CurrentView))
                    await LoadCurrentViewAsync(vm.CurrentView);
            };
    }

    private static async Task LoadCurrentViewAsync(object? view)
    {
        switch (view)
        {
            case AdminVm.SitesViewModel sv: await sv.LoadAsync(); break;
            case AdminVm.ContractorsViewModel cv: await cv.LoadAsync(); break;
            case AdminVm.EquipmentAdminViewModel ev: await ev.LoadAsync(); break;
            case AdminVm.EquipmentLogsViewModel el: await el.LoadAsync(); break;
            case AdminVm.TripLogsViewModel tl: await tl.LoadAsync(); break;
            case AdminVm.EmployeesViewModel emp: await emp.LoadAsync(); break;
            case AdminVm.AttendanceLogsViewModel al: await al.LoadAsync(); break;
        }
    }
}
