using EventMgmtRegn.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EventMgmtRegn.Controllers;

[AllowAnonymous]
public class PublicEventController : Controller
{
    private readonly IPublicEventService _public;
    private readonly IRegistrationService _registrations;

    public PublicEventController(IPublicEventService publicEvents, IRegistrationService registrations)
    {
        _public = publicEvents;
        _registrations = registrations;
    }

    [HttpGet("/event/{slug}")]
    public async Task<IActionResult> Show(string slug)
    {
        var vm = await _public.GetPageAsync(slug);
        return vm is null ? Unavailable() : View(vm);
    }

    [HttpPost("/event/{slug}/register")]
    public async Task<IActionResult> Register(string slug)
    {
        var outcome = await _registrations.RegisterAsync(slug, Request.Form);

        if (outcome.Code != null)
        {
            TempData["EmailSent"] = outcome.EmailSent;
            return RedirectToAction(nameof(Confirmation), new { slug, code = outcome.Code });
        }

        return outcome.Page is null ? Unavailable() : View("Show", outcome.Page);
    }

    [HttpGet("/event/{slug}/confirmation/{code}")]
    public async Task<IActionResult> Confirmation(string slug, string code)
    {
        var details = await _registrations.GetConfirmationAsync(slug, code);
        return details is null ? NotFound() : View(details);
    }

    private IActionResult Unavailable()
    {
        Response.StatusCode = 404;
        return View("NotAvailable");
    }
}