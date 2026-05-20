using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Layout;
using Avalonia.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using PP1b2.Models;
using PP1b2.Services;
using PP1b2.Views;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using WordDocument = DocumentFormat.OpenXml.Wordprocessing.Document;



namespace PP1b2.ViewModels;

public partial class MainWindowViewModel : ObservableObject
{
    public ICommand PrintListCommand { get; }

    public ObservableCollection<string> SortOptions { get; } =
    new() { "ФИО", "Отдел", "Кабинет", "Должность" };

    [ObservableProperty] private string selectedSortOption;

    // Роль пользователя
    public string Role { get; }
    public int CurrentEmployeeId { get; }

    private List<Employee> _allEmployees = new();

    private Window GetMainWindow()
    {
        return (Application.Current.ApplicationLifetime as IClassicDesktopStyleApplicationLifetime)?.MainWindow;
    }
    

    private async void PrintList()
    {
        var dialog = new SaveFileDialog
        {
            Title = "Сохранить список сотрудников",
            Filters = new List<FileDialogFilter>
        {
            new FileDialogFilter { Name = "Word документ", Extensions = { "docx" } }
        },
            InitialFileName = "Список сотрудников.docx"
        };

        var path = await dialog.ShowAsync(GetMainWindow());
        if (path == null) return;

        using (var doc = WordprocessingDocument.Create(path, WordprocessingDocumentType.Document))
        {
            var mainPart = doc.AddMainDocumentPart();

            // Альбомная ориентация
            var sectionProps = new SectionProperties(
                new PageSize
                {
                    Width = 16840,
                    Height = 11900,
                    Orient = PageOrientationValues.Landscape
                }
            );

            mainPart.Document = new WordDocument(new Body(sectionProps));

            // Таблица
            var table = new Table();

            
            

            // Границы таблицы
            var borders = new TableBorders(
                new TopBorder { Val = BorderValues.Single, Size = 6 },
                new BottomBorder { Val = BorderValues.Single, Size = 6 },
                new LeftBorder { Val = BorderValues.Single, Size = 6 },
                new RightBorder { Val = BorderValues.Single, Size = 6 },
                new InsideHorizontalBorder { Val = BorderValues.Single, Size = 6 },
                new InsideVerticalBorder { Val = BorderValues.Single, Size = 6 }
            );
            table.AppendChild(new TableProperties(borders));

            // Заголовки
            var header = new TableRow();
            header.Append(
                HeaderCell("ФИО"),
                HeaderCell("Дата рождения"),
                HeaderCell("Дата приема"),
                HeaderCell("Пол"),
                HeaderCell("Отдел"),
                HeaderCell("Должность"),
                HeaderCell("Адрес"),
                HeaderCell("Кабинет"),
                HeaderCell("График работы"),
                HeaderCell("Начальный стаж"),
                HeaderCell("Рассчитанный стаж"),
                HeaderCell("Образование"),
                HeaderCell("Квалификация"),
                HeaderCell("Руководитель"),
                HeaderCell("ЭЦП"),
                HeaderCell("ПДн"),
                HeaderCell("СКЗИ")
            );

            // Высота строки заголовков
            header.TableRowProperties = new TableRowProperties(
                new TableRowHeight { Val = 900 } // примерно 1.2 см
            );

            table.Append(header);

            // Данные сотрудников
            foreach (var emp in Employees)
            {
                var row = new TableRow();
                row.Append(
                    Cell(emp.FullName),
                    Cell(emp.BirthDate?.ToString("dd.MM.yyyy")),
                    Cell(emp.HireDate?.ToString("dd.MM.yyyy")),
                    Cell(emp.Gender),
                    Cell(emp.DepartmentName),
                    Cell(emp.Position),
                    Cell(emp.AddressName),
                    Cell(emp.CabinetName),
                    Cell(emp.WorkSchedule),
                    Cell(emp.InitialExperience.ToString()),
                    Cell(emp.CalculatedExperience.ToString()),
                    Cell(emp.EducationName),
                    Cell(emp.QualificationName),
                    Cell(emp.SupervisorName),
                    Cell(emp.EcpAccess),
                    Cell(emp.PdnAccess),
                    Cell(emp.SkziAccess)
                );
                table.Append(row);
            }

            mainPart.Document.Body.Append(table);
            mainPart.Document.Save();
        }
    }






    private TableCell Cell(string text)
    {
        return new TableCell(
            new TableCellProperties(
                new TableCellVerticalAlignment { Val = TableVerticalAlignmentValues.Center },
                new TableCellWidth { Type = TableWidthUnitValues.Auto }
            ),
            new Paragraph(
                new ParagraphProperties(
                    new Justification { Val = JustificationValues.Center }
                ),
                new Run(new Text(text ?? ""))
            )
        );
    }



    private TableCell HeaderCell(string text)
    {
        return new TableCell(
            new TableCellProperties(
                new TableCellVerticalAlignment { Val = TableVerticalAlignmentValues.Center },
                new TextDirection { Val = TextDirectionValues.BottomToTopLeftToRight }, // правильный поворот вправо
                new TableCellWidth { Type = TableWidthUnitValues.Auto }
            ),
            new Paragraph(
                new ParagraphProperties(
                    new Justification { Val = JustificationValues.Center }
                ),
                new Run(
                    new RunProperties(new Bold()),
                    new Text(text)
                )
            )
        );
    }







    // Список сотрудников
    public ObservableCollection<Employee> Employees { get; } = new();
    public ObservableCollection<string> Departments { get; } = new();
    public ObservableCollection<string> Genders { get; } = new();
    public ObservableCollection<string> Qualifications { get; } = new();

    [ObservableProperty] private string selectedQualification;
    [ObservableProperty] private string selectedDepartment;
    [ObservableProperty] private string selectedGender;
    [ObservableProperty] private Employee? selectedEmployee;
    [ObservableProperty] private string searchText;
    public static UserAccount? CurrentUser { get; private set; }

    public static void SetCurrentUser(UserAccount user)
    {
        CurrentUser = user;
    }


    public void RefreshCurrentUserInfo()
    {
        if (CurrentUser != null)
            LoadEmployee(CurrentUser.EmployeeId);

        OnPropertyChanged(nameof(CurrentUserInfo));
    }


    private async void LoadEmployee(int employeeId)
    {
        _currentEmployee = await _employeeService.GetEmployeeByIdAsync(employeeId);
        OnPropertyChanged(nameof(CurrentUserInfo));
    }

    private readonly EmployeeService _employeeService = new();
    private Employee? _currentEmployee;

    public string CurrentUserInfo =>
    CurrentUser == null || _currentEmployee == null
        ? "Не авторизован"
        : $"{_currentEmployee.FullName} / {CurrentUser.Role}";

    // Кнопки (доступность)
    [ObservableProperty] private bool canEdit;
    [ObservableProperty] private bool canDelete;
    [ObservableProperty] private bool canManageUsers;
    [ObservableProperty] private bool canManageAccess;
    [ObservableProperty] private bool canManageSettings;

    public MainWindowViewModel(UserAccount user)
    {
        PrintListCommand = new RelayCommand(PrintList);
        CurrentUser = user;
        Role = user.Role;
        CurrentEmployeeId = user.EmployeeId;

        SelectedDepartment = "Все";
        SelectedGender = "Все";
        SelectedSortOption = "ФИО";

        ApplyRolePermissions();
        LoadEmployee(user.EmployeeId);
        LoadEmployees();
    }

    // Настройка прав доступа
    private void ApplyRolePermissions()
    {
        switch (Role)
        {
            case "user":
                CanEdit = false;
                CanDelete = false;
                CanManageUsers = false;
                CanManageAccess = false;
                CanManageSettings = true;
                break;

            case "hr":
                CanEdit = true;
                CanDelete = true;
                CanManageUsers = false;
                CanManageAccess = true;
                CanManageSettings = true;
                break;

            case "admin":
                CanEdit = true;
                CanDelete = true;
                CanManageUsers = true;
                CanManageAccess = true;
                CanManageSettings = true;
                break;
        }
    }

    // Загрузка сотрудников
    private async void LoadEmployees()
    {
        _allEmployees = await _employeeService.GetAllEmployeesAsync();

        Employees.Clear();
        foreach (var e in _allEmployees)
            Employees.Add(e);

        // === Квалификация ===
        Qualifications.Clear();
        Qualifications.Add("Все");
        foreach (var q in _allEmployees
            .Select(e => e.QualificationName)
            .Where(q => !string.IsNullOrWhiteSpace(q))
            .Distinct())
            Qualifications.Add(q);

        // === Отдел ===
        Departments.Clear();
        Departments.Add("Все");
        foreach (var d in _allEmployees
            .Select(e => e.DepartmentName)
            .Where(d => !string.IsNullOrWhiteSpace(d))
            .Distinct())
            Departments.Add(d);

        // === Пол ===
        Genders.Clear();
        Genders.Add("Все");
        Genders.Add("M");
        Genders.Add("F");

        // === ВАЖНО: выбираем первый элемент списка, а не строку "Все" ===
        SelectedQualification = "Все";
        SelectedDepartment = "Все";
        SelectedGender = "Все";

        ApplyAllFilters();
    }


    partial void OnSelectedQualificationChanged(string value)
    {
        ApplyAllFilters();
    }

    partial void OnSelectedDepartmentChanged(string value)
    {
        ApplyAllFilters();
    }

    partial void OnSelectedGenderChanged(string value)
    {
        ApplyAllFilters();
    }


    [ObservableProperty] private bool sortDescending;

    // Обновить
    [RelayCommand]
    private void Refresh()
    {
        LoadEmployees();
    }

    // Добавить сотрудника
    [RelayCommand]
    private void AddEmployee()
    {
        if (!CanEdit) return;
        var win = new EmployeeFormWindow();
        win.DataContext = new EmployeeFormViewModel(false);
        var lifetime = Application.Current.ApplicationLifetime as IClassicDesktopStyleApplicationLifetime;
        var mainWindow = lifetime?.MainWindow;
        win.ShowDialog(mainWindow);
        LoadEmployees();
    }

    // Изменить сотрудника
    [RelayCommand]
    private void EditEmployee()
    {
        if (!CanEdit || SelectedEmployee == null) return;
        var win = new EmployeeFormWindow();
        win.DataContext = new EmployeeFormViewModel(true, SelectedEmployee.EmployeeId);
        var lifetime = Application.Current.ApplicationLifetime as IClassicDesktopStyleApplicationLifetime;
        var mainWindow = lifetime?.MainWindow;
        win.ShowDialog(mainWindow);
        LoadEmployees();
    }

    // Удалить сотрудника
    [RelayCommand]
    private async Task DeleteEmployee()
    {
        if (!CanDelete || SelectedEmployee == null)
        {
            ShowError("Выберите сотрудника для удаления.");
            return;
        }

        // Показываем подтверждение
        bool confirm = await ShowConfirm($"Удалить сотрудника:\n{SelectedEmployee.FullName}?");
        if (!confirm)
            return;

        try
        {
            await _employeeService.DeleteEmployeeAsync(SelectedEmployee.EmployeeId);
        }
        catch (InvalidOperationException ex)
        {
            ShowError(ex.Message);
            return;
        }

        LoadEmployees();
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




    // Управление пользователями
    [RelayCommand]
    private void OpenUserForm()
    {
        if (!CanManageUsers) return;

        var win = new UserFormWindow();
        win.DataContext = new UserFormViewModel();

        var lifetime = Application.Current.ApplicationLifetime as IClassicDesktopStyleApplicationLifetime;
        var mainWindow = lifetime?.MainWindow;

        win.ShowDialog(mainWindow);
    }


    [RelayCommand]
    private void Logout()
    {
        // Открываем окно входа
        var loginWindow = new LoginWindow();
        loginWindow.DataContext = new LoginViewModel(loginWindow);
        // Получаем текущее главное окно
        var lifetime = Application.Current.ApplicationLifetime as IClassicDesktopStyleApplicationLifetime;
        var mainWindow = lifetime?.MainWindow;
        // Делаем окно входа главным
        lifetime.MainWindow = loginWindow;
        loginWindow.Show();
        // Закрываем старое окно
        mainWindow?.Close();
    }

    partial void OnSearchTextChanged(string value) => ApplyAllFilters();
    partial void OnSelectedSearchFieldChanged(string value) => ApplyAllFilters();
    
    partial void OnSelectedSortOptionChanged(string value) => ApplyAllFilters();
    partial void OnSortDescendingChanged(bool value) => ApplyAllFilters();


    // Допуски
    [RelayCommand]
    private void OpenAccessForm()
    {
        if (!CanManageAccess) return;
        var win = new AccessFormWindow();
        win.DataContext = new AccessFormViewModel();
        var lifetime = Application.Current.ApplicationLifetime as IClassicDesktopStyleApplicationLifetime;
        var mainWindow = lifetime?.MainWindow;
        win.ShowDialog(mainWindow);
    }

    // Настройки
    [RelayCommand]
    private void OpenSettings()
    {
        if (!CanManageSettings) return;
        var win = new SettingsWindow();
        win.DataContext = new SettingsViewModel(Role);
        var lifetime = Application.Current.ApplicationLifetime as IClassicDesktopStyleApplicationLifetime;
        var mainWindow = lifetime?.MainWindow;
        win.ShowDialog(mainWindow);
    }

    [RelayCommand]
    private void Search() => ApplyAllFilters();

    [RelayCommand]
    private void Filter() => ApplyAllFilters();

    [RelayCommand]
    private void Sort() => ApplyAllFilters();


    public ObservableCollection<string> SearchFields { get; } =
    new() { "Все поля", "ФИО", "Отдел", "Должность", "Кабинет" };

    [ObservableProperty] private string selectedSearchField = "Все поля";


    private void ApplyAllFilters()
    {
        IEnumerable<Employee> result = _allEmployees;

        // Поиск
        if (!string.IsNullOrWhiteSpace(SearchText))
        {
            switch (SelectedSearchField)
            {
                case "ФИО":
                    result = result.Where(e =>  e.FullName?.IndexOf(SearchText, StringComparison.OrdinalIgnoreCase) >= 0);

                    break;

                case "Отдел":
                    result = result.Where(e => e.DepartmentName?.IndexOf(SearchText, StringComparison.OrdinalIgnoreCase) >= 0);
                    
                    break;

                case "Должность":
                    result = result.Where(e => e.Position?.IndexOf(SearchText, StringComparison.OrdinalIgnoreCase) >= 0);
                    
                    break;

                case "Кабинет":
                    result = result.Where(e => e.CabinetName?.IndexOf(SearchText, StringComparison.OrdinalIgnoreCase) >= 0);
                    
                    break;

                default: // Все поля
                    result = result.Where(e =>
                        (e.FullName?.IndexOf(SearchText, StringComparison.OrdinalIgnoreCase) ?? -1) >= 0 ||

        (e.DepartmentName?.IndexOf(SearchText, StringComparison.OrdinalIgnoreCase) ?? -1) >= 0 ||

        (e.Position?.IndexOf(SearchText, StringComparison.OrdinalIgnoreCase) ?? -1) >= 0 ||

        (e.CabinetName?.IndexOf(SearchText, StringComparison.OrdinalIgnoreCase) ?? -1) >= 0 ||

        (e.EducationName?.IndexOf(SearchText, StringComparison.OrdinalIgnoreCase) ?? -1) >= 0 ||

        (e.QualificationName?.IndexOf(SearchText, StringComparison.OrdinalIgnoreCase) ?? -1) >= 0 ||

        (e.AddressName?.IndexOf(SearchText, StringComparison.OrdinalIgnoreCase) ?? -1) >= 0 ||

        (e.SupervisorName?.IndexOf(SearchText, StringComparison.OrdinalIgnoreCase) ?? -1) >= 0 ||

        (e.WorkSchedule?.IndexOf(SearchText, StringComparison.OrdinalIgnoreCase) ?? -1) >= 0 ||

        (e.Gender?.IndexOf(SearchText, StringComparison.OrdinalIgnoreCase) ?? -1) >= 0 ||

        (e.EcpAccess?.IndexOf(SearchText, StringComparison.OrdinalIgnoreCase) ?? -1) >= 0 ||
        (e.PdnAccess?.IndexOf(SearchText, StringComparison.OrdinalIgnoreCase) ?? -1) >= 0 ||
        (e.SkziAccess?.IndexOf(SearchText, StringComparison.OrdinalIgnoreCase) ?? -1) >= 0 ||

        (e.BirthDate?.ToString("dd.MM.yyyy")?.IndexOf(SearchText, StringComparison.OrdinalIgnoreCase) ?? -1) >= 0 ||
        (e.HireDate?.ToString("dd.MM.yyyy")?.IndexOf(SearchText, StringComparison.OrdinalIgnoreCase) ?? -1) >= 0 ||

        (e.InitialExperience?.ToString()?.IndexOf(SearchText, StringComparison.OrdinalIgnoreCase) ?? -1) >= 0 ||
        (e.CalculatedExperience.ToString().IndexOf(SearchText, StringComparison.OrdinalIgnoreCase) >= 0));
                    break;
            }
        }

        // Фильтрация
        if (SelectedDepartment != "Все")
            result = result.Where(e => e.DepartmentName == SelectedDepartment);
        if (SelectedGender != "Все")
            result = result.Where(e => e.Gender == SelectedGender);
        if (SelectedQualification != "Все")
            result = result.Where(e => e.QualificationName == SelectedQualification);
        
        // Сортировка
        if (SelectedSortOption != null)
        {
            result = SelectedSortOption switch
            {
                "ФИО" => result.OrderBy(e => e.FullName),
                "Отдел" => result.OrderBy(e => e.DepartmentName),
                "Кабинет" => result.OrderBy(e => e.CabinetName),
                "Должность" => result.OrderBy(e => e.Position),
                _ => result
            };

            if (SortDescending)
                result = result.Reverse();
        }
        // Обновляем таблицу
        Employees.Clear();
        foreach (var e in result)
            Employees.Add(e);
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

}
