using System;
using System.Collections.Generic;

namespace Labb2_Database_FridaKarlsson_NEU26G.Models;

public partial class Ordrar
{
    public int OrderId { get; set; }

    public int KundId { get; set; }

    public int ButikId { get; set; }

    public int PersonalId { get; set; }

    public DateTime Orderdatum { get; set; }

    public string Betalsätt { get; set; } = null!;

    public virtual Butiker Butik { get; set; } = null!;

    public virtual Kunder Kund { get; set; } = null!;

    public virtual ICollection<Orderrader> Orderraders { get; set; } = new List<Orderrader>();

    public virtual Personal Personal { get; set; } = null!;
}
