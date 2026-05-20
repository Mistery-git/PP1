using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Layout;
using Avalonia.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PP1b2.Models;
using PP1b2.Services;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;

namespace PP1b2.ViewModels;

public partial class CabinetViewModel : ObservableObject
{
    private readonly ReferenceService _referenceService = new();
    private readonly CabinetService _cabinetService = new();

    public ObservableCollection<Cabinet> Cabinets { get; } = new();
    public ObservableCollection<Address> Addresses { get; } = new();

    // Выбранный кабинет
    [ObservableProperty] private Cabinet? selectedCabinet;

    // Поля формы (для CabinetFormWindow)
    [ObservableProperty] private string cabinetName = "";
    [ObservableProperty] private string cabinetNumber = "";
    [ObservableProperty] private Address? selectedAddress;

    // Права доступа
    public bool CanAdd { get; }
    public bool CanEdit { get; }
    public bool CanDelete { get; }

    public CabinetViewModel(string role)
    {
        if (role == "user")
        {
            CanAdd = false;
            CanEdit = false;
            CanDelete = false;
        }
        else
        {
            CanAdd = true;
            CanEdit = true;
            CanDelete = true;
        }

        LoadAddresses();
        LoadCabinets();
    }

    // Когда выбираем кабинет — заполняем поля формы
    partial void OnSelectedCabinetChanged(Cabinet? value)
    {
        if (value == null)
        {
            cabinetName = "";
            cabinetNumber = "";
            selectedAddress = null;
            return;
        }

        cabinetName = value.CabinetName;
        cabinetNumber = value.CabinetNumber;
        selectedAddress = Addresses.FirstOrDefault(a => a.AddressId == value.AddressId);
    }

    private async void LoadAddresses()
    {
        Addresses.Clear();
        foreach (var a in await _referenceService.GetAddressesAsync())
            Addresses.Add(a);
    }

    private async void LoadCabinets()
    {
        Cabinets.Clear();
        foreach (var c in await _cabinetService.GetAllCabinetsAsync())
            Cabinets.Add(c);
    }

    // Добавить
    [RelayCommand]
    private async Task Add()
    {
        var win = new CabinetFormWindow
        {
            DataContext = new CabinetFormViewModel()
        };

        await win.ShowDialog((Application.Current.ApplicationLifetime as IClassicDesktopStyleApplicationLifetime)!.MainWindow);
        LoadCabinets();
    }

    // Изменить
    [RelayCommand]
    private async Task Edit()
    {
        if (SelectedCabinet == null) return;

        var win = new CabinetFormWindow
        {
            DataContext = new CabinetFormViewModel(SelectedCabinet)
        };

        await win.ShowDialog((Application.Current.ApplicationLifetime as IClassicDesktopStyleApplicationLifetime)!.MainWindow);
        LoadCabinets();
    }

    // Удалить
    [RelayCommand]
    private async Task Delete()
    {
        if (SelectedCabinet == null)
        {
            ShowError("Выберите кабинет для удаления.");
            return;
        }

        bool confirm = await ShowConfirm($"Удалить кабинет:\n{SelectedCabinet.CabinetNumber}?");
        if (!confirm)
            return;

        try
        {
            await _cabinetService.DeleteCabinetAsync(SelectedCabinet.CabinetId);
        }
        catch (InvalidOperationException ex)
        {
            ShowError(ex.Message);
            return;
        }

        LoadCabinets();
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
                TextWrapping = TextWrapping.Wrap // перенос строк
            }
        };

        dialog.ShowDialog(mainWindow);
    }

    private async Task<bool> ShowConfirm(string message)
    {
        var lifetime = Application.Current.ApplicationLifetime as IClassicDesktopStyleApplicationLifetime;
        var mainWindow = lifetime?.MainWindow;

        var dialog = new Window
        {
            Width = 350,
            Height = 130,
            Title = "Подтверждение",
            WindowStartupLocation = WindowStartupLocation.CenterOwner
        };

        var yesButton = new Button { Content = "Да", Width = 80 };
        var noButton = new Button { Content = "Нет", Width = 80 };

        yesButton.Click += (_, __) => dialog.Close(true);
        noButton.Click += (_, __) => dialog.Close(false);

        dialog.Content = new StackPanel
        {
            Margin = new Thickness(20),
            Spacing = 15,
            Children =
            {
                new TextBlock { Text = message },
                new StackPanel
                {
                    Orientation = Orientation.Horizontal,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    Spacing = 20,
                    Children = { yesButton, noButton }
                }
            }
        };

        return await dialog.ShowDialog<bool>(mainWindow);
    }
}
