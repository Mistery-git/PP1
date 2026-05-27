using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Input;
using Avalonia.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PP1b2.Models;
using PP1b2.Services;
using PP1b2.Views;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;

namespace PP1b2.ViewModels;

public partial class EmployeeFormViewModel : ObservableObject
{
    private readonly ReferenceService _referenceService = new();
    private readonly EmployeeService _employeeService = new();

    public bool IsEdit { get; }
    public int? EmployeeId { get; }

    [ObservableProperty] private string fullName = "";
    [ObservableProperty] private DateTimeOffset? birthDate;
    [ObservableProperty] private DateTimeOffset? hireDate;
    [ObservableProperty] private string gender = "";

    [ObservableProperty] private Department? selectedDepartment;
    [ObservableProperty] private string position = "";

    [ObservableProperty] private Education? selectedEducation;
    [ObservableProperty] private Qualification? selectedQualification;

    [ObservableProperty] private string workSchedule = "";
    [ObservableProperty] private Employee? selectedSupervisor;
    [ObservableProperty]  private string initialExperienceText = "";


    [ObservableProperty] private Address? selectedAddress;
    [ObservableProperty] private Cabinet? selectedCabinet;

    public ObservableCollection<Department> Departments { get; } = new();
    public ObservableCollection<Education> Educations { get; } = new();
    public ObservableCollection<Qualification> Qualifications { get; } = new();
    public ObservableCollection<Address> Addresses { get; } = new();
    public ObservableCollection<Cabinet> Cabinets { get; } = new();
    public ObservableCollection<Employee> Employees { get; } = new();
    public ObservableCollection<string> Genders { get; } = new() { "M", "F" };

    public EmployeeFormViewModel(bool isEdit, int? employeeId = null)
    {
        IsEdit = isEdit;
        EmployeeId = employeeId;

        LoadData();
    }

    private async void LoadData()
    {
        await LoadReferences();

        if (IsEdit && EmployeeId.HasValue)
            await LoadEmployee(EmployeeId.Value);
    }

    private async Task LoadReferences()
    {
        Departments.Clear();
        foreach (var d in await _referenceService.GetDepartmentsAsync())
            Departments.Add(d);

        Educations.Clear();
        foreach (var e in await _referenceService.GetEducationsAsync())
            Educations.Add(e);

        Qualifications.Clear();
        foreach (var q in await _referenceService.GetQualificationsAsync())
            Qualifications.Add(q);

        Addresses.Clear();
        foreach (var a in await _referenceService.GetAddressesAsync())
            Addresses.Add(a);

        Employees.Clear();

        Employees.Add(new Employee
        {
            EmployeeId = 0,
            FullName = "Нет"
        });

        foreach (var emp in await _employeeService.GetAllEmployeesAsync())
            Employees.Add(emp);
    }

    partial void OnSelectedSupervisorChanged(Employee? value)
    {
        if (value != null && value.EmployeeId == 0)
            SelectedSupervisor = null;
    }


    partial void OnSelectedAddressChanged(Address? value)
    {
        LoadCabinets();
    }

    private async void LoadCabinets()
    {
        Cabinets.Clear();

        if (SelectedAddress == null)
            return;

        foreach (var c in await _referenceService.GetCabinetsByAddressAsync(SelectedAddress.AddressId))
            Cabinets.Add(c);
    }

    private async Task LoadEmployee(int id)
    {
        var e = await _employeeService.GetEmployeeByIdAsync(id);
        if (e == null) return;

        FullName = e.FullName;
        BirthDate = e.BirthDate;
        HireDate = e.HireDate;

        Gender = e.Gender;

        SelectedDepartment = Departments.FirstOrDefault(d => d.DepartmentId == e.DepartmentId);
        Position = e.Position;

        SelectedEducation = Educations.FirstOrDefault(ed => ed.EducationId == e.EducationId);
        SelectedQualification = Qualifications.FirstOrDefault(q => q.QualificationId == e.QualificationId);

        WorkSchedule = e.WorkSchedule;
        SelectedSupervisor = Employees.FirstOrDefault(emp => emp.EmployeeId == e.SupervisorId);

        InitialExperienceText = e.InitialExperience?.ToString() ?? "";


        SelectedAddress = Addresses.FirstOrDefault(a => a.AddressId == e.AddressId);

        if (SelectedAddress != null)
        {
            await Task.Delay(50);
            SelectedCabinet = Cabinets.FirstOrDefault(c => c.CabinetId == e.CabinetId);
        }

        SelectedSupervisor = Employees.FirstOrDefault(emp => emp.EmployeeId == e.SupervisorId)
                     ?? Employees.FirstOrDefault(emp => emp.EmployeeId == 0);

    }


    [RelayCommand]
    private async Task Save()
    {
        if (string.IsNullOrWhiteSpace(FullName) || FullName.Length < 3)
        {
            ShowError("ФИО должно содержать минимум 3 символа.");
            return;
        }

        if (BirthDate == null)
        {
            ShowError("Дата рождения не указана.");
            return;
        }
        if (BirthDate > DateTimeOffset.Now)
        {
            ShowError("Дата рождения не может быть в будущем.");
            return;
        }
        if ((DateTimeOffset.Now.Year - BirthDate.Value.Year) < 14)
        {
            ShowError("Возраст сотрудника должен быть не менее 14 лет.");
            return;
        }

        if (HireDate == null)
        {
            ShowError("Дата приема на работу не указана.");
            return;
        }
        if (HireDate > DateTimeOffset.Now)
        {
            ShowError("Дата приема не может быть в будущем.");
            return;
        }
        if (HireDate < BirthDate)
        {
            ShowError("Дата приема не может быть раньше даты рождения.");
            return;
        }

        if (Gender != "M" && Gender != "F")
        {
            ShowError("Пол должен быть M или F.");
            return;
        }

        if (SelectedDepartment == null)
        {
            ShowError("Выберите отдел.");
            return;
        }

        if (string.IsNullOrWhiteSpace(Position) || Position.Length < 2)
        {
            ShowError("Должность должна содержать минимум 2 символа.");
            return;
        }

        if (SelectedEducation == null)
        {
            ShowError("Выберите образование.");
            return;
        }

        if (SelectedQualification == null)
        {
            ShowError("Выберите квалификацию.");
            return;
        }

        if (string.IsNullOrWhiteSpace(WorkSchedule))
        {
            ShowError("Укажите график работы.");
            return;
        }

        if (SelectedAddress == null)
        {
            ShowError("Выберите адрес.");
            return;
        }

        if (SelectedCabinet == null)
        {
            ShowError("Выберите кабинет.");
            return;
        }

        

        if (!int.TryParse(InitialExperienceText, out var exp))

        {
            ShowError("Начальный стаж должен быть числом.");
            return;
        }

        if (exp < 0)
        {
            ShowError("Начальный стаж не может быть отрицательным.");
            return;
        }


        var e = new Employee
        {
            EmployeeId = EmployeeId ?? 0,
            FullName = FullName,
            BirthDate = BirthDate?.DateTime,
            HireDate = HireDate?.DateTime,

            Gender = Gender,

            DepartmentId = SelectedDepartment?.DepartmentId,
            Position = Position,

            EducationId = SelectedEducation?.EducationId,
            QualificationId = SelectedQualification?.QualificationId,

            WorkSchedule = WorkSchedule,
            SupervisorId = SelectedSupervisor?.EmployeeId,

            InitialExperience = exp,

            AddressId = SelectedAddress?.AddressId,
            CabinetId = SelectedCabinet?.CabinetId
        };

        if (IsEdit)
            await _employeeService.UpdateEmployeeAsync(e);
        else
            await _employeeService.AddEmployeeAsync(e);

        CloseWindow();
    }

    [RelayCommand]
    private void Cancel()
    {
        CloseWindow();
    }

    private void CloseWindow()
    {
        var lifetime = Application.Current.ApplicationLifetime as IClassicDesktopStyleApplicationLifetime;
        if (lifetime == null)
            return;

        foreach (var w in lifetime.Windows)
        {
            if (w is EmployeeFormWindow)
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
                TextWrapping = TextWrapping.Wrap 
            }
        };

        dialog.ShowDialog(mainWindow);
    }
    partial void OnBirthDateChanged(DateTimeOffset? value)
    {
        if (value == null)
            return;

        if (value > DateTimeOffset.Now)
        {
            ShowError("Дата рождения не может быть в будущем.");
            BirthDate = DateTimeOffset.Now;
            return;
        }

        if (value > DateTimeOffset.Now.AddYears(-14))
        {
            ShowError("Возраст сотрудника должен быть не менее 14 лет.");
            BirthDate = DateTimeOffset.Now.AddYears(-14);
            return;
        }
    }

    partial void OnHireDateChanged(DateTimeOffset? value)
    {
        if (value == null)
            return;

        if (value > DateTimeOffset.Now)
        {
            ShowError("Дата приёма не может быть в будущем.");
            HireDate = DateTimeOffset.Now;
            return;
        }

        if (BirthDate != null && value < BirthDate)
        {
            ShowError("Дата приёма не может быть раньше даты рождения.");
            HireDate = BirthDate;
            return;
        }
    }


}
