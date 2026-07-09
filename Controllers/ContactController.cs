using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RomanPortfolio.Data;
using RomanPortfolio.Models;
using RomanPortfolio.Services;

namespace RomanPortfolio.Controllers;

public class ContactController : Controller
{
    private readonly PortfolioContext _db;
    private readonly IPortfolioService _portfolio;
    private readonly IEmailService _email;
    private readonly IConfiguration _config;

    private const string SessionKey = "IsAdmin";

    public ContactController(PortfolioContext db, IPortfolioService portfolio, IEmailService email, IConfiguration config)
    {
        _db = db;
        _portfolio = portfolio;
        _email = email;
        _config = config;
    }

    // POST from the contact form on the home page.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Submit([Bind(Prefix = "Contact")] ContactMessage contact)
    {
        if (!ModelState.IsValid)
        {
            // Redisplay the home page with the entered values and validation messages.
            var invalidModel = await _portfolio.BuildViewModelAsync(contact);
            TempData["ScrollTo"] = "contact";
            return View("~/Views/Home/Index.cshtml", invalidModel);
        }

        contact.CreatedAt = DateTime.UtcNow;
        contact.IsRead = false;
        _db.ContactMessages.Add(contact);
        await _db.SaveChangesAsync();

        // Also email a copy to the site owner. Failure here won't break the form —
        // the message is already safely stored in the inbox.
        await _email.SendContactNotificationAsync(contact);

        TempData["ContactSuccess"] = $"Thanks {contact.Name}! Your message has been sent.";
        return Redirect("/#contact");
    }

    // --- Simple session-protected inbox for reading messages ---

    [HttpGet]
    public IActionResult Login() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Login(string password)
    {
        var expected = _config["Admin:Password"] ?? "changeme";
        if (password == expected)
        {
            HttpContext.Session.SetString(SessionKey, "true");
            return RedirectToAction(nameof(Inbox));
        }

        ViewBag.Error = "Incorrect password.";
        return View();
    }

    [HttpGet]
    public async Task<IActionResult> Inbox()
    {
        if (HttpContext.Session.GetString(SessionKey) != "true")
            return RedirectToAction(nameof(Login));

        var messages = await _db.ContactMessages
            .OrderByDescending(m => m.CreatedAt)
            .ToListAsync();

        return View(messages);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MarkRead(int id)
    {
        if (HttpContext.Session.GetString(SessionKey) != "true")
            return RedirectToAction(nameof(Login));

        var msg = await _db.ContactMessages.FindAsync(id);
        if (msg != null)
        {
            msg.IsRead = true;
            await _db.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Inbox));
    }

    [HttpGet]
    public IActionResult Logout()
    {
        HttpContext.Session.Remove(SessionKey);
        return RedirectToAction("Index", "Home");
    }
}
