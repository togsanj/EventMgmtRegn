using EventMgmtRegn.Extensions;
using EventMgmtRegn.Interfaces;
using EventMgmtRegn.Models;
using EventMgmtRegn.Models.ViewModels;

namespace EventMgmtRegn.Services;

public class EventManagementService : IEventManagementService
{
    private const int ChartDays = 14;

    private readonly IEventRepository _events;
    private readonly ITicketCategoryRepository _tickets;
    private readonly IRegistrationRepository _registrations;

    public EventManagementService(IEventRepository events, ITicketCategoryRepository tickets,
                                  IRegistrationRepository registrations)
    {
        _events = events;
        _tickets = tickets;
        _registrations = registrations;
    }

    public async Task<EventDashboardViewModel?> GetDashboardAsync(int eventId, int organizationId)
    {
        var ev = await _events.GetByIdAsync(eventId, organizationId);
        if (ev is null) return null;

        var categories = await _tickets.GetByEventAsync(eventId);

        // Pichle 14 din (IST). Jin dino registration nahi hue unke liye 0 bharte hain.
        var firstDay = AppClock.Now.Date.AddDays(-(ChartDays - 1));
        var counts = (await _registrations.GetDailyCountsAsync(eventId, organizationId, AppClock.ToUtc(firstDay)))
            .ToDictionary(c => c.Day.Date, c => c.Total);

        var daily = Enumerable.Range(0, ChartDays)
            .Select(i => firstDay.AddDays(i))
            .Select(day => new DailyCount(day, counts.TryGetValue(day, out var total) ? total : 0))
            .ToList();

        return new EventDashboardViewModel
        {
            Event = ev,
            Categories = categories,
            Availability = RegistrationRules.Evaluate(ev, categories, AppClock.Now),
            SeatsLeft = RegistrationRules.TotalSeatsLeft(ev, categories),
            EffectiveCapacity = RegistrationRules.EffectiveCapacity(ev, categories),
            Daily = daily
        };
    }

    public async Task<ServiceResult> CancelAsync(int organizationId, int eventId)
    {
        var ev = await _events.GetByIdAsync(eventId, organizationId);
        if (ev is null) return ServiceResult.Missing();

        if (ev.Status is not ("Published" or "Unpublished"))
            return ServiceResult.Fail("Only a published or unpublished event can be cancelled. Delete a draft instead.");

        return await _events.SetStatusAsync(eventId, organizationId, "Cancelled")
            ? ServiceResult.Ok()
            : ServiceResult.Fail("The event could not be cancelled.");
    }

    public async Task<ServiceResult> DeleteAsync(int organizationId, int eventId)
    {
        var ev = await _events.GetByIdAsync(eventId, organizationId);
        if (ev is null) return ServiceResult.Missing();

        return await _events.DeleteAsync(eventId, organizationId)
            ? ServiceResult.Ok()
            : ServiceResult.Fail("The event could not be deleted.");
    }
}