using TP02_EFCore_CRUD.Models;

namespace TP02_EFCore_CRUD.Data;

public static class DbInitializer
{
    public static void Initialize(ApplicationDbContext context)
    {
        context.Database.EnsureCreated();

        if (context.Genres.Any()) return;

        var genres = new Genre[]
        {
            new() { Name = "Action" },
            new() { Name = "Comédie" },
            new() { Name = "Drame" },
            new() { Name = "Science-Fiction" },
            new() { Name = "Horreur" },
            new() { Name = "Thriller" },
        };
        context.Genres.AddRange(genres);
        context.SaveChanges();

        var movies = new Movie[]
        {
            new() { Name = "The Dark Knight",            GenreId = genres[0].Id },
            new() { Name = "Inception",                  GenreId = genres[3].Id },
            new() { Name = "The Shawshank Redemption",   GenreId = genres[2].Id },
            new() { Name = "The Hangover",               GenreId = genres[1].Id },
            new() { Name = "Interstellar",               GenreId = genres[3].Id },
            new() { Name = "Avengers: Endgame",          GenreId = genres[0].Id },
            new() { Name = "Get Out",                    GenreId = genres[4].Id },
            new() { Name = "Forrest Gump",               GenreId = genres[2].Id },
            new() { Name = "The Matrix",                 GenreId = genres[3].Id },
            new() { Name = "Superbad",                   GenreId = genres[1].Id },
            new() { Name = "A Quiet Place",              GenreId = genres[4].Id },
            new() { Name = "Mad Max: Fury Road",         GenreId = genres[0].Id },
            new() { Name = "Parasite",                   GenreId = genres[5].Id },
            new() { Name = "The Silence of the Lambs",   GenreId = genres[5].Id },
        };
        context.Movies.AddRange(movies);
        context.SaveChanges();

        var customers = new Customer[]
        {
            new() { Name = "Alice Martin" },
            new() { Name = "Bob Dupont" },
            new() { Name = "Charlie Bernard" },
            new() { Name = "Diana Leroy" },
        };
        context.Customers.AddRange(customers);
        context.SaveChanges();
    }
}
