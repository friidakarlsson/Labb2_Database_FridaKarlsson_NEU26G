using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Labb2_Database_FridaKarlsson_NEU26G.Models;
using Labb2_Database_FridaKarlsson_NEU26G.Services;
using System.Collections.ObjectModel;
using System.Windows;

namespace Labb2_Database_FridaKarlsson_NEU26G.ViewModels;

partial public class AuthorsViewModel : ObservableObject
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
    private DateOnly? _authorBirthDay;

    [ObservableProperty]
    private string _authorSearch = string.Empty;

    partial void OnSelectedAuthorChanged(Författare? value)
    {
        if (value != null)
        {
            AuthorFirstname = value.Förnamn;
            AuthorLastname = value.Efternamn;
            AuthorBirthDay = value.Födelsedatum;
        }
        else
        {
            ClearAuthorInputFields();
        }
    }

    [RelayCommand]
    private async Task AddAuthorAsync()
    {

        var newAuthor = new Författare() { Förnamn = AuthorFirstname, Efternamn = AuthorLastname, Födelsedatum = AuthorBirthDay };

        try
        {
            await _authorService.AddAuthorAsync(newAuthor);
            await LoadAllAuthorsAsync();
            ClearAuthorInputFields();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Författaren gick inte att lägga till: {ex.Message}");
        }
    }

    [RelayCommand]
    private async Task UpdateAuthorAsync()
    {
        if (SelectedAuthor == null)
        {
            MessageBox.Show("Du måste välja en författare.");
            return;
        }

        var authorToUpdate = new Författare() { Id = SelectedAuthor.Id, Förnamn = AuthorFirstname, Efternamn = AuthorLastname, Födelsedatum = AuthorBirthDay };

        try
        {
            await _authorService.UpdateAuthorAsync(authorToUpdate);
            await LoadAllAuthorsAsync();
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

        try
        {
            await _authorService.RemoveAuthorAsync(SelectedAuthor.Id);
            await LoadAllAuthorsAsync();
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
        Authors.Clear();

        try
        {
            var authors = await _authorService.GetAllAuthorsAsync();

            foreach (var author in authors)
            {
                Authors.Add(author);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Kunde ej hämta författare från databasen: {ex.Message}");
        }
    }

    private void ClearAuthorInputFields()
    {
        AuthorFirstname = string.Empty;
        AuthorLastname = string.Empty;
        AuthorBirthDay = null;
    }
}
