using EventMgmtRegn.Extensions;
using EventMgmtRegn.Interfaces;
using EventMgmtRegn.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EventMgmtRegn.Controllers;

[Authorize]
public class LandingPageController : Controller
{
    private readonly ILandingPageService _landing;
    public LandingPageController(ILandingPageService landing) => _landing = landing;

    private int OrgId => User.GetOrganizationId();

    // ---------- Builder ----------

    [HttpGet]
    public async Task<IActionResult> Edit(int eventId)
    {
        var vm = await _landing.GetEditorAsync(eventId, OrgId);
        return vm is null ? NotFound() : View(vm);
    }

    [HttpGet]
    public async Task<IActionResult> Preview(int eventId)
    {
        var vm = await _landing.GetPreviewAsync(eventId, OrgId);
        return vm is null ? NotFound() : View(vm);
    }

    // ---------- Appearance ----------

    [HttpPost]
    public async Task<IActionResult> SaveSettings(int eventId, LandingSettingsViewModel model)
    {
        model.EventId = eventId;
        if (!ModelState.IsValid) return await RedisplayEditorAsync(eventId, model);

        var result = await _landing.SaveSettingsAsync(OrgId, model);
        if (result.NotFound) return NotFound();
        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.Error!);
            return await RedisplayEditorAsync(eventId, model);
        }

        TempData["Success"] = "Page appearance saved.";
        return RedirectToAction(nameof(Edit), new { eventId });
    }

    private async Task<IActionResult> RedisplayEditorAsync(int eventId, LandingSettingsViewModel posted)
    {
        var vm = await _landing.GetEditorAsync(eventId, OrgId);
        if (vm is null) return NotFound();

        posted.ExistingHeroImagePath = vm.Settings.ExistingHeroImagePath;
        vm.Settings = posted;   // user ne jo bhara tha wahi dikhao, errors ke saath
        return View("Edit", vm);
    }

    // ---------- Sections ----------

    [HttpPost]
    public async Task<IActionResult> AddSection(int eventId, string sectionType)
    {
        var result = await _landing.AddSectionAsync(OrgId, eventId, sectionType);
        if (result.NotFound) return NotFound();
        if (!result.Success)
        {
            TempData["Error"] = result.Error;
            return RedirectToAction(nameof(Edit), new { eventId });
        }

        // Naya section banate hi uska content bharne ke liye khol do
        return RedirectToAction(nameof(EditSection), new { eventId, id = result.Id });
    }

    [HttpGet]
    public async Task<IActionResult> EditSection(int eventId, int id)
    {
        var model = await _landing.GetSectionFormAsync(OrgId, eventId, id);
        return model is null ? NotFound() : View(model);
    }

    [HttpPost]
    public async Task<IActionResult> EditSection(int eventId, int id, SectionFormViewModel model)
    {
        model.EventId = eventId;
        model.Id = id;   // route ka id hi sahi, form ka nahi
        if (!ModelState.IsValid) return await RedisplaySectionAsync(model);

        var result = await _landing.SaveSectionAsync(OrgId, model);
        if (result.NotFound) return NotFound();
        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.Error!);
            return await RedisplaySectionAsync(model);
        }

        TempData["Success"] = "Section saved.";
        return RedirectToAction(nameof(Edit), new { eventId });
    }

    private async Task<IActionResult> RedisplaySectionAsync(SectionFormViewModel posted)
    {
        var current = await _landing.GetSectionFormAsync(OrgId, posted.EventId, posted.Id);
        if (current is null) return NotFound();

        posted.SectionType = current.SectionType;
        posted.ExistingImagePath = current.ExistingImagePath;
        return View("EditSection", posted);
    }

    [HttpPost]
    public async Task<IActionResult> MoveUp(int eventId, int id) =>
        await AfterAsync(eventId, await _landing.MoveSectionAsync(OrgId, eventId, id, true));

    [HttpPost]
    public async Task<IActionResult> MoveDown(int eventId, int id) =>
        await AfterAsync(eventId, await _landing.MoveSectionAsync(OrgId, eventId, id, false));

    [HttpPost]
    public async Task<IActionResult> ToggleVisibility(int eventId, int id) =>
        await AfterAsync(eventId, await _landing.ToggleSectionAsync(OrgId, eventId, id));

    [HttpPost]
    public async Task<IActionResult> DeleteSection(int eventId, int id)
    {
        var result = await _landing.DeleteSectionAsync(OrgId, eventId, id);
        if (result.Success) TempData["Success"] = "Section removed.";
        return await AfterAsync(eventId, result);
    }

    private Task<IActionResult> AfterAsync(int eventId, EventMgmtRegn.Models.ServiceResult result) =>
        Task.FromResult<IActionResult>(result.NotFound
            ? NotFound()
            : RedirectToAction(nameof(Edit), new { eventId }));
}