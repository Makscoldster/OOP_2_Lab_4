using System;
using System.Text.Json.Serialization;

namespace LumberApp.Models;

/// <summary>
/// Клас «Пиломатеріал» — описує конкретну партію деревини на складі майстерні
/// </summary>
public class Lumber
{
    // ── закриті поля ──────────────────────────────────────────────────────────
    private Wood          _wood;          // деревина
    private SawingOption  _sawingOption;  // варіант розпилювання
    private DateTime      _deliveryDate;  // дата поставки
    private int           _marking;       // маркування
    private int           _quantity;      // кількість (шт.)
    private decimal       _unitCost;      // вартість за одиницю (грн)

    // ── конструктори ──────────────────────────────────────────────────────────

    /// <summary>Конструктор без параметрів (потрібен для System.Text.Json)</summary>
    public Lumber()
    {
        _wood         = new Wood();
        _sawingOption = SawingOption.Брус;
        _deliveryDate = DateTime.Today;
        _marking      = 0;
        _quantity     = 0;
        _unitCost     = 0m;
    }

    /// <summary>Основний конструктор</summary>
    public Lumber(Wood wood, SawingOption sawingOption, DateTime deliveryDate,
                  int marking, int quantity, decimal unitCost)
    {
        _wood         = wood;
        _sawingOption = sawingOption;
        _deliveryDate = deliveryDate;
        _marking      = marking;
        _quantity     = quantity;
        _unitCost     = unitCost;
    }

    // ── публічні властивості ──────────────────────────────────────────────────

    /// <summary>Деревина</summary>
    [JsonPropertyName("wood")]
    public Wood Wood
    {
        get => _wood;
        set => _wood = value;
    }

    /// <summary>Варіант розпилювання</summary>
    [JsonPropertyName("sawingOption")]
    public SawingOption SawingOption
    {
        get => _sawingOption;
        set => _sawingOption = value;
    }

    /// <summary>Дата поставки</summary>
    [JsonPropertyName("deliveryDate")]
    public DateTime DeliveryDate
    {
        get => _deliveryDate;
        set => _deliveryDate = value;
    }

    /// <summary>Маркування</summary>
    [JsonPropertyName("marking")]
    public int Marking
    {
        get => _marking;
        set => _marking = value;
    }

    /// <summary>Кількість одиниць</summary>
    [JsonPropertyName("quantity")]
    public int Quantity
    {
        get => _quantity;
        set => _quantity = value;
    }

    /// <summary>Вартість за одиницю (грн)</summary>
    [JsonPropertyName("unitCost")]
    public decimal UnitCost
    {
        get => _unitCost;
        set => _unitCost = value;
    }

    /// <summary>Загальна вартість партії</summary>
    [JsonIgnore]
    public decimal TotalCost => _quantity * _unitCost;

    // ── перевизначення ToString ───────────────────────────────────────────────
    public override string ToString() =>
        $"[{_sawingOption}] {_wood.Species} | " +
        $"Дата: {_deliveryDate:dd.MM.yyyy} | " +
        $"Марк.: {_marking} | " +
        $"Кільк.: {_quantity} | " +
        $"Ціна: {_unitCost:F2} грн | " +
        $"Сума: {TotalCost:F2} грн";
}
