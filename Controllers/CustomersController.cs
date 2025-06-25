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
    public class CustomersController : Controller
    {
        private readonly graduationDbContext _context;

        public CustomersController(graduationDbContext context)
        {
            _context = context;
        }

        // GET: Customers
        public IActionResult Index()
        {
            return RedirectToAction("index", "Products");
        }

        // GET: Customers/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var customers = await _context.Customers
                .FirstOrDefaultAsync(m => m.Id == id);
            if (customers == null)
            {
                return NotFound();
            }

            return View(customers);
        }

        // GET: Customers/signup
        public IActionResult Signup()
        {
            return View();
        }

        // POST: Customers/signup
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Signup(string email, string password)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                ModelState.AddModelError(string.Empty, "Email and password are required.");
                return View();
            }

            // Check if email already exists
            if (_context.Customers.Any(c => c.Email == email))
            {
                ModelState.AddModelError(string.Empty, "Email is already registered.");
                return View();
            }

            var customer = new Customers
            {
                Email = email,
                Password = password,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.Customers.Add(customer);
            await _context.SaveChangesAsync();

            TempData["CustomerId"] = customer.Id;
            TempData["CustomerEmail"] = customer.Email;

            return RedirectToAction("Index", "Products");
        }

        // GET: Customers/Edit
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return View();
            }

            // With this line to include the favorite list:
            var customers = await _context.Customers
                .Include(c => c.favourite)
                .FirstOrDefaultAsync(c => c.Id == id);
            if (customers == null)
            {
                return NotFound();
            }
            return View(customers);
        }

        // POST: Customers/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Email,PhoneNumber,CreatedAt,UpdatedAt,Password")] Customers customers)
        {
            if (id != customers.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(customers);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CustomersExists(customers.Id))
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
            return View(customers);
        }

        // GET: Customers/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var customers = await _context.Customers
                .FirstOrDefaultAsync(m => m.Id == id);
            if (customers == null)
            {
                return NotFound();
            }

            return View(customers);
        }

        // POST: Customers/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var customers = await _context.Customers.FindAsync(id);
            if (customers != null)
            {
                _context.Customers.Remove(customers);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        // check if the customer exists
        private bool CustomersExists(int id)
        {
            return _context.Customers.Any(e => e.Id == id);
        }

        // GET: Customers/Login
        public IActionResult Login()
        {
            return View();

        }
        // POST: Customers/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string email, string password)
        {
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                ModelState.AddModelError(string.Empty, "Email and password are required.");
                return View();
            }

            var user = await _context.Customers
                .FirstOrDefaultAsync(u => u.Email == email && u.Password == password);

            if (user == null)
            {
                ModelState.AddModelError(string.Empty, "Invalid login attempt.");
                return View();
            }


            TempData["CustomerId"] = user.Id;
            TempData["CustomerEmail"] = user.Email;
            return RedirectToAction("Index", "Customers");
        }


        // Returns the Details view with a single Customer's data
        // GET: Customers/View/5
        [HttpGet]
        [Route("Customers/View/{id:int}")]
        public async Task<IActionResult> View(int id)
        {
            if (!TempData.ContainsKey("CustomerId") || TempData["CustomerId"] == null)
            {
                ModelState.AddModelError(string.Empty, "ID not found.");
                return View();
            }

            int customerId = Convert.ToInt32(TempData["CustomerId"]);

            var customer = await _context.Customers
                .Include(c => c.favourite)
                .Include(c => c.Reviews)
                .FirstOrDefaultAsync(c => c.Id == customerId);

            if (customer == null)
            {
                ModelState.AddModelError(string.Empty, "Object emty.");
                return View();
            }

            return View("View", customer);
        }

        // GET: Customers/Logout
        public IActionResult Logout()
        {
            TempData["CustomerId"] = null;
            TempData["CustomerEmail"] = null;
            return RedirectToAction("Index", "Customers");

        }
    }
}
