    using System;
using System.Collections.Generic;

namespace Labb2_Database_FridaKarlsson_NEU26G.Models;

public partial class Böcker
{
    public string Isbn13 { get; set; } = null!;

    public string Titel { get; set; } = null!;

    public string? Språk { get; set; }

    public decimal Pris { get; set; }

    public DateOnly? Utgivningsdatum { get; set; }

    public virtual ICollection<Lagersaldo> Lagersaldos { get; set; } = new List<Lagersaldo>();

    public virtual ICollection<Orderrader> Orderraders { get; set; } = new List<Orderrader>();

    public virtual ICollection<Författare> Författars { get; set; } = new List<Författare>();

    public virtual ICollection<Genrer> Genres { get; set; } = new List<Genrer>();
}
