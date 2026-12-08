using System;
using System.Collections.Generic;

namespace Labb2_Database_FridaKarlsson_NEU26G.Models;

public partial class Författare
{
    public int Id { get; set; }

    public string Förnamn { get; set; } = null!;

    public string Efternamn { get; set; } = null!;

    public DateOnly? Födelsedatum { get; set; }

    public virtual ICollection<Böcker> Isbn13s { get; set; } = new List<Böcker>();
}
