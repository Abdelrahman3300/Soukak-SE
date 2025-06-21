using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using graduation.Models;

namespace graduation.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    public IActionResult Index()
    {
        return RedirectToAction("Login", "Customers");
    }

    
  
    public IActionResult Logout()
    {
        return RedirectToAction("Index", "Home");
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


}
