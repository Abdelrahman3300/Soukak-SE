using graduation.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace graduation.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    private readonly graduationDbContext _context;

    public HomeController(graduationDbContext context, ILogger<HomeController> logger)
    {
        _context = context;
        _logger = logger;
    }

    public IActionResult Index()
    {
        var obj = new HomeViewModel();
        obj.Products = _context.Products.Take(12).ToList();
        obj.Categories = _context.Categories.ToList();
        return View(obj);
    }

    public IActionResult Logout()
    {
        return RedirectToAction("Login", "Customers");
    }

    public IActionResult About()
    {
        return View();
    }

    public IActionResult FeedBack()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }

    public IActionResult Login()
    {
        return RedirectToAction("Login", "Customers");
    }

    public IActionResult StoreSign()
    {
        return RedirectToAction("Login", "Store");
    }

    public IActionResult UserSign()
    {
        return RedirectToAction("Signup", "Customers");
    }
    


}
