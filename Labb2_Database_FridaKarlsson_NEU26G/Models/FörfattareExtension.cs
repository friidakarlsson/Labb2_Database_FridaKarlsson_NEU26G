
namespace Labb2_Database_FridaKarlsson_NEU26G.Models;

public partial class Författare
{
    public string FörfattarNamn => $"{Efternamn} {Förnamn}";
}
