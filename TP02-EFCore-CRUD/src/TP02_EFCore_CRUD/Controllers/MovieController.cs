using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TP02_EFCore_CRUD.Data;
using TP02_EFCore_CRUD.Models;

namespace TP02_EFCore_CRUD.Controllers;

public class MovieController : Controller
{
    private readonly ApplicationDbContext _db;

    public MovieController(ApplicationDbContext db)
    {
        _db = db;
    }

    // GET: /Movie  (tri + pagination)
    public async Task<IActionResult> Index(string sortOrder, int page = 1, int pageSize = 5)
    {
        // Paramètres de tri : basculer asc/desc à chaque clic
        ViewBag.NameSort  = sortOrder == "name_asc"  ? "name_desc"  : "name_asc";
        ViewBag.GenreSort = sortOrder == "genre_asc" ? "genre_desc" : "genre_asc";
        ViewBag.CurrentSort = sortOrder;
        ViewBag.CurrentPage = page;
        ViewBag.PageSize    = pageSize;

        var query = _db.Movies.Include(m => m.Genre).AsQueryable();

        query = sortOrder switch
        {
            "name_asc"   => query.OrderBy(m => m.Name),
            "name_desc"  => query.OrderByDescending(m => m.Name),
            "genre_asc"  => query.OrderBy(m => m.Genre!.Name),
            "genre_desc" => query.OrderByDescending(m => m.Genre!.Name),
            _            => query.OrderBy(m => m.Id)
        };

        int total = await query.CountAsync();
        int totalPages = (int)Math.Ceiling(total / (double)pageSize);

        ViewBag.TotalPages  = totalPages;
        ViewBag.TotalMovies = total;

        var movies = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return View(movies);
    }

    // GET: /Movie/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();

        var movie = await _db.Movies
            .Include(m => m.Genre)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (movie == null) return NotFound();
        return View(movie);
    }

    // GET: /Movie/Create
    public IActionResult Create()
    {
        ViewData["GenreId"] = new SelectList(_db.Genres, "Id", "Name");
        return View();
    }

    // POST: /Movie/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Name,GenreId")] Movie movie)
    {
        if (ModelState.IsValid)
        {
            _db.Movies.Add(movie);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        ViewData["GenreId"] = new SelectList(_db.Genres, "Id", "Name", movie.GenreId);
        return View(movie);
    }

    // GET: /Movie/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var movie = await _db.Movies.FindAsync(id);
        if (movie == null) return NotFound();

        ViewData["GenreId"] = new SelectList(_db.Genres, "Id", "Name", movie.GenreId);
        return View(movie);
    }

    // POST: /Movie/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Name,GenreId")] Movie movie)
    {
        if (id != movie.Id) return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                _db.Update(movie);
                await _db.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_db.Movies.Any(m => m.Id == movie.Id)) return NotFound();
                throw;
            }
            return RedirectToAction(nameof(Index));
        }
        ViewData["GenreId"] = new SelectList(_db.Genres, "Id", "Name", movie.GenreId);
        return View(movie);
    }

    // GET: /Movie/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();

        var movie = await _db.Movies
            .Include(m => m.Genre)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (movie == null) return NotFound();
        return View(movie);
    }

    // POST: /Movie/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var movie = await _db.Movies.FindAsync(id);
        if (movie != null)
        {
            _db.Movies.Remove(movie);
            await _db.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }
}
