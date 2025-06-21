using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using graduation.Models;

namespace graduation.Controllers
{
    public class StoresController : Controller
    {
        private readonly graduationDbContext _context;

        public StoresController(graduationDbContext context)
        {
            _context = context;
        }

        // GET: Stores
        public async Task<IActionResult> Index()
        {
            return View(await _context.Stores.ToListAsync());
        }

        // GET: Stores/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var stores = await _context.Stores
                .FirstOrDefaultAsync(m => m.Id == id);
            if (stores == null)
            {
                return NotFound();
            }

            return View(stores);
        }

        // GET: Stores/Signup
        public IActionResult Signup()
        {
            return View();
        }

        // POST: Stores/Signup
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Name,PhoneNumber,Email,LinkLocation,Description,TaxNumber,Password")] Stores stores)
        {
            if (ModelState.IsValid)
            {
                _context.Add(stores);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(stores);
        }

        // GET: Stores/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var stores = await _context.Stores.FindAsync(id);
            if (stores == null)
            {
                return NotFound();
            }
            return View(stores);
        }

        // POST: Stores/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,PhoneNumber,Email,LinkLocation,Description,TaxNumber,Password")] Stores stores)
        {
            if (id != stores.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(stores);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!StoresExists(stores.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(stores);
        }

        // GET: Stores/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var stores = await _context.Stores
                .FirstOrDefaultAsync(m => m.Id == id);
            if (stores == null)
            {
                return NotFound();
            }

            return View(stores);
        }

        // POST: Stores/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var stores = await _context.Stores.FindAsync(id);
            if (stores != null)
            {
                _context.Stores.Remove(stores);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool StoresExists(int id)
        {
            return _context.Stores.Any(e => e.Id == id);
        }

        //Get: Stores/Search
        public async Task<IActionResult> Search(string searchString)
        {
            if (string.IsNullOrEmpty(searchString))
            {
                return View(_context.Stores.ToList());
            }
            var stores = _context.Stores
                .Where(s => s.Name.Contains(searchString) || s.Description.Contains(searchString))
                .ToList();
            return View(stores);
        }

        public async Task<IActionResult> SearchByCategory(int categoryId)
        {
            var stores = _context.Stores
                .Where(s => s.Category.Any(c => c.Id == categoryId))
                .ToList();
            return View("Index", stores);
        }

        public async Task<IActionResult> SearchByLocation(int locationId)
        {
            var stores = _context.Stores
                .Where(s => s.Locations.Any(l => l.Id == locationId))
                .ToList();
            return View("Index", stores);
        }

        // GET: Stores/Login
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        // POST: Stores/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string email, string password)
        {
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                ModelState.AddModelError(string.Empty, "Email and Password are required.");
                return View();
            }

            var store = await _context.Stores
                .FirstOrDefaultAsync(s => s.Email == email && s.Password == password);

            if (store == null)
            {
                ModelState.AddModelError(string.Empty, "Invalid login attempt.");
                return View();
            }

            // TODO: Set authentication cookie/session as needed

            return RedirectToAction(nameof(Index));
        }


        // GET: Stores/StoreProfile
        [HttpGet]
        public async Task<IActionResult> StoreProfile(int? id)
        {
            if (id.HasValue)
                return View(await _context.Stores.FirstAsync(p => p.Id == id));

            return View();
        }

        // GET: Stores/EditStoreProfile
        [HttpGet]
        public IActionResult EditStoreProfile()
        {
            return View();
        }


        // POST: Stores/EditStoreProfile
        [HttpPost]
        public IActionResult EditStoreProfile(Stores store)
        {
            if (!ModelState.IsValid)
            {
                return View(store);
            }

            return RedirectToAction(nameof(StoreProfile));
        }
    }
}
