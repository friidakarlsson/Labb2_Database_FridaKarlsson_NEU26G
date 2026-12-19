using System;
using System.Collections.Generic;

namespace Labb2_Database_FridaKarlsson_NEU26G.Models;

public partial class Lagersaldo
{
    public int ButikId { get; set; }

    public string Isbn { get; set; } = null!;

    public int Antal { get; set; }

    public virtual Butiker Butik { get; set; } = null!;

    public virtual Böcker IsbnNavigation { get; set; } = null!;
}
