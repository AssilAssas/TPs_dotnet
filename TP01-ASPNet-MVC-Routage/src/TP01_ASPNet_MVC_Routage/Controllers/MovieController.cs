using Microsoft.AspNetCore.Mvc;
using TP01_ASPNet_MVC_Routage.Models;
using TP01_ASPNet_MVC_Routage.ViewModels;

namespace TP01_ASPNet_MVC_Routage.Controllers;

public class MovieController : Controller
{
    private static readonly List<Movie> _movies = new()
    {
        new Movie { Id = 1, Name = "Inception" },
        new Movie { Id = 2, Name = "The Matrix" },
        new Movie { Id = 3, Name = "Interstellar" },
        new Movie { Id = 4, Name = "Blade Runner 2049" }
    };

    private static readonly List<Customer> _customers = new()
    {
        new Customer { Id = 1, Name = "Alice Dupont" },
        new Customer { Id = 2, Name = "Bob Martin" }
    };

    // Convention-based: /Movie/Index
    public IActionResult Index()
    {
        return View(_movies);
    }

    // Convention-based: /Movie/Details/1
    public IActionResult Details(int id)
    {
        var movie = _movies.FirstOrDefault(m => m.Id == id);
        if (movie == null) return NotFound();
        return View(movie);
    }

    // Convention-based: /Movie/Edit/1
    public IActionResult Edit(int id)
    {
        return Content("Test Id" + id);
    }

    // Attribute Routing: /Movie/released/{year}/{month}
    // Convention-based alternative (in Program.cs):
    //   pattern: "Movie/released/{year}/{month}"
    //   defaults: new { controller = "Movie", action = "ByRelease" }
    [HttpGet("Movie/released/{year}/{month}")]
    public IActionResult ByRelease(int year, int month)
    {
        return Content($"Films sortis en {month:D2}/{year}");
    }

    // Convention-based: /Movie/CustomerMovies/1
    public IActionResult CustomerMovies(int id)
    {
        var customer = _customers.FirstOrDefault(c => c.Id == id);
        if (customer == null) return NotFound();

        var vm = new CustomerMoviesViewModel
        {
            Customer = customer,
            Movies = _movies
        };
        return View(vm);
    }
}
