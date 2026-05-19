using System;
using System.Collections.Generic;
using LumberApp.Models;

namespace LumberApp.ViewModels;

/// <summary>
/// ViewModel для діалогу додавання пиломатеріалу
/// </summary>
public class AddLumberViewModel
{
    // ── поля форми ──────────────────────────────────────────────────────────

    // Wood fields
    public string Species  { get; set; } = "Сосна";
    public int    Humidity { get; set; } = 12;
    public int    Density  { get; set; } = 500;

    // Lumber fields
    public SawingOption SawingOption  { get; set; } = SawingOption.Брус;
    public DateTime     DeliveryDate  { get; set; } = DateTime.Today;
    public int          Marking       { get; set; } = 1;
    public int          Quantity      { get; set; } = 10;
    public decimal      UnitCost      { get; set; } = 150.00m;

    public AddLumberViewModel()
    {
    }

    public AddLumberViewModel(Lumber lumber)
    {
        Species       = lumber.Wood.Species;
        Humidity      = lumber.Wood.Humidity;
        Density       = lumber.Wood.Density;
        SawingOption  = lumber.SawingOption;
        DeliveryDate  = lumber.DeliveryDate;
        Marking       = lumber.Marking;
        Quantity      = lumber.Quantity;
        UnitCost      = lumber.UnitCost;
    }

    // ── список варіантів для ComboBox ────────────────────────────────────────
    public IEnumerable<SawingOption> SawingOptions =>
        Enum.GetValues<SawingOption>();

    // ── побудова об'єкту ─────────────────────────────────────────────────────

    /// <summary>Будує об'єкт Lumber з введених даних</summary>
    public Lumber BuildLumber()
    {
        var wood = new Wood(Species, Humidity, Density);
        return new Lumber(wood, SawingOption, DeliveryDate, Marking, Quantity, UnitCost);
    }

    /// <summary>Перевіряє валідність введених даних</summary>
    public (bool isValid, string error) Validate()
    {
        if (string.IsNullOrWhiteSpace(Species))
            return (false, "Вкажіть породу дерева.");
        if (Humidity < 0 || Humidity > 100)
            return (false, "Вологість має бути від 0 до 100.");
        if (Density <= 0)
            return (false, "Щільність має бути більше 0.");
        if (Quantity <= 0)
            return (false, "Кількість має бути більше 0.");
        if (UnitCost <= 0)
            return (false, "Вартість має бути більше 0.");
        return (true, string.Empty);
    }
}
