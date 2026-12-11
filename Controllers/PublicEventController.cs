using EventMgmtRegn.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EventMgmtRegn.Controllers;

[AllowAnonymous]
public class PublicEventController : Controller
{
    private readonly IPublicEventService _public;
    private readonly IRegistrationService _registration;

    public PublicEventController(IPublicEventService publicEvents, IRegistrationService registration)
    {
        _public = publicEvents;
        _registration = registration;
    }

    [HttpGet("/event/{slug}")]
    public async Task<IActionResult> Show(string slug)
    {
        var vm = await _public.GetPageAsync(slug);
        return vm is null ? NotAvailable() : View(vm);
    }

    [HttpPost("/event/{slug}/register")]
    public async Task<IActionResult> Register(string slug, int ticketCategoryId)
    {
        var baseUrl = $"{Request.Scheme}://{Request.Host}";
        var outcome = await _registration.RegisterAsync(slug, ticketCategoryId, Request.Form, baseUrl);

        if (outcome.NotFound) return NotAvailable();

        if (outcome.Success)
        {
            TempData["EmailSent"] = outcome.EmailSent;
            // Redirect: refresh karne par form dobara submit nahi hota
            return RedirectToAction(nameof(Registered), new { slug, code = outcome.Code });
        }

        return View("Show", outcome.Page);   // galti: bhara hua form errors ke saath
    }

    [HttpGet("/event/{slug}/registered/{code}")]
    public async Task<IActionResult> Registered(string slug, string code)
    {
        var receipt = await _registration.GetReceiptAsync(slug, code);
        return receipt is null ? NotAvailable() : View(receipt);
    }

    // Ticket ka QR code (PNG). ?download=true par file ki tarah download hota hai.
    [HttpGet("/event/{slug}/registered/{code}/qr.png")]
    public async Task<IActionResult> TicketQr(string slug, string code, bool download = false)
    {
        var png = await _registration.GetTicketQrAsync(slug, code, $"{Request.Scheme}://{Request.Host}");
        if (png is null) return NotAvailable();

        Response.Headers.CacheControl = "private, max-age=3600";

        // Yahan tak aaya matlab code ka format sahi hai, isliye file ke naam me daalna safe hai
        var fileName = $"ticket-{code.Trim().ToUpperInvariant()}.png";
        return download ? File(png, "image/png", fileName) : File(png, "image/png");
    }

    private IActionResult NotAvailable()
    {
        Response.StatusCode = 404;
        return View("NotAvailable");
    }
}