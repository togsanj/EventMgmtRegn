using EventMgmtRegn.Extensions;
using EventMgmtRegn.Interfaces;
using EventMgmtRegn.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EventMgmtRegn.Controllers;

[Authorize]
public class TicketsController : Controller
{
    private readonly ITicketService _tickets;
    public TicketsController(ITicketService tickets) => _tickets = tickets;

    private int OrgId => User.GetOrganizationId();

    [HttpGet]
    public async Task<IActionResult> Index(int eventId)
    {
        var vm = await _tickets.GetPageAsync(eventId, OrgId);
        return vm is null ? NotFound() : View(vm);
    }

    // ---------- Registration window aur maximum ----------

    [HttpPost]
    public async Task<IActionResult> SaveSettings(int eventId, RegistrationSettingsViewModel model)
    {
        model.EventId = eventId;
        if (!ModelState.IsValid) return await RedisplayAsync(eventId, model);

        var result = await _tickets.SaveSettingsAsync(OrgId, model);
        if (result.NotFound) return NotFound();
        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.Error!);
            return await RedisplayAsync(eventId, model);
        }

        TempData["Success"] = "Registration settings saved.";
        return RedirectToAction(nameof(Index), new { eventId });
    }

    private async Task<IActionResult> RedisplayAsync(int eventId, RegistrationSettingsViewModel posted)
    {
        var vm = await _tickets.GetPageAsync(eventId, OrgId);
        if (vm is null) return NotFound();

        vm.Settings = posted;   // user ne jo bhara tha wahi errors ke saath dikhao
        return View("Index", vm);
    }

    // ---------- Categories ----------

    [HttpGet]
    public async Task<IActionResult> EditCategory(int eventId, int id = 0)
    {
        var model = await _tickets.GetCategoryFormAsync(OrgId, eventId, id);
        return model is null ? NotFound() : View(model);
    }

    [HttpPost]
    public async Task<IActionResult> EditCategory(int eventId, int id, TicketCategoryViewModel model)
    {
        model.EventId = eventId;
        model.Id = id;   // route ka id hi sahi mano
        if (!ModelState.IsValid) return View(model);

        var result = await _tickets.SaveCategoryAsync(OrgId, model);
        if (result.NotFound) return NotFound();
        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.Error!);
            return View(model);
        }

        TempData["Success"] = "Ticket category saved.";
        return RedirectToAction(nameof(Index), new { eventId });
    }

    [HttpPost]
    public async Task<IActionResult> DeleteCategory(int eventId, int id)
    {
        var result = await _tickets.DeleteCategoryAsync(OrgId, eventId, id);
        if (result.NotFound) return NotFound();

        if (result.Success) TempData["Success"] = "Ticket category removed.";
        else TempData["Error"] = result.Error;

        return RedirectToAction(nameof(Index), new { eventId });
    }
}