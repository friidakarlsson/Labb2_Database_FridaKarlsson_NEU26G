using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using Labb2_Database_FridaKarlsson_NEU26G.Models;
using Labb2_Database_FridaKarlsson_NEU26G.Services;
using System.Collections.ObjectModel;
using System.Windows;


namespace Labb2_Database_FridaKarlsson_NEU26G.ViewModels;

public partial class BooksViewModel : ObservableObject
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
    private DateTime? _releaseDate;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsNewbook))]
    private Böcker? _selectedBook;

    [ObservableProperty]
    private ObservableCollection<Författare> _selectedAuthors = new ObservableCollection<Författare>();

    [ObservableProperty]
    private string _bookSearch = string.Empty;
    private List<Böcker> _allBooks = new List<Böcker>();
    public bool IsNewbook { get => SelectedBook == null; }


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
            ReleaseDate = value.Utgivningsdatum?.ToDateTime(TimeOnly.MinValue);
        }
        else
        {
            ClearBookInputFields();
        }
    }

    partial void OnBookSearchChanged(string value)
    {
        Books.Clear();

        foreach(var book in _allBooks)
        {
            if (book.Titel.Contains(value, StringComparison.OrdinalIgnoreCase) || book.Isbn13.Contains(value, StringComparison.OrdinalIgnoreCase))
            {
                Books.Add(book);
            }
        }
    }

    private async Task AddBookAsync()
    {
        decimal.TryParse(Price, out decimal pris);

        var newBook = new Böcker() { Isbn13 = Isbn13, Titel = Title, Språk = Language, Pris = pris, Utgivningsdatum = ReleaseDate.HasValue ? DateOnly.FromDateTime(ReleaseDate.Value) : null, Författars = SelectedAuthors.ToList() };

        try
        {
            await _bookService.AddBookAsync(newBook);
            await LoadAllBooksAsync();
            WeakReferenceMessenger.Default.Send(new StatusMessage($"Boken {newBook.Titel} har lagts till."));
            ClearBookInputFields();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Boken gick inte att lägga till: {ex.Message}");
        }
    }

    private async Task UpdateBookAsync()
    {
        if (SelectedBook == null)
        {
            MessageBox.Show("Du måste välja en bok.");
            return;
        }

        decimal.TryParse(Price, out decimal pris);


        var bookToUpdate = new Böcker() { Isbn13 = SelectedBook.Isbn13, Titel = Title, Språk = Language, Pris = pris, Utgivningsdatum = ReleaseDate.HasValue ? DateOnly.FromDateTime(ReleaseDate.Value) : null, Författars = SelectedAuthors.ToList() };

        try
        {
            await _bookService.UpdateBookAsync(bookToUpdate);
            await LoadAllBooksAsync();
            WeakReferenceMessenger.Default.Send(new StatusMessage($"Boken {bookToUpdate.Titel} har uppdaterats."));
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

        if (MessageBox.Show($"Är du säker på att du vill ta bort {SelectedBook.Titel}?", "Bekräfta borttagning", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes) return;

        try
        {
            string removedBookTitle = SelectedBook.Titel;
            await _bookService.RemoveBookAsync(SelectedBook);
            await LoadAllBooksAsync();
            WeakReferenceMessenger.Default.Send(new StatusMessage($"Boken {removedBookTitle} har raderats."));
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
        BookSearch = string.Empty;
        Books.Clear();
        Authors.Clear();
        _allBooks.Clear();

        try
        {
            var books = await _bookService.GetAllBooksAsync();
            var authors = await _authorService.GetAllAuthorsAsync();

            foreach (var book in books)
            {
                Books.Add(book);
                _allBooks.Add(book);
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

    public async Task ReloadAuthorsAsync()
    {
        var selectedIds = SelectedAuthors.Select(a => a.Id).ToList();
        Authors.Clear();

        try
        {
            var authors = await _authorService.GetAllAuthorsAsync();

            foreach (var author in authors)
            {
                Authors.Add(author);

                if (selectedIds.Contains(author.Id))
                {
                    SelectedAuthors.Add(author);
                }

            }

            var newAuthor = Authors.OrderByDescending(a => a.Id).FirstOrDefault();
            if (newAuthor != null)
            {
                SelectedAuthors.Add(newAuthor);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Kunde ej ladda författare: {ex.Message}");
        }
    }
    

    [RelayCommand]
    private async Task SaveBookAsync()
    {
        string savedIsbn = Isbn13;

        if(SelectedBook == null)
        {
            await AddBookAsync();
        }
        else
        {
            await UpdateBookAsync();
        }

        SelectedBook = Books.FirstOrDefault(b => b.Isbn13 == savedIsbn);
    }

    [RelayCommand]
    private void ClearForm()
    {
        SelectedBook = null;
        
        ClearBookInputFields();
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
