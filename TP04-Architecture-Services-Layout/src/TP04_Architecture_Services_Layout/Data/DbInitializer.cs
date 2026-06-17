using TP04_Architecture_Services_Layout.Models;

namespace TP04_Architecture_Services_Layout.Data;

public static class DbInitializer
{
    public static void Initialize(ApplicationDbContext context)
    {
        if (context.Genres.Any()) return;

        var genres = new List<Genre>
        {
            new Genre { Name = "Action" },
            new Genre { Name = "Comedy" },
            new Genre { Name = "Drama" },
            new Genre { Name = "Sci-Fi" },
            new Genre { Name = "Horror" }
        };

        context.Genres.AddRange(genres);
        context.SaveChanges();

        var movies = new List<Movie>
        {
            new Movie { Name = "Die Hard",                 Year = 1988, GenreId = genres[0].Id },
            new Movie { Name = "Mad Max: Fury Road",       Year = 2015, GenreId = genres[0].Id },
            new Movie { Name = "The Dark Knight",          Year = 2008, GenreId = genres[0].Id },
            new Movie { Name = "The Hangover",             Year = 2009, GenreId = genres[1].Id },
            new Movie { Name = "Superbad",                 Year = 2007, GenreId = genres[1].Id },
            new Movie { Name = "The Shawshank Redemption", Year = 1994, GenreId = genres[2].Id },
            new Movie { Name = "Forrest Gump",             Year = 1994, GenreId = genres[2].Id },
            new Movie { Name = "Interstellar",             Year = 2014, GenreId = genres[3].Id },
            new Movie { Name = "The Matrix",               Year = 1999, GenreId = genres[3].Id },
            new Movie { Name = "Inception",                Year = 2010, GenreId = genres[3].Id },
            new Movie { Name = "Get Out",                  Year = 2017, GenreId = genres[4].Id },
            new Movie { Name = "A Quiet Place",            Year = 2018, GenreId = genres[4].Id }
        };

        context.Movies.AddRange(movies);
        context.SaveChanges();
    }
}
