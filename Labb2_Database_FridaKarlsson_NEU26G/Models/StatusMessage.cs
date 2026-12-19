using CommunityToolkit.Mvvm.Messaging;
using System;
using System.Collections.Generic;
using System.Text;

namespace Labb2_Database_FridaKarlsson_NEU26G.Models;

public class StatusMessage
{
    public string Message { get; set; } = string.Empty;

    public StatusMessage(string message)
        {
            Message = message;
        }
}
