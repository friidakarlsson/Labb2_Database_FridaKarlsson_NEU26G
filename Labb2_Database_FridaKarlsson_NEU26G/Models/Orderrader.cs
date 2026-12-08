using System;
using System.Collections.Generic;

namespace Labb2_Database_FridaKarlsson_NEU26G.Models;

public partial class Orderrader
{
    public int OrderId { get; set; }

    public string Isbn13 { get; set; } = null!;

    public int Antal { get; set; }

    public decimal PrisStyck { get; set; }

    public virtual Böcker Isbn13Navigation { get; set; } = null!;

    public virtual Ordrar Order { get; set; } = null!;
}
