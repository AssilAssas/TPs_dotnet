using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TP04_Architecture_Services_Layout.Data;

namespace TP04_Architecture_Services_Layout.Controllers;

public class GenreController : Controller
{
    private readonly ApplicationDbContext _context;

    public GenreController(ApplicationDbContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        var genres = _context.Genres
            .Include(g => g.Movies)
            .ToList();
        return View(genres);
    }

    public IActionResult Details(int id)
    {
        var genre = _context.Genres
            .Include(g => g.Movies)
            .FirstOrDefault(g => g.Id == id);
        if (genre == null) return NotFound();
        return View(genre);
    }
}
