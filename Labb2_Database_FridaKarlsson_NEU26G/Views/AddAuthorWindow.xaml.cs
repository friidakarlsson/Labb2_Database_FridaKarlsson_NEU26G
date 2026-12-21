
using Labb2_Database_FridaKarlsson_NEU26G.ViewModels;
using System.Windows;


namespace Labb2_Database_FridaKarlsson_NEU26G.Views;

/// <summary>
/// Interaction logic for AddAuthorWindow.xaml
/// </summary>
public partial class AddAuthorWindow : Window
{
    private readonly AuthorsViewModel _authorsViewModel;
    public AddAuthorWindow()
    {
        InitializeComponent();

        DataContext = _authorsViewModel = new AuthorsViewModel();

        _authorsViewModel.OnAuthorSaved = () => DialogResult = true;
        FirstNameTextBox.Focus();
    }
}
