using EventMgmtRegn.Extensions;
using EventMgmtRegn.Interfaces;
using EventMgmtRegn.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EventMgmtRegn.Controllers;

[Authorize]
public class EventsController : Controller
{
    private readonly IEventService _events;
    private readonly IEventManagementService _management;

    public EventsController(IEventService events, IEventManagementService management)
    {
        _events = events;
        _management = management;
    }

    private int OrgId => User.GetOrganizationId();

    public async Task<IActionResult> Index() =>
        View(await _events.GetMyEventsAsync(OrgId));

    [HttpGet]
    public IActionResult Create() => View(new EventFormViewModel());

    [HttpPost]
    public async Task<IActionResult> Create(EventFormViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var result = await _events.CreateAsync(OrgId, model);
        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.Error!);
            return View(model);
        }

        TempData["Success"] = "Event created successfully.";
        return RedirectToAction(nameof(Details), new { id = result.EventId });
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var model = await _events.GetForEditAsync(id, OrgId);
        return model is null ? NotFound() : View(model);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, EventFormViewModel model)
    {
        model.Id = id;
        if (!ModelState.IsValid) return View(model);

        var result = await _events.UpdateAsync(OrgId, model);
        if (!result.Success)
        {
            if (result.Error == "Event not found.") return NotFound();
            ModelState.AddModelError(string.Empty, result.Error!);
            return View(model);
        }

        TempData["Success"] = "Event updated successfully.";
        return RedirectToAction(nameof(Details), new { id });
    }

    // Event management dashboard
    public async Task<IActionResult> Details(int id)
    {
        var vm = await _management.GetDashboardAsync(id, OrgId);
        return vm is null ? NotFound() : View(vm);   // dusre org ka event bhi 404
    }

    [HttpPost]
    public async Task<IActionResult> Cancel(int id)
    {
        var result = await _management.CancelAsync(OrgId, id);
        if (result.NotFound) return NotFound();

        if (result.Success) TempData["Success"] = "Event cancelled. The public page is no longer available.";
        else TempData["Error"] = result.Error;

        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _management.DeleteAsync(OrgId, id);
        if (result.NotFound) return NotFound();

        if (!result.Success)
        {
            TempData["Error"] = result.Error;
            return RedirectToAction(nameof(Details), new { id });
        }

        TempData["Success"] = "Event deleted.";
        return RedirectToAction(nameof(Index));
    }
}