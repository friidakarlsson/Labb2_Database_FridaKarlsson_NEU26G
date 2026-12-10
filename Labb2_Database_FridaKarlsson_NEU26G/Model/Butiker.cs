using System;
using System.Collections.Generic;

namespace Labb2_Database_FridaKarlsson_NEU26G.Models;

public partial class Butiker
{
    public int ButikId { get; set; }

    public string Butiksnamn { get; set; } = null!;

    public string Adress { get; set; } = null!;

    public string Postnummer { get; set; } = null!;

    public string Postort { get; set; } = null!;

    public string Telefonnummer { get; set; } = null!;

    public string Epost { get; set; } = null!;

    public virtual ICollection<Lagersaldo> Lagersaldos { get; set; } = new List<Lagersaldo>();

    public virtual ICollection<Ordrar> Ordrars { get; set; } = new List<Ordrar>();

    public virtual ICollection<Personal> Personals { get; set; } = new List<Personal>();
}
