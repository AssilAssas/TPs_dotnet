using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TP03_EFCore_Relations_SeedData.Data;
using TP03_EFCore_Relations_SeedData.Models;

namespace TP03_EFCore_Relations_SeedData.Controllers
{
    public class CustomerController : Controller
    {
        private readonly ApplicationDbContext _db;

        public CustomerController(ApplicationDbContext db)
        {
            _db = db;
        }

        // GET: /Customer
        public IActionResult Index()
        {
            var customers = _db.customers
                .Include(c => c.Membershiptype)
                .ToList();
            return View(customers);
        }

        // GET: /Customer/Details/5
        public IActionResult Details(Guid id)
        {
            var customer = _db.customers
                .Include(c => c.Membershiptype)
                .FirstOrDefault(c => c.CustomerId == id);

            if (customer == null) return NotFound();
            return View(customer);
        }

        // GET: /Customer/Create
        // Charge les MembershipTypes depuis la base et remplit ViewBag.member avec SelectListItem
        public IActionResult Create()
        {
            var members = _db.membershiptypes.ToList();
            ViewBag.member = members.Select(members => new SelectListItem()
            {
                Text = members.Name,
                Value = members.Id.ToString()
            });
            return View();
        }

        // POST: /Customer/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Customer c)
        {
            if (!ModelState.IsValid)
            {
                // Recharger la liste si le modèle est invalide
                var members = _db.membershiptypes.ToList();
                ViewBag.member = members.Select(members => new SelectListItem()
                {
                    Text = members.Name,
                    Value = members.Id.ToString()
                });

                // Passer les erreurs au ViewBag pour affichage dans la vue
                ViewBag.Errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();

                return View();
            }

            c.CustomerId = Guid.NewGuid();
            _db.customers.Add(c);
            _db.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        // GET: /Customer/Edit/5
        public IActionResult Edit(Guid id)
        {
            var customer = _db.customers.Find(id);
            if (customer == null) return NotFound();

            var members = _db.membershiptypes.ToList();
            ViewBag.member = members.Select(m => new SelectListItem()
            {
                Text = m.Name,
                Value = m.Id.ToString(),
                Selected = m.Id == customer.MembershiptypeID
            });

            return View(customer);
        }

        // POST: /Customer/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Guid id, Customer c)
        {
            if (id != c.CustomerId) return NotFound();

            if (!ModelState.IsValid)
            {
                var members = _db.membershiptypes.ToList();
                ViewBag.member = members.Select(m => new SelectListItem()
                {
                    Text = m.Name,
                    Value = m.Id.ToString()
                });
                ViewBag.Errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();
                return View(c);
            }

            _db.Update(c);
            _db.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        // GET: /Customer/Delete/5
        public IActionResult Delete(Guid id)
        {
            var customer = _db.customers
                .Include(c => c.Membershiptype)
                .FirstOrDefault(c => c.CustomerId == id);

            if (customer == null) return NotFound();
            return View(customer);
        }

        // POST: /Customer/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(Guid id)
        {
            var customer = _db.customers.Find(id);
            if (customer != null)
            {
                _db.customers.Remove(customer);
                _db.SaveChanges();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
