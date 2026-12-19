using Labb2_Database_FridaKarlsson_NEU26G.ViewModels;
using System.Windows;
using System.Windows.Controls;


namespace Labb2_Database_FridaKarlsson_NEU26G.Views;

/// <summary>
/// Interaction logic for InventoryView.xaml
/// </summary>
public partial class InventoryView : UserControl
{
    private readonly InventoryViewModel _inventoryViewModel; 
    public InventoryView()
    {
        InitializeComponent();

        DataContext = _inventoryViewModel = new InventoryViewModel();

        Loaded += InventoryView_Loaded;
    }

    private async void InventoryView_Loaded(object sender, RoutedEventArgs e)
    {
        await _inventoryViewModel.LoadDataCommand.ExecuteAsync(null);
    }

    private void DataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (sender is DataGrid grid && grid.SelectedItem != null)
        {
            QuantityTextbox.Focus();
            QuantityTextbox.CaretIndex = QuantityTextbox.Text.Length;
            grid.ScrollIntoView(grid.SelectedItem);
        }
    }
}
