using EventMgmtRegn.Interfaces;
using EventMgmtRegn.Models;
using EventMgmtRegn.Models.Entities;
using EventMgmtRegn.Models.ViewModels;
using EventMgmtRegn.Extensions;

namespace EventMgmtRegn.Services;

public class LandingPageService : ILandingPageService
{
    private readonly IEventRepository _events;
    private readonly ILandingPageRepository _pages;
    private readonly IPageSectionRepository _sections;
    private readonly IFileStorageService _files;

    //public LandingPageService(IEventRepository events, ILandingPageRepository pages,
    //                          IPageSectionRepository sections, IFileStorageService files)
    //{
    //    _events = events;
    //    _pages = pages;
    //    _sections = sections;
    //    _files = files;
    //}

   private readonly IFormFieldRepository _formFields;
private readonly ITicketCategoryRepository _tickets;

public LandingPageService(IEventRepository events, ILandingPageRepository pages,
                          IPageSectionRepository sections, IFileStorageService files,
                          IFormFieldRepository formFields, ITicketCategoryRepository tickets)
{
    _events = events;
    _pages = pages;
    _sections = sections;
    _files = files;
    _formFields = formFields;
    _tickets = tickets;
}
    private async Task<bool> OwnsAsync(int eventId, int organizationId) =>
        await _events.GetByIdAsync(eventId, organizationId) is not null;

    private static string? Clean(string? v) => string.IsNullOrWhiteSpace(v) ? null : v.Trim();

    // ---------- Editor aur Preview ----------

    public async Task<LandingEditorViewModel?> GetEditorAsync(int eventId, int organizationId)
    {
        var ev = await _events.GetByIdAsync(eventId, organizationId);
        if (ev is null) return null;

        var page = await EnsureDefaultsAsync(ev);
        return new LandingEditorViewModel
        {
            Event = ev,
            Settings = ToSettings(page),
            Sections = await _sections.GetByEventAsync(eventId)
        };
    }



    public async Task<LandingPageViewModel?> GetPreviewAsync(int eventId, int organizationId)
    {
        var ev = await _events.GetByIdAsync(eventId, organizationId);
        if (ev is null) return null;

        var page = await EnsureDefaultsAsync(ev);
        var visible = (await _sections.GetByEventAsync(eventId)).Where(s => s.IsVisible).ToList();

        await _formFields.SeedDefaultsAsync(eventId);
        var fields = await _formFields.GetByEventAsync(eventId);
        var categories = await _tickets.GetByEventAsync(eventId);

        return new LandingPageViewModel
        {
            Event = ev,
            Page = page,
            Sections = visible,
            FormFields = fields,
            Categories = categories,
            Availability = RegistrationRules.Evaluate(ev, categories, AppClock.Now),
            IsPreview = true
        };
    }

    public async Task PrepareForPublishAsync(int organizationId, int eventId)
    {
        var ev = await _events.GetByIdAsync(eventId, organizationId);
        if (ev is null) return;

        await EnsureDefaultsAsync(ev);                 // landing page + About/Venue/Contact
        await _formFields.SeedDefaultsAsync(eventId);  // Full Name, Email, Phone
    }


    // Pehli baar: default settings + 3 sections event ki details se
    private async Task<LandingPage> EnsureDefaultsAsync(Event ev)
    {
        var page = await _pages.GetAsync(ev.Id);
        if (page is not null) return page;

        page = new LandingPage
        {
            EventId = ev.Id,
            HeadingText = ev.Name,
            Tagline = $"{ev.Category} | {ev.EventDate:dd MMM yyyy}"
        };
        await _pages.SaveAsync(page);

        await _sections.AddAsync(new PageSection
        {
            EventId = ev.Id,
            SectionType = "About",
            Title = "About the Event",
            Body = ev.Description
        });
        await _sections.AddAsync(new PageSection
        {
            EventId = ev.Id,
            SectionType = "Venue",
            Title = "Venue Details",
            Body = ev.Mode == "Online" ? $"Online event. Join link: {ev.Venue}" : ev.Venue
        });
        await _sections.AddAsync(new PageSection
        {
            EventId = ev.Id,
            SectionType = "Contact",
            Title = "Contact Information",
            Body = $"{ev.OrganizerName}\nEmail: {ev.ContactEmail}\nPhone: {ev.ContactPhone}"
        });

        return page;
    }

    private static LandingSettingsViewModel ToSettings(LandingPage p) => new()
    {
        EventId = p.EventId,
        Template = p.Template,
        HeadingText = p.HeadingText,
        Tagline = p.Tagline,
        PrimaryColor = p.PrimaryColor,
        BackgroundColor = p.BackgroundColor,
        FontFamily = p.FontFamily,
        ExistingHeroImagePath = p.HeroImagePath
    };

    // ---------- Appearance ----------

    public async Task<ServiceResult> SaveSettingsAsync(int organizationId, LandingSettingsViewModel model)
    {
        var ev = await _events.GetByIdAsync(model.EventId, organizationId);
        if (ev is null) return ServiceResult.Missing();

        var existing = await EnsureDefaultsAsync(ev);   // purani image ka path DB se, form se nahi

        string? newHero = null;
        if (model.HeroImage is { Length: > 0 })
        {
            try { newHero = await _files.SaveImageAsync(model.HeroImage, "hero"); }
            catch (InvalidOperationException ex) { return ServiceResult.Fail(ex.Message); }
        }

        await _pages.SaveAsync(new LandingPage
        {
            EventId = ev.Id,
            Template = model.Template,
            HeadingText = Clean(model.HeadingText),
            Tagline = Clean(model.Tagline),
            PrimaryColor = model.PrimaryColor.ToLowerInvariant(),
            BackgroundColor = model.BackgroundColor.ToLowerInvariant(),
            FontFamily = model.FontFamily,
            HeroImagePath = newHero ?? existing.HeroImagePath
        });

        if (newHero != null) _files.Delete(existing.HeroImagePath);
        return ServiceResult.Ok();
    }

    // ---------- Sections ----------

    public async Task<ServiceResult> AddSectionAsync(int organizationId, int eventId, string sectionType)
    {
        if (!await OwnsAsync(eventId, organizationId)) return ServiceResult.Missing();

        var info = LandingPageOptions.Find(sectionType);
        if (info is null) return ServiceResult.Fail("Invalid section type.");

        var id = await _sections.AddAsync(new PageSection
        {
            EventId = eventId,
            SectionType = info.Key,
            Title = info.DisplayName
        });
        return ServiceResult.Ok(id);
    }

    public async Task<SectionFormViewModel?> GetSectionFormAsync(int organizationId, int eventId, int sectionId)
    {
        if (!await OwnsAsync(eventId, organizationId)) return null;

        var s = await _sections.GetByIdAsync(sectionId, eventId);
        if (s is null) return null;

        return new SectionFormViewModel
        {
            EventId = eventId,
            Id = s.Id,
            Title = s.Title,
            Body = s.Body,
            IsVisible = s.IsVisible,
            Items = s.Items,
            SectionType = s.SectionType,
            ExistingImagePath = s.ImagePath
        };
    }

    public async Task<ServiceResult> SaveSectionAsync(int organizationId, SectionFormViewModel model)
    {
        if (!await OwnsAsync(model.EventId, organizationId)) return ServiceResult.Missing();

        var section = await _sections.GetByIdAsync(model.Id, model.EventId);
        if (section is null) return ServiceResult.Missing();

        // Section ka type DB se, form se nahi
        var info = LandingPageOptions.Find(section.SectionType);
        var oldImage = section.ImagePath;

        string? newImage = null;
        if (model.Image is { Length: > 0 })
        {
            try { newImage = await _files.SaveImageAsync(model.Image, "sections"); }
            catch (InvalidOperationException ex) { return ServiceResult.Fail(ex.Message); }
        }

        // Khaali rows hata do, baaki trim karo
        section.Items = info is { HasItems: true }
            ? model.Items
                .Where(i => !string.IsNullOrWhiteSpace(i.Title))
                .Take(50)
                .Select(i => new SectionItem { Title = Clean(i.Title), Subtitle = Clean(i.Subtitle), Text = Clean(i.Text) })
                .ToList()
            : new List<SectionItem>();

        section.Title = model.Title.Trim();
        section.Body = Clean(model.Body);
        section.IsVisible = model.IsVisible;
        section.ImagePath = newImage ?? oldImage;

        if (!await _sections.UpdateAsync(section))
        {
            _files.Delete(newImage);
            return ServiceResult.Fail("Section could not be saved.");
        }

        if (newImage != null) _files.Delete(oldImage);
        return ServiceResult.Ok(section.Id);
    }

    public async Task<ServiceResult> MoveSectionAsync(int organizationId, int eventId, int sectionId, bool up)
    {
        if (!await OwnsAsync(eventId, organizationId)) return ServiceResult.Missing();
        await _sections.MoveAsync(sectionId, eventId, up);
        return ServiceResult.Ok();
    }

    public async Task<ServiceResult> ToggleSectionAsync(int organizationId, int eventId, int sectionId)
    {
        if (!await OwnsAsync(eventId, organizationId)) return ServiceResult.Missing();
        await _sections.ToggleVisibilityAsync(sectionId, eventId);
        return ServiceResult.Ok();
    }

    public async Task<ServiceResult> DeleteSectionAsync(int organizationId, int eventId, int sectionId)
    {
        if (!await OwnsAsync(eventId, organizationId)) return ServiceResult.Missing();

        var section = await _sections.GetByIdAsync(sectionId, eventId);
        if (section is null) return ServiceResult.Missing();

        if (await _sections.DeleteAsync(sectionId, eventId))
            _files.Delete(section.ImagePath);

        return ServiceResult.Ok();
    }
}