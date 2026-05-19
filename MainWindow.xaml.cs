using System.Windows;
using LumberApp.Models;
using LumberApp.ViewModels;
using LumberApp.Views;

namespace LumberApp;

/// <summary>
/// Code-behind головного вікна.
/// Підписується на подію RequestAddLumber з ViewModel
/// та відкриває діалоговий вікон.
/// </summary>
public partial class MainWindow : Window
{
    private readonly MainViewModel _vm;

    public MainWindow()
    {
        InitializeComponent();

        // Отримуємо ViewModel, призначений у XAML
        _vm = (MainViewModel)DataContext;

        // Підписуємось на запит відкриття діалогу додавання пиломатеріалу
        _vm.RequestAddLumber += OnRequestAddLumber;
        _vm.RequestEditLumber += OnRequestEditLumber;
    }

    /// <summary>
    /// Відкриває діалог і передає результат у ViewModel
    /// </summary>
    private void OnRequestAddLumber()
    {
        var dialog = new AddLumberDialog
        {
            Owner = this
        };

        if (dialog.ShowDialog() == true && dialog.Result != null)
        {
            _vm.CommitLumber(dialog.Result);
        }
    }

    /// <summary>
    /// Відкриває діалог редагування обраного пиломатеріалу
    /// </summary>
    private void OnRequestEditLumber(Lumber lumber)
    {
        var dialog = new AddLumberDialog(lumber)
        {
            Owner = this
        };

        if (dialog.ShowDialog() == true && dialog.Result != null)
        {
            _vm.CommitLumberEdit(lumber, dialog.Result);
        }
    }
}
