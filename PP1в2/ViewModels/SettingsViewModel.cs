using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PP1b2.Views;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;

namespace PP1b2.ViewModels;

public partial class SettingsViewModel : ObservableObject
{
    public string Role { get; }

    public SettingsViewModel(string role)
    {
        Role = role;
    }

    [RelayCommand]
    private void OpenDepartments()
    {
        var win = new DepartmentWindow();
        win.DataContext = new DepartmentViewModel(Role);
        var lifetime = Application.Current.ApplicationLifetime as IClassicDesktopStyleApplicationLifetime;
        var mainWindow = lifetime?.MainWindow;

        win.ShowDialog(mainWindow);

    }

    [RelayCommand]
    private void OpenEducation()
    {
        var win = new EducationWindow();
        win.DataContext = new EducationViewModel(Role);
        var lifetime = Application.Current.ApplicationLifetime as IClassicDesktopStyleApplicationLifetime;
        var mainWindow = lifetime?.MainWindow;

        win.ShowDialog(mainWindow);

    }

    [RelayCommand]
    private void OpenQualification()
    {
        var win = new QualificationWindow();
        win.DataContext = new QualificationViewModel(Role);
        var lifetime = Application.Current.ApplicationLifetime as IClassicDesktopStyleApplicationLifetime;
        var mainWindow = lifetime?.MainWindow;

        win.ShowDialog(mainWindow);

    }

    [RelayCommand]
    private void OpenAddress()
    {
        var win = new AddressWindow();
        win.DataContext = new AddressViewModel(Role);
        

        var lifetime = Application.Current.ApplicationLifetime as IClassicDesktopStyleApplicationLifetime;
        var mainWindow = lifetime?.MainWindow;

        win.ShowDialog(mainWindow);

    }

    [RelayCommand]
    private void OpenCabinet()
    {
        var win = new CabinetWindow();
        win.DataContext = new CabinetViewModel(Role);
        var lifetime = Application.Current.ApplicationLifetime as IClassicDesktopStyleApplicationLifetime;
        var mainWindow = lifetime?.MainWindow;

        win.ShowDialog(mainWindow);

    }

    [RelayCommand]
    private void CloseWindow()
    {
        var lifetime = Application.Current.ApplicationLifetime as IClassicDesktopStyleApplicationLifetime;
        if (lifetime == null)
            return;

        foreach (var w in lifetime.Windows)
        {
            if (w is SettingsWindow) 
            {
                w.Close();
                break;
            }
        }
    }

}
