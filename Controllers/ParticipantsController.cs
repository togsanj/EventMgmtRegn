using EventMgmtRegn.Extensions;
using EventMgmtRegn.Interfaces;
using EventMgmtRegn.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EventMgmtRegn.Controllers;

[Authorize]
public class ParticipantsController : Controller
{
    private readonly IParticipantService _participants;
    public ParticipantsController(IParticipantService participants) => _participants = participants;

    private int OrgId => User.GetOrganizationId();

    [HttpGet]
    public async Task<IActionResult> Index(int eventId, ParticipantFilter filter)
    {
        // Query string me ulti-seedhi date jaisi galat value ho to filter chhod do, page na toote
        if (!ModelState.IsValid)
        {
            ModelState.Clear();
            filter = new ParticipantFilter();
            ViewData["FilterWarning"] = "Some filter values were not valid and were ignored.";
        }

        var vm = await _participants.SearchAsync(OrgId, eventId, filter);
        return vm is null ? NotFound() : View(vm);
    }

    [HttpGet]
    public async Task<IActionResult> Details(int eventId, int id)
    {
        var vm = await _participants.GetDetailAsync(OrgId, eventId, id);
        return vm is null ? NotFound() : View(vm);
    }

    [HttpGet]
    public async Task<IActionResult> Export(int eventId, ParticipantFilter filter)
    {
        if (!ModelState.IsValid)
        {
            ModelState.Clear();
            filter = new ParticipantFilter();
        }

        var export = await _participants.ExportCsvAsync(OrgId, eventId, filter);
        return export is null
            ? NotFound()
            : File(export.Content, "text/csv; charset=utf-8", export.FileName);
    }
}