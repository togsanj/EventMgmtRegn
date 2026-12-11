using EventMgmtRegn.Extensions;
using EventMgmtRegn.Interfaces;
using EventMgmtRegn.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EventMgmtRegn.Controllers;

[Route("admin")]
[Authorize(AuthenticationSchemes = AdminAuth.Scheme, Roles = "Admin")]
public class AdminController : Controller
{
    private readonly IAdminService _admin;
    public AdminController(IAdminService admin) => _admin = admin;

    [HttpGet("")]
    public async Task<IActionResult> Dashboard() => View(await _admin.GetDashboardAsync());

    // ---------- Organizations ----------

    [HttpGet("organizations")]
    public async Task<IActionResult> Organizations(OrgFilter filter) =>
        View(await _admin.SearchOrganizationsAsync(filter));

    [HttpPost("organizations/{id:int}/active")]
    public async Task<IActionResult> SetActive(int id, bool active, string? returnUrl)
    {
        var result = await _admin.SetOrganizationActiveAsync(id, active);
        if (result.NotFound) return NotFound();

        TempData["Success"] = active
            ? "Organization activated."
            : "Organization deactivated. Their session ends immediately and their public events are hidden.";

        return LocalRedirect(SafeReturn(returnUrl, "/admin/organizations"));
    }

    // ---------- Events ----------

    [HttpGet("events")]
    public async Task<IActionResult> Events(AdminEventFilter filter) =>
        View(await _admin.SearchEventsAsync(filter));

    [HttpGet("events/{id:int}/takedown")]
    public async Task<IActionResult> Takedown(int id)
    {
        var model = await _admin.GetTakedownFormAsync(id);
        return model is null ? NotFound() : View(model);
    }

    [HttpPost("events/{id:int}/takedown")]
    public async Task<IActionResult> Takedown(int id, TakedownFormViewModel model)
    {
        model.Id = id;

        if (!ModelState.IsValid)
        {
            var current = await _admin.GetTakedownFormAsync(id);
            if (current is null) return NotFound();
            model.EventName = current.EventName;
            model.OrganizationName = current.OrganizationName;
            return View(model);
        }

        var result = await _admin.TakedownAsync(model);
        if (result.NotFound) return NotFound();

        if (result.Success) TempData["Success"] = "Event taken down. Its public page is now switched off.";
        else TempData["Error"] = result.Error;

        return LocalRedirect("/admin/events");
    }

    [HttpPost("events/{id:int}/restore")]
    public async Task<IActionResult> Restore(int id, string? returnUrl)
    {
        var result = await _admin.RestoreAsync(id);
        if (result.NotFound) return NotFound();

        if (result.Success) TempData["Success"] = "Event restored. The organizer can publish it again.";
        else TempData["Error"] = result.Error;

        return LocalRedirect(SafeReturn(returnUrl, "/admin/events"));
    }

    // Sirf apni site ke andar ke URL par wapas bhejte hain
    private string SafeReturn(string? returnUrl, string fallback) =>
        !string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl) ? returnUrl : fallback;
}