using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;
using LumberApp.Models;

namespace LumberApp.Services;

/// <summary>
/// Сервіс збереження та завантаження списку майстерень у/з JSON-файлу
/// </summary>
public static class StorageService
{
    // ── налаштування серіалізатора ─────────────────────────────────────────────
    private static readonly JsonSerializerOptions _options = new()
    {
        WriteIndented         = true,
        Converters            = { new JsonStringEnumConverter() },
        PropertyNameCaseInsensitive = true
    };

    // ── збереження ────────────────────────────────────────────────────────────

    /// <summary>
    /// Зберігає список майстерень у JSON-файл за вказаним шляхом.
    /// </summary>
    /// <exception cref="IOException">Якщо не вдалося записати файл</exception>
    public static void Save(IEnumerable<Workshop> workshops, string filePath)
    {
        try
        {
            string json = JsonSerializer.Serialize(workshops, _options);
            File.WriteAllText(filePath, json);
        }
        catch (Exception ex)
        {
            throw new IOException($"Помилка збереження файлу: {ex.Message}", ex);
        }
    }

    // ── завантаження ──────────────────────────────────────────────────────────

    /// <summary>
    /// Завантажує список майстерень із JSON-файлу.
    /// Після завантаження синхронізує статичний лічильник Workshop.Count.
    /// </summary>
    /// <exception cref="FileNotFoundException">Якщо файл не знайдено</exception>
    /// <exception cref="JsonException">Якщо дані у файлі некоректні</exception>
    public static List<Workshop> Load(string filePath)
    {
        if (!File.Exists(filePath))
            throw new FileNotFoundException($"Файл не знайдено: {filePath}");

        string json = File.ReadAllText(filePath);

        if (string.IsNullOrWhiteSpace(json))
            throw new JsonException("Файл порожній або містить некоректні дані.");

        List<Workshop>? workshops;
        try
        {
            workshops = JsonSerializer.Deserialize<List<Workshop>>(json, _options);
        }
        catch (JsonException ex)
        {
            throw new JsonException($"Помилка читання JSON: {ex.Message}", ex);
        }

        if (workshops == null || workshops.Count == 0)
            return new List<Workshop>();

        // Відновлюємо статичний лічильник після десеріалізації,
        // щоб нові майстерні отримували коректний порядковий номер
        Workshop.Count = workshops.Max(w => w.Id);

        return workshops;
    }
}
