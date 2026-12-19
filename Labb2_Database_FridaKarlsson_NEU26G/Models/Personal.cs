using System;
using System.Collections.Generic;

namespace Labb2_Database_FridaKarlsson_NEU26G.Models;

public partial class Personal
{
    public int PersonalId { get; set; }

    public int ButikId { get; set; }

    public string Förnamn { get; set; } = null!;

    public string Efternamn { get; set; } = null!;

    public string? Titel { get; set; }

    public DateOnly Anställningsdatum { get; set; }

    public virtual Butiker Butik { get; set; } = null!;

    public virtual ICollection<Ordrar> Ordrars { get; set; } = new List<Ordrar>();
}
