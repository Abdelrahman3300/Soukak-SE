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
        return View();
    }
    public IActionResult About()
    {
        return View();
    }
    public IActionResult Login()
    {
        return View("~/Views/Login/Login.cshtml");
    }

    public IActionResult StoreSign()
    {
        return View("~/Views/Login/StoreSign.cshtml");
    }

    public IActionResult UserSign()
    {
        return View("~/Views/Login/UserSign.cshtml");
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
