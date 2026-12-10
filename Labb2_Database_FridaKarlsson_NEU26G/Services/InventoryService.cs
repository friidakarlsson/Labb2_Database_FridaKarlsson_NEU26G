using Labb2_Database_FridaKarlsson_NEU26G.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Labb2_Database_FridaKarlsson_NEU26G.Services;

public class InventoryService
{
    public async Task<List<Lagersaldo>> GetInventoryByStoreAsync(int storeId)
    {
        await using var context = new Labb1FridaKarlssonNeu26gContext();

        return await context.Lagersaldos
            .AsNoTracking()
            .Where(l => l.ButikId == storeId)
            .Include(l => l.IsbnNavigation)
            .ThenInclude(b => b.Författars)
            .OrderBy(l => l.IsbnNavigation.Titel)
            .ToListAsync();
    }

    public async Task AddOrUpdateStockAsync(int storeId, string isbn, int quantity)
    {
        if (quantity <= 0)
        {
            throw new InvalidOperationException("Antalet måste vara större än 0.");
        }

        await using var context = new Labb1FridaKarlssonNeu26gContext();

        var stock = await context.Lagersaldos.FirstOrDefaultAsync(l => l.ButikId == storeId && l.Isbn == isbn);

        if(stock != null)
        {
            stock.Antal+= quantity;
        }
        else
        {
            var newStockItem = new Lagersaldo() { ButikId = storeId, Isbn = isbn, Antal = quantity };
            context.Add(newStockItem);
        }

        await context.SaveChangesAsync();
    }

    public async Task RemoveStockAsync(int storeId, string isbn, int quantity)
    {

        if (quantity <= 0)
        {
            throw new InvalidOperationException("Antalet måste vara större än 0.");
        }

        await using var context = new Labb1FridaKarlssonNeu26gContext();

        var stock = await context.Lagersaldos.FirstOrDefaultAsync(l => l.ButikId == storeId && l.Isbn == isbn);

        if(stock == null)
        {
            throw new InvalidOperationException("Boken finns inte i butikens lager.");
        }

        if(stock.Antal < quantity)
        {
            throw new InvalidOperationException($"Det finns bara {stock.Antal} exemplar i lager.");
        }

        stock.Antal -= quantity;

        if (stock.Antal <= 0)
        {
            stock.Antal = 0;
        }


        await context.SaveChangesAsync();
    }
}
