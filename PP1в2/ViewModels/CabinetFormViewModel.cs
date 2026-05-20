using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PP1b2.Models;
using PP1b2.Services;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;

public partial class CabinetFormViewModel : ObservableObject
{
    private readonly CabinetService _cabinetService = new();
    private readonly ReferenceService _referenceService = new();

    public bool IsEdit { get; }
    public int? CabinetId { get; }

    public ObservableCollection<Address> Addresses { get; } = new();

    [ObservableProperty] private Address? selectedAddress;
    [ObservableProperty] private string cabinetNumber = "";
    [ObservableProperty] private string cabinetName = "";

    public CabinetFormViewModel()
    {
        LoadAddresses();
    }

    public CabinetFormViewModel(Cabinet c)
    {
        IsEdit = true;
        CabinetId = c.CabinetId;

        LoadAddresses();

        CabinetNumber = c.CabinetNumber;
        CabinetName = c.CabinetName;

        SelectedAddress = Addresses.FirstOrDefault(a => a.AddressId == c.AddressId);
    }

    private async void LoadAddresses()
    {
        Addresses.Clear();
        foreach (var a in await _referenceService.GetAddressesAsync())
            Addresses.Add(a);
    }

    [RelayCommand]
    private async Task Save()
    {
        if (SelectedAddress == null)
            return;

        if (SelectedAddress == null)
        {
            ShowError("Выберите адрес.");
            return;
        }

        // Номер кабинета
        if (string.IsNullOrWhiteSpace(CabinetNumber))
        {
            ShowError("Введите номер кабинета.");
            return;
        }

        if (CabinetNumber.Length > 10)
        {
            ShowError("Номер кабинета слишком длинный (максимум 10 символов).");
            return;
        }

        // Проверка формата номера (только буквы/цифры/дефис)
        if (!System.Text.RegularExpressions.Regex.IsMatch(CabinetNumber, @"^[a-zA-Z0-9\-]+$"))
        {
            ShowError("Номер кабинета может содержать только буквы, цифры и дефис.");
            return;
        }

        // Название кабинета (необязательно)
        if (!string.IsNullOrWhiteSpace(CabinetName) && CabinetName.Length < 2)
        {
            ShowError("Название кабинета должно содержать минимум 2 символа.");
            return;
        }


        if (IsEdit)
        {
            await _cabinetService.UpdateCabinetAsync(
                CabinetId!.Value,
                CabinetNumber,
                CabinetName);
        }
        else
        {
            await _cabinetService.AddCabinetAsync(
                SelectedAddress.AddressId,
                CabinetNumber,
                CabinetName);
        }

        Close();
    }

    [RelayCommand]
    private void Cancel() => Close();

    private void Close()
    {
        if (Application.Current.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime lifetime)
        {
            var window = lifetime.Windows
                .OfType<PP1b2.CabinetFormWindow>()
                .FirstOrDefault(w => w.DataContext == this);

            window?.Close();
        }
    }
    private void ShowError(string message)
    {
        var lifetime = Application.Current.ApplicationLifetime as IClassicDesktopStyleApplicationLifetime;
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


}
