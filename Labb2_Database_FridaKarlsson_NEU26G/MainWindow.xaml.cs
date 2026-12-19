
using Labb2_Database_FridaKarlsson_NEU26G.ViewModels;
using System.Windows;

namespace Labb2_Database_FridaKarlsson_NEU26G;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    private readonly MainWindowViewModel _mainWindowViewModel;
    public MainWindow()
    {
        InitializeComponent();

        DataContext = _mainWindowViewModel = new MainWindowViewModel();
    }
}