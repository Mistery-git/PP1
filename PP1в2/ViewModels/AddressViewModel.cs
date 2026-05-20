using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Layout;
using Avalonia.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PP1b2.Models;
using PP1b2.Services;
using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;

namespace PP1b2.ViewModels;

public partial class AddressViewModel : ObservableObject
{
    private readonly ReferenceService _referenceService = new();
    private readonly AddressService _addressService = new();
    public bool CanEdit { get; }
    public bool CanDelete { get; }
    public bool CanAdd { get; }
    public AddressViewModel(string role)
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
    }

    public ObservableCollection<Address> Addresses { get; } = new();

    [ObservableProperty] private Address? selectedAddress;

   

    private async void LoadAddresses()
    {
        Addresses.Clear();
        foreach (var a in await _referenceService.GetAddressesAsync())
            Addresses.Add(a);
    }

    [RelayCommand]
    private async Task Add()
    {
        var name = await ShowInput("Новый адрес:", SelectedAddress.FullAddress, 100);
        if (string.IsNullOrWhiteSpace(name)) return;

        await _addressService.AddAddressAsync(name);
        LoadAddresses();
    }

    [RelayCommand]
    private async Task Edit()
    {
        if (SelectedAddress == null) return;

        var name = await ShowInput("Новый адрес:", SelectedAddress.FullAddress, 100);
        if (string.IsNullOrWhiteSpace(name)) return;

        await _addressService.UpdateAddressAsync(SelectedAddress.AddressId, name);
        LoadAddresses();
    }



    [RelayCommand]
    private async Task Delete()
    {
        if (SelectedAddress == null)
        {
            ShowError("Выберите адрес для удаления.");
            return;
        }

        bool confirm = await ShowConfirm($"Удалить адрес:\n{SelectedAddress.FullAddress}?");
        if (!confirm)
            return;

        try
        {
            await _addressService.DeleteAddressAsync(SelectedAddress.AddressId);
        }
        catch (InvalidOperationException ex)
        {
            ShowError(ex.Message);
            return;
        }

        LoadAddresses();
    }


    // Простое окно ввода текста
    private async Task<string?> ShowInput(string message, string initialValue, int maxLength)
    {
        var lifetime = Application.Current.ApplicationLifetime as IClassicDesktopStyleApplicationLifetime;
        var mainWindow = lifetime?.MainWindow;

        var dialog = new Window
        {
            Width = 350,
            Height = 180,
            Title = message,
            WindowStartupLocation = WindowStartupLocation.CenterOwner
        };

        var textBox = new TextBox
        {
            Text = initialValue,
            MaxLength = maxLength
        };

        var okButton = new Button { Content = "OK", Width = 80 };
        okButton.Click += (_, __) => dialog.Close(textBox.Text);

        dialog.Content = new StackPanel
        {
            Margin = new Thickness(20),
            Spacing = 10,
            Children =
        {
            new TextBlock { Text = message },
            textBox,
            okButton
        }
        };

        return await dialog.ShowDialog<string>(mainWindow);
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

        var yesButton = new Button
        {
            Content = "Да",
            Width = 80
        };

        var noButton = new Button
        {
            Content = "Нет",
            Width = 80
        };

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
                HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center,
                Spacing = 20,
                Children =
                {
                    yesButton,
                    noButton
                }
            }
        }
        };

        var result = await dialog.ShowDialog<bool>(mainWindow);
        return result;
    }

}
