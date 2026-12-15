using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Labb2_Database_FridaKarlsson_NEU26G.Models;
using Labb2_Database_FridaKarlsson_NEU26G.Services;
using System.Collections.ObjectModel;
using System.Windows;


namespace Labb2_Database_FridaKarlsson_NEU26G.ViewModels;

partial public class BooksViewModel : ObservableObject
{
    private readonly BookService _bookService;
    private readonly AuthorService _authorService;

    public BooksViewModel()
    {
        _bookService = new BookService();
        _authorService = new AuthorService();
    }

    [ObservableProperty]
    private ObservableCollection<Böcker> _books = new ObservableCollection<Böcker>();

    [ObservableProperty]
    private ObservableCollection<Författare> _authors = new ObservableCollection<Författare>();

    [ObservableProperty]
    private string _isbn13  = string.Empty;

    [ObservableProperty]
    private string _title = string.Empty;

    [ObservableProperty]
    private string? _language;

    [ObservableProperty]
    private string _price = string.Empty;

    [ObservableProperty]
    private DateOnly? _releaseDate;

    [ObservableProperty]
    private Böcker? _selectedBook;

    [ObservableProperty]
    private ObservableCollection<Författare> _selectedAuthors = new ObservableCollection<Författare>();


    partial void OnSelectedBookChanged(Böcker? value)
    {
        if (value != null)
        {
            SelectedAuthors.Clear();

            foreach(Författare author in value.Författars)
            {
                var matchingAuthor = Authors.FirstOrDefault(f => f.Id == author.Id);
                if (matchingAuthor != null)
                {
                    SelectedAuthors.Add(matchingAuthor);
                }
            }

            Isbn13 = value.Isbn13;
            Title = value.Titel;
            Language = value.Språk;
            Price = value.Pris.ToString();
            ReleaseDate = value.Utgivningsdatum;
        }
        else
        {
            ClearBookInputFields();
        }
    }

    [RelayCommand]
    private async Task AddBookAsync()
    { 
        if (!decimal.TryParse(Price, out decimal pris) || pris <= 0)
        {
            MessageBox.Show("Priset måste vara ett giltigt positivt tal.");
            return;
        }

        var newBook = new Böcker() { Isbn13 = Isbn13, Titel = Title, Språk = Language, Pris = pris, Utgivningsdatum = ReleaseDate, Författars = SelectedAuthors.ToList() };

        try
        {
            await _bookService.AddBookAsync(newBook);
            await LoadAllBooksAsync();
            ClearBookInputFields();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Boken gick inte att lägga till: {ex.Message}");
        }
    }

    [RelayCommand]
    private async Task UpdateBookAsync()
    {
        if (SelectedBook == null)
        {
            MessageBox.Show("Du måste välja en bok.");
            return;
        }

        if (!decimal.TryParse(Price, out decimal pris) || pris <= 0)
        {
            MessageBox.Show("Priset måste vara ett giltigt positivt tal.");
            return;
        }

        var bookToUpdate = new Böcker() { Isbn13 = SelectedBook.Isbn13, Titel = Title, Språk = Language, Pris = pris, Utgivningsdatum = ReleaseDate, Författars = SelectedAuthors.ToList() };

        try
        {
            await _bookService.UpdateBookAsync(bookToUpdate);
            await LoadAllBooksAsync();
            ClearBookInputFields();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Boken gick inte uppdatera: {ex.Message}");
        }
    }

    [RelayCommand]
    private async Task RemoveBookAsync()
    {
        if (SelectedBook == null)
        {
            MessageBox.Show("Du måste välja en bok");
            return;
        }

        try
        {
            await _bookService.RemoveBookAsync(SelectedBook);
            await LoadAllBooksAsync();
            ClearBookInputFields();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Boken gick inte ta bort: {ex.Message}");
        }
    }

    [RelayCommand]
    private async Task LoadAllBooksAsync()
    {
        Books.Clear();
        Authors.Clear();

        try
        {
            var books = await _bookService.GetAllBooksAsync();
            var authors = await _authorService.GetAllAuthorsAsync();

            foreach (var book in books)
            {
                Books.Add(book);
            }

            foreach (var author in authors)
            {
                Authors.Add(author);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Kunde ej hämta böcker från databasen: {ex.Message}");
        }

    }


    private void ClearBookInputFields()
    {
        Isbn13 = string.Empty;
        Title = string.Empty;
        Language = string.Empty;
        Price = string.Empty;
        ReleaseDate = null;
        SelectedAuthors.Clear();
    }
}
