using EventMgmtRegn.Extensions;
using EventMgmtRegn.Interfaces;
using EventMgmtRegn.Models;
using EventMgmtRegn.Models.Entities;
using EventMgmtRegn.Models.ViewModels;

namespace EventMgmtRegn.Services;

public class PublishingService : IPublishingService
{
    private readonly IEventRepository _events;
    private readonly ITicketCategoryRepository _tickets;
    private readonly ILandingPageService _landing;

    public PublishingService(IEventRepository events, ITicketCategoryRepository tickets, ILandingPageService landing)
    {
        _events = events;
        _tickets = tickets;
        _landing = landing;
    }

    public async Task<PublishPanelViewModel?> GetPanelAsync(int eventId, int organizationId)
    {
        var ev = await _events.GetByIdAsync(eventId, organizationId);
        if (ev is null) return null;

        return Build(ev, await _tickets.GetByEventAsync(eventId));
    }

    private static PublishPanelViewModel Build(Event ev, List<TicketCategory> categories) => new()
    {
        Event = ev,
        Availability = RegistrationRules.Evaluate(ev, categories, AppClock.Now),
        Checklist = new List<ReadinessItem>
        {
            new("Event details", true, true, $"/Events/Edit/{ev.Id}"),
            new("At least one ticket category", categories.Count > 0, true,
                $"/Tickets/Index?eventId={ev.Id}", "Add General, Student Pass, VIP or similar."),
            new("Registration window and maximum",
                ev.MaxRegistrations > 0 && ev.RegStartAt != null && ev.RegEndAt != null, true,
                $"/Tickets/Index?eventId={ev.Id}", "Set when registration opens, closes and how many people can register."),
            new("Landing page", true, false,
                $"/LandingPage/Edit?eventId={ev.Id}", "A default page is created automatically. Customize it if you like."),
            new("Registration form", true, false,
                $"/FormBuilder/Index?eventId={ev.Id}", "Full Name, Email and Phone are collected by default.")
        }
    };

    public async Task<ServiceResult> PublishAsync(int organizationId, int eventId)
    {
        var ev = await _events.GetByIdAsync(eventId, organizationId);
        if (ev is null) return ServiceResult.Missing();

        if (ev.Status == "TakenDown")
            return ServiceResult.Fail("This event was taken down by the platform administrator and cannot be published.");

        if (ev.Status == "Published") return ServiceResult.Fail("This event is already published.");
        if (ev.Status is not ("Draft" or "Unpublished")) return ServiceResult.Fail("This event cannot be published.");

        if (AppClock.Now > ev.EventDate.Date + ev.EndTime)
            return ServiceResult.Fail("This event is already over, so it cannot be published.");

        var panel = Build(ev, await _tickets.GetByEventAsync(eventId));
        if (!panel.CanPublish)
            return ServiceResult.Fail("Complete the required steps in the checklist before publishing.");

        await _landing.PrepareForPublishAsync(organizationId, eventId);

        return await _events.SetStatusAsync(eventId, organizationId, "Published")
            ? ServiceResult.Ok()
            : ServiceResult.Fail("The event could not be published.");
    }

    public async Task<ServiceResult> UnpublishAsync(int organizationId, int eventId)
    {
        var ev = await _events.GetByIdAsync(eventId, organizationId);
        if (ev is null) return ServiceResult.Missing();
        if (ev.Status != "Published") return ServiceResult.Fail("Only a published event can be unpublished.");

        return await _events.SetStatusAsync(eventId, organizationId, "Unpublished")
            ? ServiceResult.Ok()
            : ServiceResult.Fail("The event could not be unpublished.");
    }

    public async Task<ServiceResult> SetRegistrationClosedAsync(int organizationId, int eventId, bool closed)
    {
        var ev = await _events.GetByIdAsync(eventId, organizationId);
        if (ev is null) return ServiceResult.Missing();

        return await _events.SetRegistrationClosedAsync(eventId, organizationId, closed)
            ? ServiceResult.Ok()
            : ServiceResult.Fail("Registration setting could not be changed.");
    }
}