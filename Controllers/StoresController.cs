using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using graduation.Models;
using AspNetCoreGeneratedDocument;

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

            var store = await _context.Stores
                .FirstOrDefaultAsync(m => m.Id == id);
            if (store == null)
            {
                return NotFound();
            }

            return View(store);
        }

        // GET: Stores/Signup
        public IActionResult Signup()
        {
            return View();
        }

        // POST: Stores/Signup
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Signup([Bind("Name,Email,Phone,TaxNumber,Password")] Stores stores)
        {
            // Auto-generate a unique Id for the new store
            int newId = 1;
            if (_context.Stores.Any())
            {
                newId = _context.Stores.Max(s => s.Id) + 1;
            }
            stores.Id = newId;

            // Only reserve Name, Email, TaxNumber, and Password
            if (ModelState.IsValid)
            {
                _context.Add(stores);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Dashboard), new { IdStore = stores.Id });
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

        // GET: Stores/Search
        public async Task<IActionResult> Search(string searchString)
        {
            if (string.IsNullOrEmpty(searchString))
            {
                var allStores = await _context.Stores.ToListAsync();
                return View("Index", allStores);
            }
            var stores = await _context.Stores
                .Where(s => (s.Name ?? string.Empty).Contains(searchString) || (s.Description ?? string.Empty).Contains(searchString))
                .ToListAsync();
            return View("Index", stores);
        }

        public async Task<IActionResult> SearchByCategory(int categoryId)
        {
            var stores = await _context.Stores
                .Where(s => s.Category != null && s.Category.Any(c => c.Id == categoryId))
                .ToListAsync();
            return View("Index", stores);
        }

        public async Task<IActionResult> SearchByLocation(int locationId)
        {
            var stores = await _context.Stores
                .Where(s => s.Locations != null && s.Locations.Any(l => l.Id == locationId))
                .ToListAsync();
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


            
            return RedirectToAction("Dashboard", new { storeId = store.Id });
         
        }

        //Get: Stores/StoreProfile
        [HttpGet]
        public IActionResult StoreProfile(int storeId)
        {
            var store = _context.Stores.Find(storeId);
            ViewBag.StoreId = storeId;
            ViewBag.StoreName = store?.Name;
            if (store == null)
            {
                return NotFound();
            }
            return View(store);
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

            // Save changes to the store profile
            var existingStore = _context.Stores.Find(store.Id);
            if (existingStore == null)
            {
                return NotFound();
            }

            existingStore.Name = store.Name;
            existingStore.PhoneNumber = store.PhoneNumber;
            existingStore.Email = store.Email;
            existingStore.LinkLocation = store.LinkLocation;
            existingStore.Description = store.Description;
            existingStore.TaxNumber = store.TaxNumber;
            existingStore.Password = store.Password;

            _context.SaveChanges();

            return RedirectToAction("StoreProfile", new { storeId = store.Id });
        }

        // GET: Stores/Logout
        [HttpGet]
        public IActionResult Logout()
        {
            return RedirectToAction(nameof(Login));
        }


        public IActionResult Dashboard(int storeId)
        {
            var products = _context.Products
                .Where(p => p.IdStore == storeId)
                .ToList();
            ViewBag.StoreName = _context.Stores.Find(storeId)?.Name;
            ViewBag.StoreId = storeId;
            return View(products);
        }

    }
}
