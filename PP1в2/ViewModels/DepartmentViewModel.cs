using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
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

namespace PP1b2.ViewModels;

public partial class DepartmentViewModel : ObservableObject
{
    private readonly ReferenceService _referenceService = new();
    private readonly DepartmentService _departmentService = new();
    private readonly EmployeeService _employeeService = new();

    public ObservableCollection<Department> Departments { get; } = new();

    [ObservableProperty] private Department? selectedDepartment;
    public bool CanAdd { get; }
    public bool CanEdit { get; }
    public bool CanDelete { get; }
    public DepartmentViewModel(string role)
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

        LoadDepartments();
    }

    private async void LoadDepartments()
    {
        Departments.Clear();
        foreach (var d in await _referenceService.GetDepartmentsAsync())
            Departments.Add(d);
    }

    [RelayCommand]
    private async Task Add()
    {

        var name = await ShowInput("Введите название отдела:", "", 100);


        if (string.IsNullOrWhiteSpace(name))
        {
            ShowError("Название отдела не может быть пустым.");
            return;
        }

        if (name.Length < 3)
        {
            ShowError("Название отдела должно содержать минимум 3 символа.");
            return;
        }

        if (!System.Text.RegularExpressions.Regex.IsMatch(name, @"^[a-zA-Zа-яА-Я0-9 \-]+$"))
        {
            ShowError("Название отдела может содержать только буквы, цифры, пробелы и дефис.");
            return;
        }

        // Проверка уникальности
        if (Departments.Any(d => d.DepartmentName.ToLower() == name.ToLower()))
        {
            ShowError("Отдел с таким названием уже существует.");
            return;
        }

        await _departmentService.AddDepartmentAsync(name);
        LoadDepartments();
    }

    [RelayCommand]
    private async Task Edit()
    {
        if (SelectedDepartment == null) return;



        var name = await ShowInput("Новое название отдела:", SelectedDepartment.DepartmentName, 100);


        if (string.IsNullOrWhiteSpace(name))
        {
            ShowError("Название отдела не может быть пустым.");
            return;
        }

        if (name.Length < 3)
        {
            ShowError("Название отдела должно содержать минимум 3 символа.");
            return;
        }

        if (!System.Text.RegularExpressions.Regex.IsMatch(name, @"^[a-zA-Zа-яА-Я0-9 \-]+$"))
        {
            ShowError("Название отдела может содержать только буквы, цифры, пробелы и дефис.");
            return;
        }

        // Если имя не изменилось
        if (name == SelectedDepartment.DepartmentName)
        {
            ShowError("Название отдела не изменилось.");
            return;
        }

        // Проверка уникальности
        if (Departments.Any(d => d.DepartmentName.ToLower() == name.ToLower()))
        {
            ShowError("Отдел с таким названием уже существует.");
            return;
        }

        await _departmentService.UpdateDepartmentAsync(SelectedDepartment.DepartmentId, name);
        LoadDepartments();
    }

    [RelayCommand]
    private async Task Delete()
    {
        if (SelectedDepartment == null) return;
        if (SelectedDepartment == null)
        {
            ShowError("Выберите отдел для удаления.");
            return;
        }

        
        var employees = await _employeeService.GetAllEmployeesAsync();

        try
        {
            await _departmentService.DeleteDepartmentAsync(SelectedDepartment.DepartmentId);
        }
        catch (InvalidOperationException ex)
        {
            ShowError(ex.Message);
            return;
        }

        LoadDepartments();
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
            HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center,
            Width = 80
        };

        okButton.Click += (_, __) => dialog.Close(textBox.Text);

        dialog.Content = new StackPanel
        {
            Margin = new Avalonia.Thickness(20),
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
