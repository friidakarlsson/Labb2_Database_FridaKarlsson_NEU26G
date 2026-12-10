using System;
using System.Collections.Generic;

namespace Labb2_Database_FridaKarlsson_NEU26G.Models;

public partial class FörsäljningPerButik
{
    public string Butiksnamn { get; set; } = null!;

    public int? AntalOrdrar { get; set; }

    public int SåldaBöcker { get; set; }

    public int? UnikaTitlarSålda { get; set; }

    public decimal TotalFörsäljning { get; set; }

    public decimal? Snittordervärde { get; set; }
}
