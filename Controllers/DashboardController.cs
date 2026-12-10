using EventMgmtRegn.Extensions;
using EventMgmtRegn.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EventMgmtRegn.Controllers;

[Authorize]
public class DashboardController : Controller
{
    private readonly IEventService _events;
    public DashboardController(IEventService events) => _events = events;

    public async Task<IActionResult> Index() =>
        View(await _events.GetDashboardAsync(User.GetOrganizationId()));
}