using System;
using System.Windows;
using LumberApp.Models;
using LumberApp.ViewModels;

namespace LumberApp.Views;

/// <summary>
/// Code-behind діалогу додавання пиломатеріалу
/// </summary>
public partial class AddLumberDialog : Window
{
    private readonly AddLumberViewModel _vm;

    /// <summary>Результуючий об'єкт Lumber (null якщо скасовано)</summary>
    public Lumber? Result { get; private set; }

    public AddLumberDialog() : this(new AddLumberViewModel(), false)
    {
    }

    public AddLumberDialog(Lumber lumber) : this(new AddLumberViewModel(lumber), true)
    {
    }

    private AddLumberDialog(AddLumberViewModel viewModel, bool isEditMode)
    {
        _vm = viewModel;
        InitializeComponent();

        if (isEditMode)
        {
            Title = "Редагувати пиломатеріал";
            TbDialogTitle.Text = "🪵 Редагування пиломатеріалу";
            BtnOk.Content = "Зберегти";
        }

        // Заповнюємо ComboBox варіантами розпилювання
        CbSawing.ItemsSource    = _vm.SawingOptions;
        CbSawing.SelectedItem   = _vm.SawingOption;

        // Значення за замовчуванням
        TbSpecies.Text  = _vm.Species;
        TbHumidity.Text = _vm.Humidity.ToString();
        TbDensity.Text  = _vm.Density.ToString();
        TbMarking.Text  = _vm.Marking.ToString();
        TbQuantity.Text = _vm.Quantity.ToString();
        TbUnitCost.Text = _vm.UnitCost.ToString("F2");
        DpDelivery.SelectedDate = _vm.DeliveryDate;
    }

    // ── обробники кнопок ─────────────────────────────────────────────────────

    private void OkClick(object sender, RoutedEventArgs e)
    {
        // Зчитуємо дані з форми
        if (!TryParseForm(out string parseError))
        {
            ShowError(parseError);
            return;
        }

        // Перевіряємо валідність
        var (isValid, validError) = _vm.Validate();
        if (!isValid)
        {
            ShowError(validError);
            return;
        }

        Result = _vm.BuildLumber();
        DialogResult = true;
    }

    private void CancelClick(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
    }

    // ── парсинг полів форми ──────────────────────────────────────────────────

    private bool TryParseForm(out string error)
    {
        error = string.Empty;

        _vm.Species      = TbSpecies.Text.Trim();
        _vm.SawingOption = (SawingOption)(CbSawing.SelectedItem ?? SawingOption.Брус);
        _vm.DeliveryDate = DpDelivery.SelectedDate ?? DateTime.Today;

        if (!int.TryParse(TbHumidity.Text, out int humidity))
        { error = "Вологість — ціле число."; return false; }

        if (!int.TryParse(TbDensity.Text, out int density))
        { error = "Щільність — ціле число."; return false; }

        if (!int.TryParse(TbMarking.Text, out int marking))
        { error = "Маркування — ціле число."; return false; }

        if (!int.TryParse(TbQuantity.Text, out int quantity))
        { error = "Кількість — ціле число."; return false; }

        if (!decimal.TryParse(TbUnitCost.Text.Replace(',', '.'),
                               System.Globalization.NumberStyles.Any,
                               System.Globalization.CultureInfo.InvariantCulture,
                               out decimal unitCost))
        { error = "Ціна — число (наприклад 150.50)."; return false; }

        _vm.Humidity = humidity;
        _vm.Density  = density;
        _vm.Marking  = marking;
        _vm.Quantity = quantity;
        _vm.UnitCost = unitCost;

        return true;
    }

    private void ShowError(string message)
    {
        TbError.Text       = message;
        TbError.Visibility = Visibility.Visible;
    }
}
