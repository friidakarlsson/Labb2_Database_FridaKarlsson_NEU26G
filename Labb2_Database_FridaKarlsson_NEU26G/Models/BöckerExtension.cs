using System;
using System.Collections.Generic;
using System.Text;

namespace Labb2_Database_FridaKarlsson_NEU26G.Models;

public partial class Böcker
{
    public string BokGenreText => Genres.Any() ? $" ({string.Join(", ", Genres.Select(g => g.Namn))})" : string.Empty;
}
