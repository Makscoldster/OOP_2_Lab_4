using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using LumberApp.Models;
using LumberApp.Services;

namespace LumberApp.ViewModels;

// ── Базова реалізація ICommand ──────────────────────────────────────────────
public class RelayCommand : ICommand
{
    private readonly Action<object?> _execute;
    private readonly Func<object?, bool>? _canExecute;

    public RelayCommand(Action<object?> execute, Func<object?, bool>? canExecute = null)
    {
        _execute    = execute;
        _canExecute = canExecute;
    }

    public bool CanExecute(object? parameter) => _canExecute?.Invoke(parameter) ?? true;
    public void Execute(object? parameter) => _execute(parameter);
    public event EventHandler? CanExecuteChanged
    {
        add    => CommandManager.RequerySuggested += value;
        remove => CommandManager.RequerySuggested -= value;
    }
}

// ── ViewModel головного вікна ───────────────────────────────────────────────

/// <summary>
/// ViewModel для MainWindow — реалізує паттерн MVVM
/// </summary>
public class MainViewModel : INotifyPropertyChanged
{
    // ── колекції ────────────────────────────────────────────────────────────
    public ObservableCollection<Workshop> Workshops { get; } = new();

    // ── обрана майстерня ────────────────────────────────────────────────────
    private Workshop? _selectedWorkshop;
    public Workshop? SelectedWorkshop
    {
        get => _selectedWorkshop;
        set
        {
            if (_selectedWorkshop == value) return;

            _selectedWorkshop = value;
            SelectedLumber = null;
            OnPropertyChanged();
            OnPropertyChanged(nameof(SelectedWorkshopDetails));
            OnPropertyChanged(nameof(HasSelectedWorkshop));
            CommandManager.InvalidateRequerySuggested();
        }
    }

    public bool HasSelectedWorkshop => _selectedWorkshop != null;

    /// <summary>Повний ToString() обраної майстерні для відображення</summary>
    public string SelectedWorkshopDetails =>
        _selectedWorkshop?.ToString() ?? "(майстерня не обрана)";

    // ── обраний пиломатеріал ────────────────────────────────────────────────
    private Lumber? _selectedLumber;
    public Lumber? SelectedLumber
    {
        get => _selectedLumber;
        set
        {
            if (_selectedLumber == value) return;

            _selectedLumber = value;
            OnPropertyChanged();
            CommandManager.InvalidateRequerySuggested();
        }
    }

    // ── шлях до JSON файлу ──────────────────────────────────────────────────
    public string JsonFilePath { get; } =
        Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "workshops.json");

    // ── повідомлення статусу ────────────────────────────────────────────────
    private string _statusMessage = "Готово";
    public string StatusMessage
    {
        get => _statusMessage;
        set { _statusMessage = value; OnPropertyChanged(); }
    }

    // ── команди ─────────────────────────────────────────────────────────────
    public ICommand AddWorkshopCommand    { get; }
    public ICommand DeleteWorkshopCommand { get; }
    public ICommand AddLumberCommand      { get; }
    public ICommand EditLumberCommand     { get; }
    public ICommand DeleteLumberCommand   { get; }
    public ICommand SaveJsonCommand       { get; }
    public ICommand LoadJsonCommand       { get; }

    // ── конструктор ─────────────────────────────────────────────────────────
    public MainViewModel()
    {
        AddWorkshopCommand    = new RelayCommand(_ => AddWorkshop());
        DeleteWorkshopCommand = new RelayCommand(_ => DeleteWorkshop(),
                                                 _ => SelectedWorkshop != null);
        AddLumberCommand      = new RelayCommand(_ => AddLumber(),
                                                 _ => SelectedWorkshop != null);
        EditLumberCommand     = new RelayCommand(_ => EditLumber(),
                                                 _ => SelectedLumber != null && SelectedWorkshop != null);
        DeleteLumberCommand   = new RelayCommand(_ => DeleteLumber(),
                                                 _ => SelectedLumber != null && SelectedWorkshop != null);
        SaveJsonCommand       = new RelayCommand(_ => SaveJson());
        LoadJsonCommand       = new RelayCommand(_ => LoadJson());
    }

    // ── команди-методи ──────────────────────────────────────────────────────

    private void AddWorkshop()
    {
        var workshop = new Workshop(autoIncrement: true);
        Workshops.Add(workshop);
        SelectedWorkshop = workshop;
        StatusMessage = $"Додано майстерню №{workshop.Id}";
    }

    private void DeleteWorkshop()
    {
        if (SelectedWorkshop == null) return;

        var result = MessageBox.Show(
            $"Видалити майстерню №{SelectedWorkshop.Id}?\nУсі пиломатеріали буде втрачено.",
            "Підтвердження видалення",
            MessageBoxButton.YesNo,
            MessageBoxImage.Warning);

        if (result != MessageBoxResult.Yes) return;

        Workshops.Remove(SelectedWorkshop);
        SelectedWorkshop = null;
        StatusMessage = "Майстерню видалено";
    }

    /// <summary>
    /// Відкриває діалог додавання пиломатеріалу.
    /// Реальний діалог буде відкрито з code-behind через RequestAddLumber.
    /// </summary>
    public event Action? RequestAddLumber;
    private void AddLumber() => RequestAddLumber?.Invoke();

    public event Action<Lumber>? RequestEditLumber;
    private void EditLumber()
    {
        if (SelectedLumber == null) return;
        RequestEditLumber?.Invoke(SelectedLumber);
    }

    /// <summary>
    /// Додає готовий об'єкт Lumber до обраної майстерні (викликається з code-behind)
    /// </summary>
    public void CommitLumber(Lumber lumber)
    {
        if (SelectedWorkshop == null) return;
        SelectedWorkshop.AddLumber(lumber);
        SelectedLumber = lumber;
        // Повідомляємо UI про зміни
        RefreshWorkshopDetails();
        StatusMessage = "Пиломатеріал додано";
    }

    /// <summary>
    /// Замінює обраний пиломатеріал відредагованим екземпляром.
    /// </summary>
    public void CommitLumberEdit(Lumber originalLumber, Lumber editedLumber)
    {
        if (SelectedWorkshop == null) return;

        int index = SelectedWorkshop.LumberList.IndexOf(originalLumber);
        if (index < 0) return;

        SelectedWorkshop.LumberList[index] = editedLumber;
        SelectedLumber = editedLumber;
        RefreshWorkshopDetails();
        StatusMessage = "Пиломатеріал оновлено";
    }

    private void DeleteLumber()
    {
        if (SelectedWorkshop == null || SelectedLumber == null) return;
        SelectedWorkshop.RemoveLumber(SelectedLumber);
        SelectedLumber = null;
        RefreshWorkshopDetails();
        StatusMessage = "Пиломатеріал видалено";
    }

    private void SaveJson()
    {
        try
        {
            StorageService.Save(Workshops, JsonFilePath);
            StatusMessage = $"Збережено у {JsonFilePath}";
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Помилка збереження", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void LoadJson()
    {
        try
        {
            var loaded = StorageService.Load(JsonFilePath);
            Workshops.Clear();
            foreach (var w in loaded)
                Workshops.Add(w);

            SelectedWorkshop = null;
            StatusMessage = $"Завантажено {loaded.Count} майстерень";
        }
        catch (FileNotFoundException ex)
        {
            MessageBox.Show(ex.Message, "Файл не знайдено", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Помилка завантаження", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    /// <summary>
    /// Оновлює текстовий блок ToString() після змін у майстерні.
    /// DataGrid і сума в ListBox оновлюються автоматично через ObservableCollection.
    /// </summary>
    public void RefreshWorkshopDetails()
    {
        OnPropertyChanged(nameof(SelectedWorkshopDetails));
    }

    // ── INotifyPropertyChanged ───────────────────────────────────────────────
    public event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged([CallerMemberName] string? name = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
