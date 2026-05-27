using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PP1b2.Models;
using PP1b2.Services;
using PP1b2.Views;
using System.Collections.ObjectModel;
using System.Threading.Tasks;

namespace PP1b2.ViewModels;

public partial class AccessFormViewModel : ObservableObject
{
    private readonly EmployeeService _employeeService = new();
    private readonly AccessService _accessService = new();

    public ObservableCollection<Employee> Employees { get; } = new();

    [ObservableProperty] private Employee? selectedEmployee;

    [ObservableProperty] private bool accessEcp;
    [ObservableProperty] private bool accessPdn;
    [ObservableProperty] private bool accessSki;

    public AccessFormViewModel()
    {
        LoadEmployees();
    }

    private async void LoadEmployees()
    {
        Employees.Clear();

        var list = await _employeeService.GetAllEmployeesAsync();
        foreach (var e in list)
            Employees.Add(e);
    }

    partial void OnSelectedEmployeeChanged(Employee? value)
    {
        if (value != null)
            LoadAccess(value.EmployeeId);
    }

    private async void LoadAccess(int employeeId)
    {
        // ЭЦП
        var ecp = await _accessService.GetEcpAsync(employeeId);
        AccessEcp = ecp?.IsGranted ?? false;

        // ПДн
        var pdn = await _accessService.GetPdnAsync(employeeId);
        AccessPdn = pdn?.IsGranted ?? false;

        // СКЗИ
        var ski = await _accessService.GetSkiAsync(employeeId);
        AccessSki = ski?.IsGranted ?? false;
    }

    [RelayCommand]
    private async Task Save()
    {
        if (SelectedEmployee == null)
            return;
        
        if (SelectedEmployee == null)
        {
            ShowError("Выберите сотрудника.");
            return;
        }

        if (MainWindowViewModel.CurrentUser != null &&
            SelectedEmployee.EmployeeId == MainWindowViewModel.CurrentUser.EmployeeId)
        {
            ShowError("Вы не можете изменять собственные допуски.");
            return;
        }

        var exists = await _employeeService.GetEmployeeByIdAsync(SelectedEmployee.EmployeeId);
        if (exists == null)
        {
            ShowError("Сотрудник не найден в базе данных.");
            return;
        }

        int id = SelectedEmployee.EmployeeId;

        await _accessService.SaveEcpAsync(id, AccessEcp);
        await _accessService.SavePdnAsync(id, AccessPdn);
        await _accessService.SaveSkiAsync(id, AccessSki);

        CloseWindow();
    }

    [RelayCommand]
    private void Cancel()
    {
        CloseWindow();
    }

    private void CloseWindow()
    {
        var lifetime = App.Current.ApplicationLifetime as IClassicDesktopStyleApplicationLifetime;

        if (lifetime == null)
            return;

        foreach (var w in lifetime.Windows)
        {
            if (w is AccessFormWindow)
            {
                w.Close();
                break;
            }
        }
    }
    private void ShowError(string message)
    {
        var lifetime = App.Current.ApplicationLifetime as IClassicDesktopStyleApplicationLifetime;
        var mainWindow = lifetime?.MainWindow;

        var dialog = new Window
        {
            Width = 400,
            Height = 150,
            Title = "Ошибка",
            SizeToContent = SizeToContent.WidthAndHeight,
            WindowStartupLocation = WindowStartupLocation.CenterOwner,
            Content = new TextBlock
            {
                Text = message,
                Margin = new Thickness(20),
                TextWrapping = TextWrapping.Wrap 
            }
        };

        dialog.ShowDialog(mainWindow);
    }

}
