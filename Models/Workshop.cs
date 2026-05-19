using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json.Serialization;

namespace LumberApp.Models;

/// <summary>
/// Клас «Майстерня» — зберігає список отриманих пиломатеріалів
/// та надає методи для роботи з ними.
/// Реалізує INotifyPropertyChanged, щоб WPF-binding оновлювався в реальному часі.
/// </summary>
public class Workshop : INotifyPropertyChanged
{
    // ── статичне поле: лічильник об'єктів ─────────────────────────────────────
    private static int _count = 0;

    /// <summary>Кількість створених майстерень (статична)</summary>
    [JsonIgnore]
    public static int Count
    {
        get => _count;
        set => _count = value; // потрібно для відновлення після десеріалізації
    }

    // ── закриті поля ──────────────────────────────────────────────────────────
    private int _id;                              // порядковий номер майстерні
    private ObservableCollection<Lumber> _lumberList; // список пиломатеріалів

    // ── конструктори ──────────────────────────────────────────────────────────

    /// <summary>
    /// Конструктор без параметрів (потрібен для System.Text.Json).
    /// НЕ збільшує лічильник — це робить основний конструктор.
    /// </summary>
    [JsonConstructor]
    public Workshop()
    {
        _id         = 0;
        _lumberList = new ObservableCollection<Lumber>();
        // Підписуємось на зміни колекції, щоб перераховувати TotalCost
        _lumberList.CollectionChanged += OnLumberListChanged;
    }

    /// <summary>Основний конструктор — автоматично привласнює номер</summary>
    public Workshop(bool autoIncrement = true)
    {
        if (autoIncrement)
        {
            _count++;
            _id = _count;
        }
        _lumberList = new ObservableCollection<Lumber>();
        _lumberList.CollectionChanged += OnLumberListChanged;
    }

    // ── обробник змін колекції ────────────────────────────────────────────────

    /// <summary>
    /// Викликається щоразу, коли додається або видаляється елемент.
    /// Повідомляє WPF що TotalCost змінилась.
    /// </summary>
    private void OnLumberListChanged(object? sender, NotifyCollectionChangedEventArgs e)
        => OnPropertyChanged(nameof(TotalCost));

    // ── публічні властивості ──────────────────────────────────────────────────

    /// <summary>Порядковий номер майстерні</summary>
    [JsonPropertyName("id")]
    public int Id
    {
        get => _id;
        set => _id = value;
    }

    /// <summary>
    /// Список пиломатеріалів.
    /// При десеріалізації з JSON сетер замінює колекцію і переприєднує подію.
    /// </summary>
    [JsonPropertyName("lumberList")]
    public ObservableCollection<Lumber> LumberList
    {
        get => _lumberList;
        set
        {
            // Відписуємось від старої колекції
            if (_lumberList != null)
                _lumberList.CollectionChanged -= OnLumberListChanged;

            _lumberList = value ?? new ObservableCollection<Lumber>();

            // Підписуємось на нову
            _lumberList.CollectionChanged += OnLumberListChanged;

            OnPropertyChanged();
            OnPropertyChanged(nameof(TotalCost));
        }
    }

    // ── методи ────────────────────────────────────────────────────────────────

    /// <summary>
    /// Змінює кількість конкретного пиломатеріалу у списку.
    /// </summary>
    /// <param name="lumber">Об'єкт пиломатеріалу, кількість якого треба змінити</param>
    /// <param name="newQuantity">Нова кількість</param>
    public void ChangeQuantity(Lumber lumber, int newQuantity)
    {
        var item = _lumberList.FirstOrDefault(l => l == lumber);
        if (item != null)
            item.Quantity = newQuantity;
    }

    /// <summary>Додає пиломатеріал до майстерні</summary>
    public void AddLumber(Lumber lumber) => _lumberList.Add(lumber);

    /// <summary>Видаляє пиломатеріал зі списку</summary>
    public bool RemoveLumber(Lumber lumber) => _lumberList.Remove(lumber);

    /// <summary>Сумарна вартість усіх пиломатеріалів</summary>
    [JsonIgnore]
    public decimal TotalCost => _lumberList.Sum(l => l.TotalCost);

    // ── INotifyPropertyChanged ────────────────────────────────────────────────
    public event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged([CallerMemberName] string? name = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

    /// <summary>
    /// Повна інформація про майстерню та всі її пиломатеріали
    /// </summary>
    public override string ToString()
    {
        var sb = new StringBuilder();
        sb.AppendLine($"=== Майстерня №{_id} ===");
        sb.AppendLine($"Кількість позицій: {_lumberList.Count}");
        sb.AppendLine($"Загальна вартість: {TotalCost:F2} грн");

        if (_lumberList.Count == 0)
        {
            sb.AppendLine("  (список пиломатеріалів порожній)");
        }
        else
        {
            foreach (var lumber in _lumberList)
                sb.AppendLine($"  • {lumber}");
        }

        return sb.ToString();
    }

    /// <summary>
    /// Скорочена інформація: номер майстерні + сумарна вартість
    /// </summary>
    public string ToShortString() =>
        $"Майстерня №{_id}  |  Загальна вартість: {TotalCost:F2} грн";
}
