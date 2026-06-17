using Microsoft.EntityFrameworkCore;
using TP04_Architecture_Services_Layout.Data;
using TP04_Architecture_Services_Layout.Models;
using TP04_Architecture_Services_Layout.Services.ServiceContracts;

namespace TP04_Architecture_Services_Layout.Services;

public class MovieService : IMovieService
{
    private readonly ApplicationDbContext _context;

    public MovieService(ApplicationDbContext context)
    {
        _context = context;
    }

    public List<Movie> GetAllMovies()
    {
        return _context.Movies
            .Include(m => m.Genre)
            .ToList();
    }

    public List<Movie> GetAllMoviesOrderedByName()
    {
        return _context.Movies
            .Include(m => m.Genre)
            .OrderBy(m => m.Name)
            .ToList();
    }

    public List<Movie> GetMoviesByGenreId(int genreId)
    {
        return _context.Movies
            .Include(m => m.Genre)
            .Where(m => m.GenreId == genreId)
            .ToList();
    }

    public List<Movie> GetMoviesByGenreName(string genreName)
    {
        return _context.Movies
            .Include(m => m.Genre)
            .Where(m => m.Genre != null && m.Genre.Name == genreName)
            .ToList();
    }

    public Movie? GetMovieById(int id)
    {
        return _context.Movies
            .Include(m => m.Genre)
            .FirstOrDefault(m => m.Id == id);
    }
}
