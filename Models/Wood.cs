using System.Text.Json.Serialization;

namespace LumberApp.Models;

/// <summary>
/// Клас «Деревина» — описує породу та фізичні характеристики деревини
/// </summary>
public class Wood
{
    // ── закриті поля ──────────────────────────────────────────────────────────
    private string _species;   // порода дерева
    private int    _humidity;  // вологість (%)
    private int    _density;   // щільність (кг/м³)

    // ── конструктори ──────────────────────────────────────────────────────────

    /// <summary>Конструктор без параметрів (потрібен для System.Text.Json)</summary>
    public Wood()
    {
        _species  = string.Empty;
        _humidity = 0;
        _density  = 0;
    }

    /// <summary>Основний конструктор</summary>
    public Wood(string species, int humidity, int density)
    {
        _species  = species;
        _humidity = humidity;
        _density  = density;
    }

    // ── публічні властивості ──────────────────────────────────────────────────

    /// <summary>Порода дерева</summary>
    [JsonPropertyName("species")]
    public string Species
    {
        get => _species;
        set => _species = value;
    }

    /// <summary>Вологість деревини (%)</summary>
    [JsonPropertyName("humidity")]
    public int Humidity
    {
        get => _humidity;
        set => _humidity = value;
    }

    /// <summary>Щільність деревини (кг/м³)</summary>
    [JsonPropertyName("density")]
    public int Density
    {
        get => _density;
        set => _density = value;
    }

    // ── перевизначення ToString ───────────────────────────────────────────────
    public override string ToString() =>
        $"Порода: {_species}, Вологість: {_humidity}%, Щільність: {_density} кг/м³";
}
