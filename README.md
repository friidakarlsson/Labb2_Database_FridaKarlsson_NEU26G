# LABB 2 - Databas & Entity Framework
Inlämningsuppgift i kursen Databaser

### Administration av bokhandel
Uppgiften går ut på att skapa en applikation kopplad mot bokhandelsdatabasen från Labb 1, där användaren kan läsa och uppdatera lagersaldo för olika butiker samt lägga till, redigera och ta bort böcker och författare.
Appen har skrivits i WPF, XAML, C# och är uppbyggd enligt Model-View-ViewModel (MVVM)-arkitektur med CommunityToolkit.Mvvm och Entity Framework Core (Database-First).

### Kom igång och köra applikationen
För att köra projektet lokalt behövs **Visual Studio**, **SQL Server** samt **SSMS**.

1. **Klona repot:** Klona projektet och öppna `.slnx`-filen i Visual Studio.
2. **Återställ databasen:** I mappen `Database` i repot finns en färdig backup-fil (`.bak`) för databasen. Kopiera denna `.bak`-fil till en egen mapp direkt under `C:\` (t.ex. `C:\Backup`, eller på annat valfritt ställe utanför användarmappen). Öppna sedan **SQL Server Management Studio (SSMS)**, anslut med **Windows Authentication** (bocka i **Trust Server Certificate**), högerklicka på **Databases** -> **Restore Database...**, välj **Device** och leta upp `.bak`-filen från din backupmapp (eller ditt utvalda ställe).
3. **Konfigurera User Secrets:** För att bygga en connection string i VS och ansluta till databasen, högerklicka på projektet **Labb2_Database_FridaKarlsson_NEU26G** i *Solution Explorer*, välj **Manage User Secrets**, klistra in följande JSON och fyll i dina egna värden som motsvarar `"Servernamn"` och `"Databasnamn"`:

```json
{
  "Server": "Servernamn",
  "Database": "Databasnamn"
}
```

> **Reservinstruktion (om "Manage User Secrets" saknas i nyare Visual Studio):**  
> Tryck `Win + R`, öppna `%APPDATA%\Microsoft`, skapa mappen `UserSecrets` och inuti den en ny mapp med namnet `a411d9d7-fd78-4cab-9c8b-ef533445e3c4`. Skapa sedan ett nytt textdokument där inne, klistra in JSON-strukturen ovan med dina egna värden, och spara filen som `secrets.json` (välj filformat *Alla filer (`*.*`)* så att den inte får ändelsen `.txt`).

4. **Bygg och kör:** Spara `secrets.json` och starta applikationen med `F5` eller `Ctrl + F5`.

*(Notis: Modellklasserna och navigeringsegenskaperna i `Models`, såsom `Böckers` och `Författars`, genererades via EF Core `Scaffold-DbContext` innan flaggan `-NoPluralize` lades till och har behållits intakta för att inte bryta EF-mappningarna.)*
