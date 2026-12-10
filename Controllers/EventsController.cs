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
    public EventsController(IEventService events) => _events = events;

    public async Task<IActionResult> Index() =>
        View(await _events.GetMyEventsAsync(User.GetOrganizationId()));

    [HttpGet]
    public IActionResult Create() => View(new EventFormViewModel());

    [HttpPost]
    public async Task<IActionResult> Create(EventFormViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var result = await _events.CreateAsync(User.GetOrganizationId(), model);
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
        var model = await _events.GetForEditAsync(id, User.GetOrganizationId());
        return model is null ? NotFound() : View(model);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, EventFormViewModel model)
    {
        model.Id = id;   // route ka id hi sahi mano, form ka hidden field nahi
        if (!ModelState.IsValid) return View(model);

        var result = await _events.UpdateAsync(User.GetOrganizationId(), model);
        if (!result.Success)
        {
            if (result.Error == "Event not found.") return NotFound();
            ModelState.AddModelError(string.Empty, result.Error!);
            return View(model);
        }

        TempData["Success"] = "Event updated successfully.";
        return RedirectToAction(nameof(Details), new { id });
    }

    public async Task<IActionResult> Details(int id)
    {
        var ev = await _events.GetByIdAsync(id, User.GetOrganizationId());
        return ev is null ? NotFound() : View(ev);   // dusre org ka event bhi 404 deta hai
    }
}