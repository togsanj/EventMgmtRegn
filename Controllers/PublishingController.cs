using EventMgmtRegn.Extensions;
using EventMgmtRegn.Interfaces;
using EventMgmtRegn.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EventMgmtRegn.Controllers;

[Authorize]
public class PublishingController : Controller
{
    private readonly IPublishingService _publishing;
    public PublishingController(IPublishingService publishing) => _publishing = publishing;

    private int OrgId => User.GetOrganizationId();

    [HttpGet]
    public async Task<IActionResult> Index(int eventId)
    {
        var vm = await _publishing.GetPanelAsync(eventId, OrgId);
        return vm is null ? NotFound() : View(vm);
    }

    [HttpPost]
    public async Task<IActionResult> Publish(int eventId) =>
        Back(eventId, await _publishing.PublishAsync(OrgId, eventId),
            "Event published. Anyone with the link can now open it.");

    [HttpPost]
    public async Task<IActionResult> Unpublish(int eventId) =>
        Back(eventId, await _publishing.UnpublishAsync(OrgId, eventId),
            "Event unpublished. The public link no longer works.");

    [HttpPost]
    public async Task<IActionResult> CloseRegistrations(int eventId) =>
        Back(eventId, await _publishing.SetRegistrationClosedAsync(OrgId, eventId, true),
            "Registrations are now closed.");

    [HttpPost]
    public async Task<IActionResult> ReopenRegistrations(int eventId) =>
        Back(eventId, await _publishing.SetRegistrationClosedAsync(OrgId, eventId, false),
            "Registrations are open again.");

    private IActionResult Back(int eventId, ServiceResult result, string successMessage)
    {
        if (result.NotFound) return NotFound();
        if (result.Success) TempData["Success"] = successMessage;
        else TempData["Error"] = result.Error;
        return RedirectToAction(nameof(Index), new { eventId });
    }
}