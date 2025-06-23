using graduation.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using System.Net;
using System.Net.Mail;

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

    public IActionResult Contact()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Contact(string name, string email, string message)
    {
        if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(message))
        {
            ModelState.AddModelError("", "All fields are required.");
            return View();
        }

        try
        {
            var mailMessage = new MailMessage
            {
                From = new MailAddress("your-email@example.com"), // Replace with your sender email
                Subject = "Contact Form Submission",
                Body = $"Name: {name}\nEmail: {email}\nMessage: {message}",
                IsBodyHtml = false
            };
            mailMessage.To.Add("alaashendy25@gmail.com");

            using (var smtp = new SmtpClient("smtp.example.com", 587)) // Replace with your SMTP server and port
            {
                smtp.Credentials = new NetworkCredential("your-email@example.com", "your-email-password"); // Replace with your credentials
                smtp.EnableSsl = true;
                await smtp.SendMailAsync(mailMessage);
            }

            ViewBag.Message = "Your message has been sent successfully.";
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error sending contact email.");
            ModelState.AddModelError("", "There was an error sending your message. Please try again later.");
        }

        return RedirectToAction("Login", "Customers");
    }

}
