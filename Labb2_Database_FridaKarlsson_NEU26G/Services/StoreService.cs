using Labb2_Database_FridaKarlsson_NEU26G.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Labb2_Database_FridaKarlsson_NEU26G.Services;

public class StoreService
{
    public async Task<List<Butiker>> GetAllStoresAsync()
    {
        await using var context = new Labb1FridaKarlssonNeu26gContext();

        return await context.Butikers
            .AsNoTracking()
            .OrderBy(b => b.Butiksnamn)
            .ToListAsync();
    }
}
