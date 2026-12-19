using Labb2_Database_FridaKarlsson_NEU26G.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Text;

namespace Labb2_Database_FridaKarlsson_NEU26G.Services;

public class AuthorService
{
    public async Task<List<Författare>> GetAllAuthorsAsync()
    {
        await using var context = new Labb1FridaKarlssonNeu26gContext();

        return await context.Författares
            .Include(f => f.Isbn13s)
            .ThenInclude(b => b.Genres)
            .AsNoTracking()
            .OrderBy(f => f.Efternamn)
            .ThenBy(f => f.Förnamn)
            .ToListAsync();
    }

    public async Task AddAuthorAsync(Författare author)
    {
        ValidateAuthor(author);

        await using var context = new Labb1FridaKarlssonNeu26gContext();

        context.Add(author);

        await context.SaveChangesAsync();
    }

    public async Task UpdateAuthorAsync(Författare author)
    {
        ValidateAuthor(author);

        await using var context = new Labb1FridaKarlssonNeu26gContext();

        var authorToUpdate = await context.Författares.FirstOrDefaultAsync(f => f.Id == author.Id);

        if(authorToUpdate == null)
        {
            throw new InvalidOperationException("Författaren kunde inte hittas.");
        }

        authorToUpdate.Förnamn = author.Förnamn;
        authorToUpdate.Efternamn = author.Efternamn;
        authorToUpdate.Födelsedatum = author.Födelsedatum;

        await context.SaveChangesAsync();
    }

    public async Task RemoveAuthorAsync(int id)
    {
        await using var context = new Labb1FridaKarlssonNeu26gContext();

        var authorToRemove = await context.Författares.Include(f => f.Isbn13s).FirstOrDefaultAsync(f => f.Id == id);

        if (authorToRemove == null)
        {
            throw new InvalidOperationException("Författaren kunde inte hittas.");
        }

        if (authorToRemove.Isbn13s.Any())
        {
            throw new InvalidOperationException("Kan inte ta bort författaren eftersom det finns böcker kopplade till hen.");
        }

        context.Författares.Remove(authorToRemove);

        await context.SaveChangesAsync();
    }

    private static void ValidateAuthor(Författare author)
    {
        if (string.IsNullOrWhiteSpace(author.Förnamn))
        {
            throw new InvalidOperationException("Förnamn saknas.");
        }
        if (string.IsNullOrWhiteSpace(author.Efternamn))
        {
            throw new InvalidOperationException("Efternamn saknas.");
        }
    }
}
