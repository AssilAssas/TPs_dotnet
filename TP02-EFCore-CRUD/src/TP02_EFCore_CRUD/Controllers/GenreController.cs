using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TP02_EFCore_CRUD.Data;
using TP02_EFCore_CRUD.Models;

namespace TP02_EFCore_CRUD.Controllers;

public class GenreController : Controller
{
    private readonly ApplicationDbContext _db;

    public GenreController(ApplicationDbContext db)
    {
        _db = db;
    }

    // GET: /Genre
    public async Task<IActionResult> Index()
    {
        var genres = await _db.Genres.Include(g => g.Movies).ToListAsync();
        return View(genres);
    }

    // GET: /Genre/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();

        var genre = await _db.Genres
            .Include(g => g.Movies)
            .FirstOrDefaultAsync(g => g.Id == id);

        if (genre == null) return NotFound();
        return View(genre);
    }

    // GET: /Genre/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: /Genre/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Name")] Genre genre)
    {
        if (ModelState.IsValid)
        {
            _db.Genres.Add(genre);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(genre);
    }

    // GET: /Genre/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var genre = await _db.Genres.FindAsync(id);
        if (genre == null) return NotFound();
        return View(genre);
    }

    // POST: /Genre/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Name")] Genre genre)
    {
        if (id != genre.Id) return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                _db.Update(genre);
                await _db.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_db.Genres.Any(g => g.Id == genre.Id)) return NotFound();
                throw;
            }
            return RedirectToAction(nameof(Index));
        }
        return View(genre);
    }

    // GET: /Genre/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();

        var genre = await _db.Genres
            .Include(g => g.Movies)
            .FirstOrDefaultAsync(g => g.Id == id);

        if (genre == null) return NotFound();
        return View(genre);
    }

    // POST: /Genre/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var genre = await _db.Genres.FindAsync(id);
        if (genre != null)
        {
            _db.Genres.Remove(genre);
            await _db.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }
}
