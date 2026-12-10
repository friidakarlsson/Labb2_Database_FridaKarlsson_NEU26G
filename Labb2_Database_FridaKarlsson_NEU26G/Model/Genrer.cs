using System;
using System.Collections.Generic;

namespace Labb2_Database_FridaKarlsson_NEU26G.Models;

public partial class Genrer
{
    public int GenreId { get; set; }

    public string Namn { get; set; } = null!;

    public virtual ICollection<Böcker> Isbn13s { get; set; } = new List<Böcker>();
}
