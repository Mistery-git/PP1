using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PP1b2;
using PP1b2.Models;
using PP1b2.Services;
using System;
using System.Linq;
using System.Threading.Tasks;

public partial class QualificationFormViewModel : ObservableObject
{
    private readonly QualificationService _service = new();

    public bool IsEdit { get; }
    public int? QualificationId { get; }

    [ObservableProperty] private string qualificationName = "";
    [ObservableProperty] private DateTimeOffset? lastQualifDate;
    [ObservableProperty] private DateTimeOffset? nextQualifDate;


    public QualificationFormViewModel() { }

    public QualificationFormViewModel(Qualification q)
    {
        IsEdit = true;
        QualificationId = q.QualificationId;

        QualificationName = q.QualificationName;
        LastQualifDate = q.LastQualifDate.HasValue
     ? new DateTimeOffset(q.LastQualifDate.Value)
     : null;

        NextQualifDate = q.NextQualifDate.HasValue
            ? new DateTimeOffset(q.NextQualifDate.Value)
            : null;

    }

    [RelayCommand]
    private async Task Save()
    {
        if (LastQualifDate == null || NextQualifDate == null)
            return;
        // === ВАЛИДАЦИЯ ДАННЫХ ===

        // Название квалификации
        if (string.IsNullOrWhiteSpace(QualificationName) || QualificationName.Length < 3)
        {
            ShowError("Название квалификации должно содержать минимум 3 символа.");
            return;
        }

        if (!System.Text.RegularExpressions.Regex.IsMatch(QualificationName, @"^[a-zA-Zа-яА-Я0-9 \-]+$"))
        {
            ShowError("Название квалификации может содержать только буквы, цифры, пробелы и дефис.");
            return;
        }

        // Дата последней квалификации
        if (LastQualifDate == null)
        {
            ShowError("Укажите дату последней квалификации.");
            return;
        }

        if (LastQualifDate > DateTimeOffset.Now)
        {
            ShowError("Дата последней квалификации не может быть в будущем.");
            return;
        }

        // Дата следующей квалификации
        if (NextQualifDate == null)
        {
            ShowError("Укажите дату следующей квалификации.");
            return;
        }

        if (NextQualifDate < LastQualifDate)
        {
            ShowError("Дата следующей квалификации не может быть раньше даты последней.");
            return;
        }

        if (NextQualifDate < DateTimeOffset.Now)
        {
            ShowError("Дата следующей квалификации не может быть в прошлом.");
            return;
        }

        if (IsEdit)
            await _service.UpdateQualificationAsync(
                QualificationId!.Value,
                QualificationName,
                LastQualifDate.Value.DateTime,
    NextQualifDate.Value.DateTime);
        else
            await _service.AddQualificationAsync(
                QualificationName,
                LastQualifDate.Value.DateTime,
    NextQualifDate.Value.DateTime);

        Close();
    }

    [RelayCommand]
    private void Cancel() => Close();

    private void Close()
    {
        if (Application.Current.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime lifetime)
        {
            var window = lifetime.Windows
                .OfType<QualificationFormWindow>()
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
