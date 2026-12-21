# LABB 2 - Databas & Entity Framework
Inlämningsuppgift i kursen Databaser

### Administration av bokhandel
Uppgiften går ut på att skapa en applikation kopplad mot bokhandelsdatabasen från Labb 1, där användaren kan läsa och uppdatera lagersaldo för olika butiker samt lägga till, redigera och ta bort böcker och författare.
Appen har skrivits i WPF, XAML, C# och är uppbyggd enligt Model-View-ViewModel (MVVM)-arkitektur med CommunityToolkit.Mvvm och Entity Framework Core (Database-First).

### Kom igång och köra applikationen
För att köra projektet lokalt behövs **.NET SDK** (Windows), **Visual Studio** samt **SQL Server** (t.ex. SQL Server Express eller LocalDB) och **SSMS**.

1. **Klona repot:** Klona projektet och öppna `.slnx`-filen i Visual Studio.
2. **Återställ databasen:** I mappen `Database` i repot finns en färdig backup-fil (`.bak`) för databasen. Öppna **SQL Server Management Studio (SSMS)**, högerklicka på **Databases** -> **Restore Database...**, välj **Device** och peka ut `.bak`-filen i projektets `Database`-mapp.
3. **Konfigurera User Secrets:** Anslutningssträngen byggs upp med `ConfigurationBuilder` och `SqlConnectionStringBuilder` (Windows-autentisering) utifrån värden i .NET User Secrets. Högerklicka på projektet **Labb2_Database_FridaKarlsson_NEU26G** i *Solution Explorer*, välj **Manage User Secrets**, klistra in följande JSON och fyll i dina egna värden:

```json
{
  "Server": "Servernamn",
  "Database": "Databasnamn"
}
```

4. **Bygg och kör:** Spara `secrets.json` och starta applikationen med `F5` eller `Ctrl + F5`.

*(Notis: Modellklasserna och navigeringsegenskaperna i `Models`, såsom `Böckers` och `Författars`, genererades via EF Core `Scaffold-DbContext` innan flaggan `-NoPluralize` lades till och har behållits intakta för att inte bryta EF-mappningarna.)*
