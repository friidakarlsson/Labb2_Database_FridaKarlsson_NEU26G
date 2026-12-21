using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Messaging;
using Labb2_Database_FridaKarlsson_NEU26G.Models;
using Labb2_Database_FridaKarlsson_NEU26G.Services;
using CommunityToolkit.Mvvm.Input;
using System.Windows;
using System.Collections.ObjectModel;


namespace Labb2_Database_FridaKarlsson_NEU26G.ViewModels;

public partial class InventoryViewModel : ObservableObject
{
    private readonly StoreService _storeService;
    private readonly InventoryService _inventoryService;
    private readonly BookService _bookService; 

    public InventoryViewModel()
    {
        _storeService = new StoreService();
        _inventoryService = new InventoryService();
        _bookService = new BookService();
    }

    [ObservableProperty]
    private ObservableCollection<Butiker> _stores = new ObservableCollection<Butiker>();

    [ObservableProperty]
    private ObservableCollection<Lagersaldo> _inventory = new ObservableCollection<Lagersaldo>();

    [ObservableProperty]
    private ObservableCollection<Böcker> _books = new ObservableCollection<Böcker>();

    [ObservableProperty]
    private Butiker? _selectedStore;

    [ObservableProperty]
    private Lagersaldo? _selectedInventory;

    [ObservableProperty]
    private Böcker? _selectedBook;

    [ObservableProperty]
    private string _selectedNumber = "1";


    partial void OnSelectedStoreChanged(Butiker? value)
    {
        _ = LoadInventoryAsync();
    }

    partial void OnSelectedInventoryChanged(Lagersaldo? value)
    {
        if (value != null)
        {
            SelectedBook = Books.FirstOrDefault(b => b.Isbn13 == value.Isbn);
            SelectedNumber = value.Antal.ToString();
        }
        else
        {
            ClearStockInputFields();
        }
    }

    partial void OnSelectedBookChanged(Böcker? value)
    {
        if(value != null)
        {
            SelectedInventory = Inventory.FirstOrDefault(i => i.Isbn == value.Isbn13);
        }
    }

    [RelayCommand]
    private async Task AddStockAsync()
    {
        int number = 0;

        if (SelectedBook == null)
        {
            MessageBox.Show("Du måste välja en bok.");
            return;
        }

        if (!TryValidateStockInput(ref number)) return;

        try
        {
            string booktitle = SelectedBook.Titel;

            await _inventoryService.AddOrUpdateStockAsync(SelectedStore!.ButikId, SelectedBook.Isbn13, number);
            await LoadInventoryAsync();
            WeakReferenceMessenger.Default.Send(new StatusMessage($"Lade till {number} exemplar av {booktitle}."));
            ClearStockInputFields();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Boken gick inte att lägga till i lagersaldo: {ex.Message}");
        }
    }

    [RelayCommand]
    private async Task RemoveStockAsync()
    {
        int number = 0;

        if (SelectedBook == null)
        {
            MessageBox.Show("Du måste välja en bok.");
            return;
        }

        if (!TryValidateStockInput(ref number)) return;

        if (MessageBox.Show($"Är du säker på att du vill ta bort {SelectedNumber} exemplar av {SelectedBook.Titel}?", "Bekräfta borttagning", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes) return;

        try
        {
            string booktitle = SelectedBook.Titel;
            await _inventoryService.RemoveStockAsync(SelectedStore!.ButikId, SelectedBook.Isbn13, number);
            await LoadInventoryAsync();
            WeakReferenceMessenger.Default.Send(new StatusMessage($"Tog bort {number} exemplar av {booktitle}."));
            ClearStockInputFields();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Boken gick inte ta bort från lagersaldot: {ex.Message}");
        }
    }

    [RelayCommand]
    private async Task LoadDataAsync()
    {
        try
        {
            int? activeStoreId = SelectedStore?.ButikId;

            var allStores = await _storeService.GetAllStoresAsync();
            var allBooks = await _bookService.GetAllBooksAsync();

            Stores.Clear();
            Books.Clear();

            foreach (var store in allStores)
            {
                Stores.Add(store);
            }

            foreach (var book in allBooks)
            {
                Books.Add(book);
            }

            if(activeStoreId.HasValue)
            {
                SelectedStore = Stores.FirstOrDefault(s => s.ButikId == activeStoreId);
            }
            else
            {
                SelectedStore = Stores.FirstOrDefault();
            }

        }
        catch (Exception ex)
        {
            MessageBox.Show($"Kunde ej hämta data från databasen: {ex.Message}");
        }        
    }

    private bool TryValidateStockInput(ref int number)
    {
        if (SelectedStore == null)
        {
            MessageBox.Show("Du måste välja en butik.");
            return false;
        }

        if (int.TryParse(SelectedNumber, out number) == false)
        {
            MessageBox.Show("Antal är angivet i fel format.");
            return false;
        }

        if (number <= 0)
        {
            MessageBox.Show("Antal kan inte vara 0 eller negativt.");
            return false;
        }
        return true;
    }

    private async Task LoadInventoryAsync()
    {
        Inventory.Clear();

        if (SelectedStore == null) return;

        try
        {
            var inventories = await _inventoryService.GetInventoryByStoreAsync(SelectedStore.ButikId);

            foreach (var inventory in inventories)
            {
                Inventory.Add(inventory);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Kunde ej hämta data från databasen: {ex.Message}");
        }
    }

    private void ClearStockInputFields()
    {
        SelectedBook = null;
        SelectedNumber = "1";
        SelectedInventory = null;
    }

}
