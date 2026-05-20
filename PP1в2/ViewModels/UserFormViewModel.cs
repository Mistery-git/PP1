using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Layout;
using Avalonia.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PP1b2.Models;
using PP1b2.Services;
using PP1b2.Views;
using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;

namespace PP1b2.ViewModels;

public partial class UserFormViewModel : ObservableObject
{
    private readonly UserService _userService = new();
    private readonly EmployeeService _employeeService = new();

    // Список сотрудников
    public ObservableCollection<Employee> Employees { get; } = new();

    // Режимы работы
    public ObservableCollection<string> Modes { get; } =
        new() { "Добавить", "Изменить", "Удалить" };

    [ObservableProperty] private string selectedMode = "Добавить";

    // Выбранный сотрудник
    [ObservableProperty] private Employee? selectedEmployee;

    // Поля user
    [ObservableProperty] private string login = "";
    [ObservableProperty] private string password = "";
    [ObservableProperty] private string role = "user";
    [ObservableProperty] private bool isActive = true;

    public ObservableCollection<string> Roles { get; } =
        new() { "user", "hr", "admin" };

    public UserFormViewModel()
    {
        LoadEmployees();
    }

    // Текст кнопки
    public string ActionButtonText =>
        SelectedMode switch
        {
            "Добавить" => "Сохранить",
            "Изменить" => "Сохранить",
            "Удалить" => "Удалить",
            _ => "Сохранить"
        };

    partial void OnSelectedModeChanged(string value)
    {
        OnPropertyChanged(nameof(ActionButtonText));

        // При смене режима очищаем поля, если не "Изменить"
        if (SelectedMode != "Изменить")
        {
            Login = "";
            Password = "";
            Role = "user";
            IsActive = true;
        }

        // Если сотрудник выбран — обновляем данные
        if (SelectedEmployee != null)
            OnSelectedEmployeeChanged(SelectedEmployee);
    }

    // Загрузка списка сотрудников
    private async void LoadEmployees()
    {
        Employees.Clear();
        try
        {
            var list = await _employeeService.GetAllEmployeesAsync();
            foreach (var e in list)
                Employees.Add(e);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex);
        }
    }

    // При выборе сотрудника
    partial void OnSelectedEmployeeChanged(Employee? value)
    {
        if (value == null)
            return;

        if (SelectedMode == "Изменить")
        {
            LoadUser(value.EmployeeId);
        }
        else
        {
            // При добавлении и удалении — поля пустые
            Login = "";
            Password = "";
            Role = "user";
            IsActive = true;
        }
    }

    private async void LoadUser(int employeeId)
    {
        var user = await _userService.GetUserByEmployeeIdAsync(employeeId);

        if (user == null)
        {
            Login = "";
            Password = "";
            Role = "user";
            IsActive = true;
            return;
        }

        Login = user.Login;
        Password = "";
        Role = user.Role;
        IsActive = user.IsActive;
    }

    // Универсальная кнопка
    [RelayCommand]
    private async Task Action()
    {
        if (SelectedMode == "Удалить")
            await Delete();
        else
            await Save();
    }

    // Сохранение
    private async Task Save()
    {
        if (SelectedEmployee == null)
        {
            ShowError("Выберите сотрудника.");
            return;
        }

        // Проверка: у сотрудника уже есть учётка
        if (SelectedMode == "Добавить")
        {
            if (await _userService.UserExistsAsync(SelectedEmployee.EmployeeId))
            {
                ShowError("У этого сотрудника уже есть учетная запись.");
                return;
            }
        }

        // Логин
        if (string.IsNullOrWhiteSpace(Login) || Login.Length < 3)
        {
            ShowError("Логин должен содержать минимум 3 символа.");
            return;
        }

        if (!System.Text.RegularExpressions.Regex.IsMatch(Login, @"^[a-zA-Z0-9_]+$"))
        {
            ShowError("Логин может содержать только буквы, цифры и '_'.");
            return;
        }

        // Проверка уникальности логина
        if (SelectedMode == "Добавить")
        {
            var existing = await _userService.GetUserByLoginAsync(Login);
            if (existing != null)
            {
                ShowError("Такой логин уже существует.");
                return;
            }
        }

        // Пароль
        if (SelectedMode == "Добавить")
        {
            if (string.IsNullOrWhiteSpace(Password) || Password.Length < 6)
            {
                ShowError("Пароль должен содержать минимум 6 символов.");
                return;
            }
        }
        else if (SelectedMode == "Изменить")
        {
            if (!string.IsNullOrWhiteSpace(Password) && Password.Length < 6)
            {
                ShowError("Новый пароль должен содержать минимум 6 символов.");
                return;
            }
        }

        if (!Roles.Contains(Role))
        {
            ShowError("Выберите корректную роль.");
            return;
        }

        var user = new UserAccount
        {
            EmployeeId = SelectedEmployee.EmployeeId,
            Login = Login,
            PasswordHash = Password,
            Role = Role,
            IsActive = IsActive
        };

        if (SelectedMode == "Добавить")
            await _userService.AddUserAsync(user);
        else if (SelectedMode == "Изменить")
            await _userService.UpdateUserAsync(user);

        CloseWindow();
    }

    // Удаление
    private async Task Delete()
    {
        if (SelectedEmployee == null)
        {
            ShowError("Выберите пользователя для удаления.");
            return;
        }

        if (MainWindowViewModel.CurrentUser != null &&
            SelectedEmployee.EmployeeId == MainWindowViewModel.CurrentUser.EmployeeId)
        {
            ShowError("Вы не можете удалить свою собственную учетную запись.");
            return;
        }

        // Проверка логина
        if (string.IsNullOrWhiteSpace(Login))
        {
            ShowError("Введите логин для подтверждения удаления.");
            return;
        }

        // Проверка пароля
        if (string.IsNullOrWhiteSpace(Password))
        {
            ShowError("Введите пароль для подтверждения удаления.");
            return;
        }

        // Проверка корректности логина и пароля
        var user = await _userService.GetUserByEmployeeIdAsync(SelectedEmployee.EmployeeId);

        if (user == null || user.Login != Login || user.PasswordHash != Password)
        {
            ShowError("Неверный логин или пароль.");
            return;
        }

        // Подтверждение
        bool confirm = await ShowConfirm($"Удалить пользователя:\n{SelectedEmployee.FullName}?");
        if (!confirm)
            return;

        await _userService.DeleteUserAsync(SelectedEmployee.EmployeeId);

        ShowError("Пользователь успешно удалён.");

        CloseWindow();
    }


    // Закрытие окна
    private void CloseWindow()
    {
        var lifetime = Application.Current.ApplicationLifetime as IClassicDesktopStyleApplicationLifetime;
        if (lifetime == null)
            return;

        foreach (var w in lifetime.Windows)
        {
            if (w is UserFormWindow)
            {
                w.Close();
                break;
            }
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

    [RelayCommand]
    private void Cancel()
    {
        CloseWindow();
    }

}
