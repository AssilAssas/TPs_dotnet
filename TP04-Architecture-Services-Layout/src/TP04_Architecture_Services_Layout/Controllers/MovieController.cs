using Microsoft.AspNetCore.Mvc;
using TP04_Architecture_Services_Layout.Services.ServiceContracts;

namespace TP04_Architecture_Services_Layout.Controllers;

public class MovieController : Controller
{
    private readonly IMovieService _movieService;

    public MovieController(IMovieService movieService)
    {
        _movieService = movieService;
    }

    public IActionResult Index()
    {
        var movies = _movieService.GetAllMovies();
        return View(movies);
    }

    public IActionResult Details(int id)
    {
        var movie = _movieService.GetMovieById(id);
        if (movie == null) return NotFound();
        return View(movie);
    }

    public IActionResult ByGenre(int genreId)
    {
        var movies = _movieService.GetMoviesByGenreId(genreId);
        ViewBag.GenreId   = genreId;
        ViewBag.GenreName = movies.FirstOrDefault()?.Genre?.Name ?? "Unknown";
        return View(movies);
    }

    public IActionResult Ordered()
    {
        var movies = _movieService.GetAllMoviesOrderedByName();
        return View(movies);
    }
}
