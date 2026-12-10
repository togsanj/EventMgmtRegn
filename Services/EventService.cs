using EventMgmtRegn.Interfaces;
using EventMgmtRegn.Models.Entities;
using EventMgmtRegn.Models.ViewModels;

namespace EventMgmtRegn.Services;

public class EventService : IEventService
{
    private readonly IEventRepository _events;
    private readonly IRegistrationRepository _registrations;
    private readonly ISlugService _slugs;
    private readonly IFileStorageService _files;

    public EventService(IEventRepository events, IRegistrationRepository registrations,
                        ISlugService slugs, IFileStorageService files)
    {
        _events = events;
        _registrations = registrations;
        _slugs = slugs;
        _files = files;
    }

    public async Task<DashboardViewModel> GetDashboardAsync(int organizationId) => new()
    {
        Stats = await _events.GetStatsAsync(organizationId),
        Upcoming = await _events.GetUpcomingAsync(organizationId, 5),
        Past = await _events.GetPastAsync(organizationId, 5),
        Recent = await _registrations.GetRecentByOrganizationAsync(organizationId, 10)
    };

    public Task<List<Event>> GetMyEventsAsync(int organizationId) =>
        _events.GetByOrganizationAsync(organizationId);

    public Task<Event?> GetByIdAsync(int id, int organizationId) =>
        _events.GetByIdAsync(id, organizationId);

    public async Task<EventFormViewModel?> GetForEditAsync(int id, int organizationId)
    {
        var ev = await _events.GetByIdAsync(id, organizationId);
        if (ev is null) return null;

        return new EventFormViewModel
        {
            Id = ev.Id,
            Name = ev.Name,
            Description = ev.Description ?? string.Empty,
            Category = ev.Category ?? string.Empty,
            EventDate = ev.EventDate,
            StartTime = ev.StartTime,
            EndTime = ev.EndTime,
            Mode = ev.Mode,
            Venue = ev.Venue ?? string.Empty,
            OrganizerName = ev.OrganizerName ?? string.Empty,
            ContactEmail = ev.ContactEmail ?? string.Empty,
            ContactPhone = ev.ContactPhone ?? string.Empty,
            ExistingBannerPath = ev.BannerPath,
            ExistingLogoPath = ev.LogoPath
        };
    }

    public async Task<EventResult> CreateAsync(int organizationId, EventFormViewModel model)
    {
        string? banner = null, logo = null;
        try
        {
            if (model.Banner is { Length: > 0 }) banner = await _files.SaveImageAsync(model.Banner, "banners");
            if (model.Logo is { Length: > 0 }) logo = await _files.SaveImageAsync(model.Logo, "event-logos");
        }
        catch (InvalidOperationException ex)
        {
            _files.Delete(banner);
            return new EventResult(false, ex.Message);
        }

        var ev = ToEntity(model, organizationId);
        ev.BannerPath = banner;
        ev.LogoPath = logo;
        ev.Slug = await _slugs.GenerateUniqueAsync(model.Name);

        var id = await _events.CreateAsync(ev);
        if (id == -1)   // race condition: usi pal kisi aur ne wahi slug le liya
        {
            _files.Delete(banner);
            _files.Delete(logo);
            return new EventResult(false, "Could not create a unique event link. Please try again.");
        }

        return new EventResult(true, EventId: id);
    }

    public async Task<EventResult> UpdateAsync(int organizationId, EventFormViewModel model)
    {
        // Ownership check: event is organization ka nahi to yahin null aa jaata hai
        var existing = await _events.GetByIdAsync(model.Id, organizationId);
        if (existing is null) return new EventResult(false, "Event not found.");

        string? newBanner = null, newLogo = null;
        try
        {
            if (model.Banner is { Length: > 0 }) newBanner = await _files.SaveImageAsync(model.Banner, "banners");
            if (model.Logo is { Length: > 0 }) newLogo = await _files.SaveImageAsync(model.Logo, "event-logos");
        }
        catch (InvalidOperationException ex)
        {
            _files.Delete(newBanner);
            return new EventResult(false, ex.Message);
        }

        var ev = ToEntity(model, organizationId);
        ev.Id = model.Id;
        ev.BannerPath = newBanner ?? existing.BannerPath;   // nayi image nahi di to purani rakho
        ev.LogoPath = newLogo ?? existing.LogoPath;

        if (!await _events.UpdateAsync(ev))
        {
            _files.Delete(newBanner);
            _files.Delete(newLogo);
            return new EventResult(false, "Event could not be updated.");
        }

        // Update safal hua, ab purani files hatao
        if (newBanner != null) _files.Delete(existing.BannerPath);
        if (newLogo != null) _files.Delete(existing.LogoPath);

        return new EventResult(true, EventId: model.Id);
    }

    private static Event ToEntity(EventFormViewModel m, int organizationId) => new()
    {
        OrganizationId = organizationId,   // hamesha login se, form se kabhi nahi
        Name = m.Name.Trim(),
        Description = m.Description.Trim(),
        Category = m.Category,
        EventDate = m.EventDate.Date,
        StartTime = m.StartTime,
        EndTime = m.EndTime,
        Mode = m.Mode,
        Venue = m.Venue.Trim(),
        OrganizerName = m.OrganizerName.Trim(),
        ContactEmail = m.ContactEmail.Trim().ToLower(),
        ContactPhone = m.ContactPhone.Trim()
    };
}