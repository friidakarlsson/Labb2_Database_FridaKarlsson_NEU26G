using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Messaging;
using Labb2_Database_FridaKarlsson_NEU26G.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Labb2_Database_FridaKarlsson_NEU26G.ViewModels;

public partial class MainWindowViewModel : ObservableObject
{
    [ObservableProperty]
    private string _statusText = "Redo";
    public MainWindowViewModel()
        {
            WeakReferenceMessenger.Default.Register<StatusMessage>(this, (recipient, message) => _ = ShowStatusAsync(message.Message));
        }
    private async Task ShowStatusAsync(string message)
    {
        StatusText = message;

        await Task.Delay(4000);

        StatusText = "Redo";
    }
}

