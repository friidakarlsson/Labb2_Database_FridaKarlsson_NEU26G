using Labb2_Database_FridaKarlsson_NEU26G.Models;
using Microsoft.EntityFrameworkCore;


namespace Labb2_Database_FridaKarlsson_NEU26G.Services;

public class BookService
{
    public async Task<List<Böcker>> GetAllBooksAsync()
    {
        await using var context = new Labb1FridaKarlssonNeu26gContext();

        return await context.Böckers
            .AsNoTracking()
            .Include(b => b.Författars)
            .Include(b => b.Genres)
            .OrderBy(b => b.Titel)
            .ToListAsync();
    }

    public async Task AddBookAsync(Böcker book)
    {
        ValidateBook(book);

        await using var context = new Labb1FridaKarlssonNeu26gContext();

        if (await context.Böckers.AnyAsync(b => b.Isbn13 == book.Isbn13))
        {
            throw new InvalidOperationException("En bok med detta ISBN finns redan.");
        }

        await SetBookAuthorAsync(book, book, context);

        var stores = await context.Butikers.ToListAsync();

        AddStockItems(book, context, stores);

        context.Add(book);

        await context.SaveChangesAsync();
    }

    public async Task UpdateBookAsync(Böcker book)
    {
        ValidateBook(book);

        await using var context = new Labb1FridaKarlssonNeu26gContext();

        var bookToUpdate = await context.Böckers
            .Include(b => b.Författars)
            .FirstOrDefaultAsync(b => b.Isbn13 == book.Isbn13);

        if (bookToUpdate == null)
        {
            throw new InvalidOperationException("Det finns ingen bok med detta ISBN.");
        }

        bookToUpdate.Titel = book.Titel;
        bookToUpdate.Språk = book.Språk;
        bookToUpdate.Pris = book.Pris;
        bookToUpdate.Utgivningsdatum = book.Utgivningsdatum;

        await SetBookAuthorAsync(bookToUpdate, book, context);

        await context.SaveChangesAsync();
    }

    public async Task DeleteBookAsync(Böcker book)
    {
        await using var context = new Labb1FridaKarlssonNeu26gContext();

        var bookToRemove = await context.Böckers
            .Include(b => b.Författars)
            .Include(b => b.Lagersaldos)
            .Include(b => b.Genres)
            .Include(b => b.Orderraders)
            .FirstOrDefaultAsync(b => b.Isbn13 == book.Isbn13);

        if (bookToRemove == null)
        {
            throw new InvalidOperationException("Boken kunde inte hittas.");
        }

        ValidateBookDeletion(bookToRemove);

        bookToRemove.Författars.Clear();
        bookToRemove.Genres.Clear();

        context.Lagersaldos.RemoveRange(bookToRemove.Lagersaldos);

        context.Böckers.Remove(bookToRemove);

        await context.SaveChangesAsync();
    }

    private static void ValidateBookDeletion(Böcker bookToRemove)
    {
        if (bookToRemove.Lagersaldos.Any(l => l.Antal > 0))
        {
            throw new InvalidOperationException("Exemplar av boken finns fortfarande i lager.");
        }
        if (bookToRemove.Orderraders.Any())
        {
            throw new InvalidOperationException("Boken kan inte tas bort eftersom den finns med på orderrader.");
        }
    }

    private static async Task SetBookAuthorAsync(Böcker bookToUpdate, Böcker book, Labb1FridaKarlssonNeu26gContext context)
    {
        var selectedAuthorIds = book.Författars
        .Select(f => f.Id)
        .ToList();

        bookToUpdate.Författars.Clear();

        var existingAuthors = await context.Författares
            .Where(f => selectedAuthorIds.Contains(f.Id))
            .ToListAsync();

        foreach (var author in existingAuthors)
        {
            bookToUpdate.Författars.Add(author);
        }
    }

    private static void AddStockItems(Böcker book, Labb1FridaKarlssonNeu26gContext context, List<Butiker> stores)
    {
        foreach (var store in stores)
        {
            var newStockItem = new Lagersaldo()
            {
                ButikId = store.ButikId,
                Isbn = book.Isbn13,
                Antal = 0
            };

            context.Add(newStockItem);
        }
    }

    private static void ValidateBook(Böcker book)
    {
        if (string.IsNullOrWhiteSpace(book.Isbn13))
        {
            throw new InvalidOperationException("ISBN saknas.");
        }
        if (book.Isbn13.Length != 13 || !book.Isbn13.All(Char.IsDigit))
        {
            throw new InvalidOperationException("ISBN måste vara exakt 13 siffror.");
        }
        if (string.IsNullOrWhiteSpace(book.Titel))
        {
            throw new InvalidOperationException("Titel saknas.");
        }
        if (book.Pris <= 0)
        {
            throw new InvalidOperationException("Pris måste vara högre än 0.");
        }
        if (!book.Författars.Any())
        {
            throw new InvalidOperationException("Minst en författare måste väljas.");
        }
    }
}
