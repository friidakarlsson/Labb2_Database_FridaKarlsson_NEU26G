using Labb2_Database_FridaKarlsson_NEU26G.ViewModels;
using System.Windows.Controls;
using System.Windows;
using System.ComponentModel;
using System.Collections.Specialized;
using Labb2_Database_FridaKarlsson_NEU26G.Services;
using Labb2_Database_FridaKarlsson_NEU26G.Models;


namespace Labb2_Database_FridaKarlsson_NEU26G.Views;

/// <summary>
/// Interaction logic for BöckerView.xaml
/// </summary>
public partial class BöckerView : UserControl
{
    private readonly BooksViewModel _booksViewModel;

    private bool _isSyncing = false;
    public BöckerView()
    {
        InitializeComponent();

        DataContext = _booksViewModel = new BooksViewModel();

        _booksViewModel.SelectedAuthors.CollectionChanged += SelectedAuthors_CollectionChanged;

        Loaded += BöckerView_Loaded;
    }


    private void SelectedAuthors_CollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        if (_isSyncing) return;

        _isSyncing = true;
        AuthorListBox.SelectedItems.Clear();

        foreach (Författare author in _booksViewModel.SelectedAuthors)
        {
            AuthorListBox.SelectedItems.Add(author);
        }

        if(_booksViewModel.SelectedAuthors.Count > 0)
        {
            AuthorListBox.ScrollIntoView(_booksViewModel.SelectedAuthors[0]);
        }
        else if (AuthorListBox.Items.Count > 0)
        {
            AuthorListBox.ScrollIntoView(AuthorListBox.Items[0]);
        }

        _isSyncing = false;
    }

    private async void BöckerView_Loaded(object sender, RoutedEventArgs e)
    {
        await _booksViewModel.LoadAllBooksCommand.ExecuteAsync(null);
    }

    private void AuthorListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_isSyncing) return;

        _isSyncing = true;
        _booksViewModel.SelectedAuthors.Clear();

        foreach (Författare author in AuthorListBox.SelectedItems)
        {
            _booksViewModel.SelectedAuthors.Add(author);
        }

        _isSyncing = false;
    }

    private void NewBookButton_Click(object sender, RoutedEventArgs e)
    {
        IsbnTextBox.Focus();
        ReleaseDatePicker.DisplayDate = DateTime.Today;

        if (AuthorListBox.Items.Count > 0)
        {
            AuthorListBox.ScrollIntoView(AuthorListBox.Items[0]);
        }
    }

    private async void AddAuthorButton_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new AddAuthorWindow { Owner = Window.GetWindow(this) };

        if (dialog.ShowDialog() == true)
        {
            await _booksViewModel.ReloadAuthorsAsync();
        }
    }

    private void BooksDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (BooksDataGrid.SelectedItem != null)
        {
            BooksDataGrid.ScrollIntoView(BooksDataGrid.SelectedItem);
        }
    }
}
