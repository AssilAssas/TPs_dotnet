using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TP03_EFCore_Relations_SeedData.Data;
using TP03_EFCore_Relations_SeedData.Models;

namespace TP03_EFCore_Relations_SeedData.Controllers
{
    public class MovieController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly IWebHostEnvironment _env;

        public MovieController(ApplicationDbContext db, IWebHostEnvironment env)
        {
            _db = db;
            _env = env;
        }

        // GET: /Movie
        public IActionResult Index()
        {
            var movies = _db.Movies
                .Include(m => m.Genre)
                .ToList();
            return View(movies);
        }

        // GET: /Movie/Details/5
        public IActionResult Details(Guid id)
        {
            var movie = _db.Movies
                .Include(m => m.Genre)
                .FirstOrDefault(m => m.Id == id);

            if (movie == null) return NotFound();
            return View(movie);
        }

        // GET: /Movie/Create
        public IActionResult Create()
        {
            var genres = _db.Genres.ToList();
            ViewBag.GenreId = genres.Select(g => new SelectListItem()
            {
                Text = g.GenreName,
                Value = g.Id.ToString()
            });
            return View();
        }

        // POST: /Movie/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Movie movie, IFormFile? photo)
        {
            if (!ModelState.IsValid)
            {
                var genres = _db.Genres.ToList();
                ViewBag.GenreId = genres.Select(g => new SelectListItem()
                {
                    Text = g.GenreName,
                    Value = g.Id.ToString()
                });
                ViewBag.Errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();
                return View(movie);
            }

            // Upload photo vers wwwroot/uploads
            if (photo != null && photo.Length > 0)
            {
                string uploadsFolder = Path.Combine(_env.WebRootPath, "uploads");
                Directory.CreateDirectory(uploadsFolder);
                string uniqueFileName = Guid.NewGuid().ToString() + "_" + Path.GetFileName(photo.FileName);
                string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await photo.CopyToAsync(stream);
                }

                movie.PhotoPath = "/uploads/" + uniqueFileName;
            }

            movie.Id = Guid.NewGuid();
            _db.Movies.Add(movie);
            _db.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        // GET: /Movie/Edit/5
        public IActionResult Edit(Guid id)
        {
            var movie = _db.Movies.Find(id);
            if (movie == null) return NotFound();

            var genres = _db.Genres.ToList();
            ViewBag.GenreId = genres.Select(g => new SelectListItem()
            {
                Text = g.GenreName,
                Value = g.Id.ToString(),
                Selected = g.Id == movie.GenreId
            });

            return View(movie);
        }

        // POST: /Movie/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, Movie movie, IFormFile? photo)
        {
            if (id != movie.Id) return NotFound();

            if (!ModelState.IsValid)
            {
                var genres = _db.Genres.ToList();
                ViewBag.GenreId = genres.Select(g => new SelectListItem()
                {
                    Text = g.GenreName,
                    Value = g.Id.ToString()
                });
                ViewBag.Errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();
                return View(movie);
            }

            if (photo != null && photo.Length > 0)
            {
                string uploadsFolder = Path.Combine(_env.WebRootPath, "uploads");
                Directory.CreateDirectory(uploadsFolder);
                string uniqueFileName = Guid.NewGuid().ToString() + "_" + Path.GetFileName(photo.FileName);
                string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await photo.CopyToAsync(stream);
                }

                movie.PhotoPath = "/uploads/" + uniqueFileName;
            }

            _db.Update(movie);
            _db.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        // GET: /Movie/Delete/5
        public IActionResult Delete(Guid id)
        {
            var movie = _db.Movies
                .Include(m => m.Genre)
                .FirstOrDefault(m => m.Id == id);

            if (movie == null) return NotFound();
            return View(movie);
        }

        // POST: /Movie/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(Guid id)
        {
            var movie = _db.Movies.Find(id);
            if (movie != null)
            {
                _db.Movies.Remove(movie);
                _db.SaveChanges();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
