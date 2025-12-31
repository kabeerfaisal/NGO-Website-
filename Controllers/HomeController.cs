using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GiveAID.Models;
using GiveAID.Data;

namespace GiveAID.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly ApplicationDbContext _context;

    public HomeController(ILogger<HomeController> logger, ApplicationDbContext context)
    {
        _logger = logger;
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        ViewBag.Causes = await _context.DonationCauses.Take(6).ToListAsync();
        ViewBag.Partners = await _context.Partners.ToListAsync();
        ViewBag.Programs = await _context.EventPrograms.Take(3).ToListAsync();
        return View();
    }

    public IActionResult AboutUs()
    {
        return View();
    }

    public IActionResult HelpCentre()
    {
        return View();
    }

    public IActionResult OurPartners()
    {
        var partners = _context.Partners.ToList();
        return View(partners);
    }

    [HttpGet]
    public IActionResult Contact()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Contact(ContactQuery query)
    {
        if (ModelState.IsValid)
        {
            _context.ContactQueries.Add(query);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Your message has been sent successfully! We'll get back to you soon.";
            return RedirectToAction(nameof(Contact));
        }
        return View(query);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
