using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Controls.ApplicationLifetimes;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Npgsql;
using PP1b2.Models;
using PP1b2.Services;
using PP1b2.Views;

namespace PP1b2.ViewModels;

public partial class LoginViewModel : ObservableObject
{
    private readonly string ConnectionString =
    "Host=localhost;Port=5432;Database=PP01;Username=postgres;Password=postgres1";

    [ObservableProperty] private string login;
    [ObservableProperty] private string password;
    [ObservableProperty] private bool showPassword;
    [ObservableProperty] private string errorMessage;

    public IRelayCommand LoginCommand { get; }

    public LoginViewModel(Window window)
    {
        _window = window;
        LoginCommand = new RelayCommand(OnLogin);
    }


    private async void OnLogin()
    {
        if (string.IsNullOrWhiteSpace(Login) || string.IsNullOrWhiteSpace(Password))
        {
            ErrorMessage = "Введите логин и пароль";
            return;
        }

        ErrorMessage = "";

        var userService = new UserService();
        var user = await userService.GetUserByLoginAsync(Login);

        if (user == null)
        {
            ErrorMessage = "Неверный логин или пароль";
            return;
        }

        // Проверяем пароль через BCrypt
        if (!BCrypt.Net.BCrypt.Verify(Password, user.PasswordHash))
        {
            ErrorMessage = "Неверный логин или пароль";
            return;
        }

        // Успешный вход
        var main = new MainWindow();
        main.DataContext = new MainWindowViewModel(user);
        main.Show();

        var lifetime = Application.Current.ApplicationLifetime as IClassicDesktopStyleApplicationLifetime;
        if (lifetime != null)
            lifetime.MainWindow = main;

        _window.Close();
    }

    private readonly Window _window;



}

