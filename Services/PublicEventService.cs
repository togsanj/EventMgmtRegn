using EventMgmtRegn.Extensions;
using EventMgmtRegn.Interfaces;
using EventMgmtRegn.Models.Entities;
using EventMgmtRegn.Models.ViewModels;

namespace EventMgmtRegn.Services;

public class PublicEventService : IPublicEventService
{
    private readonly IEventRepository _events;
    private readonly ILandingPageRepository _pages;
    private readonly IPageSectionRepository _sections;
    private readonly IFormFieldRepository _formFields;
    private readonly ITicketCategoryRepository _tickets;

    public PublicEventService(IEventRepository events, ILandingPageRepository pages,
                              IPageSectionRepository sections, IFormFieldRepository formFields,
                              ITicketCategoryRepository tickets)
    {
        _events = events;
        _pages = pages;
        _sections = sections;
        _formFields = formFields;
        _tickets = tickets;
    }

    public async Task<LandingPageViewModel?> GetPageAsync(string slug)
    {
        if (string.IsNullOrWhiteSpace(slug) || slug.Length > 220) return null;

        var ev = await _events.GetPublishedBySlugAsync(slug.Trim().ToLowerInvariant());
        if (ev is null) return null;

        // Deactivated organization ke events public nahi dikhte
        if (!ev.OrganizationIsActive) return null;

        // Publish ke time ban chuka hota hai, par na ho to memory me default, DB me nahi likhte
        var page = await _pages.GetAsync(ev.Id) ?? new LandingPage { EventId = ev.Id, HeadingText = ev.Name };
        var sections = (await _sections.GetByEventAsync(ev.Id)).Where(s => s.IsVisible).ToList();
        var fields = await _formFields.GetByEventAsync(ev.Id);
        var categories = await _tickets.GetByEventAsync(ev.Id);

        return new LandingPageViewModel
        {
            Event = ev,
            Page = page,
            Sections = sections,
            FormFields = fields,
            Categories = categories,
            Availability = RegistrationRules.Evaluate(ev, categories, AppClock.Now),
            IsPreview = false
        };
    }
}