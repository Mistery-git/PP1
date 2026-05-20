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

public partial class EducationViewModel : ObservableObject
{
    private readonly ReferenceService _referenceService = new();
    private readonly EducationService _educationService = new();

    public ObservableCollection<Education> Educations { get; } = new();

    [ObservableProperty] private Education? selectedEducation;


    public bool CanAdd { get; }
    public bool CanEdit { get; }
    public bool CanDelete { get; }

    public EducationViewModel(string role)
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

        LoadEducations();
    }


    private async void LoadEducations()
    {
        Educations.Clear();
        foreach (var e in await _referenceService.GetEducationsAsync())
            Educations.Add(e);
    }

    
    [RelayCommand]
    private async Task Add()
    {
        var name = await ShowInput("Введите название образования:", "", 100);
        if (string.IsNullOrWhiteSpace(name))
        {
            ShowError("Название образования не может быть пустым.");
            return;
        }

        if (name.Length > 100)
        {
            ShowError("Название образования не может быть длиннее 100 символов.");
            return;
        }

        await _educationService.AddEducationAsync(name);
        LoadEducations();
    }


    
    [RelayCommand]
    private async Task Edit()
    {
        if (SelectedEducation == null) return;

        var name = await ShowInput("Новое название:", SelectedEducation.EducationName, 100);
        if (string.IsNullOrWhiteSpace(name))
        {
            ShowError("Название образования не может быть пустым.");
            return;
        }

        if (name.Length > 100)
        {
            ShowError("Название образования не может быть длиннее 100 символов.");
            return;
        }

        await _educationService.UpdateEducationAsync(SelectedEducation.EducationId, name);
        LoadEducations();
    }


    [RelayCommand]
    private async Task Delete()
    {
        if (SelectedEducation == null)
        {
            ShowError("Выберите образование для удаления.");
            return;
        }

        bool confirm = await ShowConfirm($"Удалить образование:\n{SelectedEducation.EducationName}?");
        if (!confirm)
            return;

        try
        {
            await _educationService.DeleteEducationAsync(SelectedEducation.EducationId);
        }
        catch (InvalidOperationException ex)
        {
            ShowError(ex.Message);
            return;
        }

        LoadEducations();
    }


    // Простое окно ввода текста
    private async Task<string?> ShowInput(string message, string? defaultValue = "", int maxLength = 100)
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
            Text = defaultValue,
            MaxLength = maxLength
        };

        var okButton = new Button
        {
            Content = "OK",
            Width = 80,
            HorizontalAlignment = HorizontalAlignment.Center
        };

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

        return await dialog.ShowDialog<string?>(mainWindow);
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
