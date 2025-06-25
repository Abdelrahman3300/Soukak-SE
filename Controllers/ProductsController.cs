using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using graduation.Models;
using System.Collections.Immutable;

namespace graduation.Controllers
{
    public class ProductsController : Controller
    {
        private readonly graduationDbContext _context;

        public ProductsController(graduationDbContext context)
        {
            _context = context;
        }

        // GET: Products
        public async Task<IActionResult> Index()
        {
            var productsWithReviews = await _context.Products
                .Include(p => p.Reviews)
                .ToListAsync();
            return View(productsWithReviews);
        }

        // GET: Products/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var product = await _context.Products
                .Include(p => p.Reviews)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (product == null)
            {
                return NotFound();
            }

            if (id == null)
            {
                return NotFound();
            }

            var products = await _context.Products
                .FirstOrDefaultAsync(m => m.Id == id);
            if (products == null)
            {
                return NotFound();
            }

            return View(products);
        }

        // GET: Products/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Products/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Name,Description,Price,ImageUrl,IdStore,Category")] Products products)
        {
          
      
            if (ModelState.IsValid)
            {
                _context.Add(products);
                await _context.SaveChangesAsync();
                // With the following code to pass the store id:
                return RedirectToAction("Dashboard", "Stores", products.IdStore );
            }
            // Attempt to get the store name and id from the product's navigation property

            return RedirectToAction("Dashboard", "Stores", products.IdStore );
        }

        

        //Products/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit([Bind("Id,Name,Description,Price,ImageUrl,IdStore,Category")] Products products)
        {   
              
                    _context.Update(products);
                    await _context.SaveChangesAsync();
                    
                    return RedirectToAction("Dashboard", "Stores", new { products.IdStore });
               
        }

        
        // GET: Products/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var products = await _context.Products
                .FirstOrDefaultAsync(m => m.Id == id);
            if (products == null)
            {
                return NotFound();
            }

            return RedirectToAction("Dashborad","Stores",products.IdStore);
        }

        // POST: Products/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)

        {
            var products = await _context.Products.FindAsync(id);
            if (products != null)
            {
                _context.Products.Remove(products);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction("Dashboard","Stores", products.IdStore);
        }

        private bool ProductsExists(int id)
        {
            return _context.Products.Any(e => e.Id == id);
        }

        public async Task<IActionResult> Search(string searchString)
        {
            if (string.IsNullOrEmpty(searchString))
            {
                var allProducts = await _context.Products.ToListAsync();
                return View("Index", allProducts);
            }
            var products = await _context.Products
                .Where(p => (p.Name != null && p.Name.Contains(searchString)) ||
                            (p.Description != null && p.Description.Contains(searchString)))
                .ToListAsync();
            return View("Index", products);
        }

        public async Task<IActionResult> FilterByCategory(int categoryId)
        {
            var products = await _context.Products
                .Where(p => p.Category != null && p.Category.Any(c => c.Id == categoryId))
                .ToListAsync();
            return View("Index", products);
        }
        //Get by Price
        public async Task<IActionResult> FilterByPrice(decimal minPrice, decimal maxPrice)
        {
            var products = await _context.Products
                .Where(p => p.Price >= minPrice && p.Price <= maxPrice)
                .OrderBy(p => p.Price)
                .ToListAsync();
            return View("Index", products);
        }
        // Get products by review rating
        public async Task<IActionResult> FilterByRate(double minRate)
        {
            var products = await _context.Products
                .Where(p => p.Reviews != null && p.Reviews.Any())
                .Select(p => new
                {
                    Product = p,
                    AvgRating = p.Reviews != null && p.Reviews.Any() ? p.Reviews.Average(r => r.Rating) : 0
                })
                .Where(x => x.AvgRating >= minRate)
                .OrderByDescending(x => x.AvgRating)
                .Select(x => x.Product)
                .ToListAsync();

            return View("Index", products);
        }
        // POST: Products/RemoveFavourite/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RemoveFavourite(int id, int favIndex)
        {
            var customer = await _context.Customers
                .Include(c => c.favourite)
                .FirstOrDefaultAsync(); // Replace with actual user identification

            if (customer == null)
            {
                return NotFound();
            }

            if (customer.favourite != null)
            {
                var productToRemove = customer.favourite.FirstOrDefault(p => p.Id == id);
                if (productToRemove != null)
                {
                    customer.favourite.Remove(productToRemove);
                    await _context.SaveChangesAsync();
                }
            }

            // Optionally, you can use favIndex for UI purposes or redirect accordingly
            return RedirectToAction("Edit", "Customers"); // Adjust as needed
        }

        // POST: Products/AddFavourite/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddFavourite(int id)
        {
            var customer = await _context.Customers
                .Include(c => c.favourite)
                .FirstOrDefaultAsync(); // Replace with actual user identification
            if (customer == null)
            {
                return NotFound();
            }
            var productToAdd = await _context.Products.FindAsync(id);
            if (productToAdd != null && customer.favourite != null && !customer.favourite.Contains(productToAdd))
            {
                customer.favourite.Add(productToAdd);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction("Edit", "Customers"); // Adjust as needed
        }



    }
}
