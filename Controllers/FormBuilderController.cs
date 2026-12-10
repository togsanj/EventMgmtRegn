using EventMgmtRegn.Extensions;
using EventMgmtRegn.Interfaces;
using EventMgmtRegn.Models;
using EventMgmtRegn.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EventMgmtRegn.Controllers;

[Authorize]
public class FormBuilderController : Controller
{
    private readonly IFormBuilderService _forms;
    public FormBuilderController(IFormBuilderService forms) => _forms = forms;

    private int OrgId => User.GetOrganizationId();

    [HttpGet]
    public async Task<IActionResult> Index(int eventId)
    {
        var vm = await _forms.GetBuilderAsync(eventId, OrgId);
        return vm is null ? NotFound() : View(vm);
    }

    [HttpPost]
    public async Task<IActionResult> AddPreset(int eventId, string presetKey)
    {
        var result = await _forms.AddPresetAsync(OrgId, eventId, presetKey);
        return Back(eventId, result, "Field added to the form.");
    }

    [HttpGet]
    public async Task<IActionResult> EditField(int eventId, int id = 0)
    {
        var model = await _forms.GetFieldFormAsync(OrgId, eventId, id);
        return model is null ? NotFound() : View(model);
    }

    [HttpPost]
    public async Task<IActionResult> EditField(int eventId, int id, FormFieldViewModel model)
    {
        model.EventId = eventId;
        model.Id = id;   // route ka id hi sahi mano
        if (!ModelState.IsValid) return await RedisplayAsync(model);

        var result = await _forms.SaveFieldAsync(OrgId, model);
        if (result.NotFound) return NotFound();
        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.Error!);
            return await RedisplayAsync(model);
        }

        TempData["Success"] = "Field saved.";
        return RedirectToAction(nameof(Index), new { eventId });
    }

    private async Task<IActionResult> RedisplayAsync(FormFieldViewModel posted)
    {
        var current = await _forms.GetFieldFormAsync(OrgId, posted.EventId, posted.Id);
        if (current is null) return NotFound();

        posted.SystemKey = current.SystemKey;
        return View("EditField", posted);
    }

    [HttpPost]
    public async Task<IActionResult> MoveUp(int eventId, int id) =>
        Back(eventId, await _forms.MoveFieldAsync(OrgId, eventId, id, true));

    [HttpPost]
    public async Task<IActionResult> MoveDown(int eventId, int id) =>
        Back(eventId, await _forms.MoveFieldAsync(OrgId, eventId, id, false));

    [HttpPost]
    public async Task<IActionResult> DeleteField(int eventId, int id) =>
        Back(eventId, await _forms.DeleteFieldAsync(OrgId, eventId, id), "Field removed.");

    private IActionResult Back(int eventId, ServiceResult result, string? successMessage = null)
    {
        if (result.NotFound) return NotFound();
        if (!result.Success) TempData["Error"] = result.Error;
        else if (successMessage != null) TempData["Success"] = successMessage;
        return RedirectToAction(nameof(Index), new { eventId });
    }
}