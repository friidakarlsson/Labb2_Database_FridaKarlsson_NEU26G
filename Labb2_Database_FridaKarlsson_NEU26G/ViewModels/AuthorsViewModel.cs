using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using Labb2_Database_FridaKarlsson_NEU26G.Models;
using Labb2_Database_FridaKarlsson_NEU26G.Services;
using System.Collections.ObjectModel;
using System.Windows;

namespace Labb2_Database_FridaKarlsson_NEU26G.ViewModels;

public partial class AuthorsViewModel : ObservableObject
{
    private readonly AuthorService _authorService;

    public AuthorsViewModel()
    {
        _authorService = new AuthorService();
    }

    [ObservableProperty]
    private ObservableCollection<Författare> _authors = new ObservableCollection<Författare>();

    [ObservableProperty]
    private Författare? _selectedAuthor;

    [ObservableProperty]
    private string _authorFirstname = string.Empty;

    [ObservableProperty]
    private string _authorLastname = string.Empty;

    [ObservableProperty]
    private DateTime? _authorBirthDay;

    [ObservableProperty]
    private string _authorSearch = string.Empty;
    private List<Författare> _allAuthors = new List<Författare>();
    public Action? OnAuthorSaved { get; set; }

    partial void OnSelectedAuthorChanged(Författare? value)
    {
        if (value != null)
        {
            AuthorFirstname = value.Förnamn;
            AuthorLastname = value.Efternamn;
            AuthorBirthDay = value.Födelsedatum?.ToDateTime(TimeOnly.MinValue);
        }
        else
        {
            ClearAuthorInputFields();
        }
    }

    partial void OnAuthorSearchChanged(string value)
    {
        Authors.Clear();

        foreach (var author in _allAuthors)
        {
            if (author.FörfattarNamn.Contains(value, StringComparison.OrdinalIgnoreCase))
            {
                Authors.Add(author);
            }
        }
    }

    private async Task AddAuthorAsync()
    {
        var newAuthor = new Författare() { Förnamn = AuthorFirstname, Efternamn = AuthorLastname, Födelsedatum = AuthorBirthDay.HasValue ? DateOnly.FromDateTime(AuthorBirthDay.Value) : null };

        try
        {
            await _authorService.AddAuthorAsync(newAuthor);
            await LoadAllAuthorsAsync();
            WeakReferenceMessenger.Default.Send(new StatusMessage($"Författaren {newAuthor.FörfattarNamn} har sparats."));
            ClearAuthorInputFields();
            OnAuthorSaved?.Invoke();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Författaren gick inte att lägga till: {ex.Message}");
        }
    }

    private async Task UpdateAuthorAsync()
    {
        if (SelectedAuthor == null)
        {
            MessageBox.Show("Du måste välja en författare.");
            return;
        }

        var authorToUpdate = new Författare() { Id = SelectedAuthor.Id, Förnamn = AuthorFirstname, Efternamn = AuthorLastname, Födelsedatum = AuthorBirthDay.HasValue ? DateOnly.FromDateTime(AuthorBirthDay.Value): null };

        try
        {
            await _authorService.UpdateAuthorAsync(authorToUpdate);
            await LoadAllAuthorsAsync();
            WeakReferenceMessenger.Default.Send(new StatusMessage($"Författaren {authorToUpdate.FörfattarNamn} har uppdaterats."));
            ClearAuthorInputFields();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Författaren gick inte uppdatera: {ex.Message}");
        }
    }

    [RelayCommand]
    private async Task RemoveAuthorAsync()
    {
        if (SelectedAuthor == null)
        {
            MessageBox.Show("Du måste välja en författare");
            return;
        }

        if (MessageBox.Show($"Är du säker på att du vill ta bort författare {SelectedAuthor.Förnamn} {SelectedAuthor.Efternamn}?", "Bekräfta borttagning", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes) return;

        try
        {
            string removedAuthorName = SelectedAuthor.FörfattarNamn;

            await _authorService.RemoveAuthorAsync(SelectedAuthor.Id);
            await LoadAllAuthorsAsync();
            WeakReferenceMessenger.Default.Send(new StatusMessage($"Författaren {removedAuthorName} har raderats."));
            ClearAuthorInputFields();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Författaren gick inte ta bort: {ex.Message}");
        }
    }

    [RelayCommand]
    private async Task LoadAllAuthorsAsync()
    {
        AuthorSearch = string.Empty;
        Authors.Clear();
        _allAuthors.Clear();

        try
        {
            var authors = await _authorService.GetAllAuthorsAsync();

            foreach (var author in authors)
            {
                Authors.Add(author);
                _allAuthors.Add(author);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Kunde ej hämta författare från databasen: {ex.Message}");
        }        
    }

    [RelayCommand]
    private async Task SaveAuthorAsync()
    {
        if(SelectedAuthor == null)
        {
            await AddAuthorAsync();
        }
        else
        {
            await UpdateAuthorAsync();
        }
    }

    [RelayCommand]
    private void ClearForm()
    {
        SelectedAuthor = null;
        ClearAuthorInputFields();
    }
    private void ClearAuthorInputFields()
    {
        AuthorFirstname = string.Empty;
        AuthorLastname = string.Empty;
        AuthorBirthDay = null;
    }
}
