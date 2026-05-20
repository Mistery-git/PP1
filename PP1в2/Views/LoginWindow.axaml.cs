using Avalonia.Controls;
using PP1b2.ViewModels;

namespace PP1b2.Views;

public partial class LoginWindow : Window
{
    public LoginWindow()
    {
        InitializeComponent();
        DataContext = new LoginViewModel(this);
    }
}
