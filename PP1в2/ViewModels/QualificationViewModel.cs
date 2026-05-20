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
using System.Threading.Tasks;

namespace PP1b2.ViewModels;

public partial class QualificationViewModel : ObservableObject
{
    private readonly ReferenceService _referenceService = new();
    private readonly QualificationService _qualificationService = new();

    public ObservableCollection<Qualification> Qualifications { get; } = new();

    [ObservableProperty] private Qualification? selectedQualification;

    
    public bool CanAdd { get; }
    public bool CanEdit { get; }
    public bool CanDelete { get; }

    public QualificationViewModel(string role)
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

        LoadQualifications();
    }


    private async void LoadQualifications()
    {
        Qualifications.Clear();
        foreach (var q in await _referenceService.GetQualificationsAsync())
            Qualifications.Add(q);
    }

    // Добавление — открываем форму
    [RelayCommand]
    private async Task Add()
    {
        var win = new QualificationFormWindow
        {
            DataContext = new QualificationFormViewModel()
        };

        await win.ShowDialog((Application.Current.ApplicationLifetime as IClassicDesktopStyleApplicationLifetime)!.MainWindow);
        LoadQualifications();
    }

    // Изменение — открываем форму
    [RelayCommand]
    private async Task Edit()
    {
        if (SelectedQualification == null) return;

        var win = new QualificationFormWindow
        {
            DataContext = new QualificationFormViewModel(SelectedQualification)
        };

        await win.ShowDialog((Application.Current.ApplicationLifetime as IClassicDesktopStyleApplicationLifetime)!.MainWindow);
        LoadQualifications();
    }

    // Удаление
    [RelayCommand]
    private async Task Delete()
    {
        if (SelectedQualification == null)
        {
            ShowError("Выберите квалификацию для удаления.");
            return;
        }

        bool confirm = await ShowConfirm($"Удалить квалификацию:\n{SelectedQualification.QualificationName}?");
        if (!confirm)
            return;

        try
        {
            await _qualificationService.DeleteQualificationAsync(SelectedQualification.QualificationId);
        }
        catch (InvalidOperationException ex)
        {
            ShowError(ex.Message);
            return;
        }

        LoadQualifications();
    }

    // Окно ошибки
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

    // Подтверждение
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
