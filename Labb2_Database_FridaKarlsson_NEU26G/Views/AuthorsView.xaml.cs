
using Labb2_Database_FridaKarlsson_NEU26G.ViewModels;
using System.Windows.Controls;

namespace Labb2_Database_FridaKarlsson_NEU26G.Views;

/// <summary>
/// Interaction logic for AuthorsView.xaml
/// </summary>
public partial class AuthorsView : UserControl
{
    private readonly AuthorsViewModel _authorsViewModel;
    public AuthorsView()
    {
        InitializeComponent();

        DataContext = _authorsViewModel = new AuthorsViewModel();

        Loaded += AuthorsView_Loaded;
    }

    private async void AuthorsView_Loaded(object sender, System.Windows.RoutedEventArgs e)
    {
        await _authorsViewModel.LoadAllAuthorsCommand.ExecuteAsync(null);
    }

    private void NewAuthorButton_Click(object sender, System.Windows.RoutedEventArgs e)
    {
        FirstNameTextBox.Focus();
        BirthDatePicker.DisplayDate = DateTime.Today;
    }
}
