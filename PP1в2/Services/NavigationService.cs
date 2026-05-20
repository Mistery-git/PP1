using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using PP1b2.Views;
using System.Threading.Tasks;

namespace PP1b2.Services;

public static class NavigationService
{
    public static Window? MainWindow =>
        (App.Current.ApplicationLifetime as IClassicDesktopStyleApplicationLifetime)?.MainWindow;

    public static void OpenWindow(Window window, object viewModel)
    {
        window.DataContext = viewModel;
        window.Show();
    }

    public static async Task OpenDialog(Window window, object viewModel)
    {
        window.DataContext = viewModel;
        await window.ShowDialog(MainWindow);
    }

    public static void CloseWindow(Window window)
    {
        window.Close();
    }
}
