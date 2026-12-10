using EventMgmtRegn.Extensions;
using EventMgmtRegn.Interfaces;
using EventMgmtRegn.Models;
using EventMgmtRegn.Models.Entities;
using EventMgmtRegn.Models.ViewModels;

namespace EventMgmtRegn.Services;

public class TicketService : ITicketService
{
    private const int MaxCategories = 10;

    private readonly IEventRepository _events;
    private readonly ITicketCategoryRepository _tickets;

    public TicketService(IEventRepository events, ITicketCategoryRepository tickets)
    {
        _events = events;
        _tickets = tickets;
    }

    private async Task<bool> OwnsAsync(int eventId, int organizationId) =>
        await _events.GetByIdAsync(eventId, organizationId) is not null;

    public async Task<TicketsPageViewModel?> GetPageAsync(int eventId, int organizationId)
    {
        var ev = await _events.GetByIdAsync(eventId, organizationId);
        if (ev is null) return null;

        var categories = await _tickets.GetByEventAsync(eventId);
        return new TicketsPageViewModel
        {
            Event = ev,
            Categories = categories,
            Settings = ToSettings(ev),
            Availability = RegistrationRules.Evaluate(ev, categories, AppClock.Now),
            EffectiveCapacity = RegistrationRules.EffectiveCapacity(ev, categories),
            SeatsLeft = RegistrationRules.TotalSeatsLeft(ev, categories)
        };
    }

    // Pehli baar: start abhi, end event shuru hone ka time
    private static RegistrationSettingsViewModel ToSettings(Event ev)
    {
        var now = AppClock.Now;
        return new RegistrationSettingsViewModel
        {
            EventId = ev.Id,
            RegStartAt = ev.RegStartAt ?? new DateTime(now.Year, now.Month, now.Day, now.Hour, now.Minute, 0),
            RegEndAt = ev.RegEndAt ?? ev.EventDate.Date + ev.StartTime,
            MaxRegistrations = ev.MaxRegistrations > 0 ? ev.MaxRegistrations : null
        };
    }

    public async Task<ServiceResult> SaveSettingsAsync(int organizationId, RegistrationSettingsViewModel model)
    {
        var ev = await _events.GetByIdAsync(model.EventId, organizationId);
        if (ev is null) return ServiceResult.Missing();

        var start = model.RegStartAt!.Value;
        var end = model.RegEndAt!.Value;
        var max = model.MaxRegistrations!.Value;

        if (end > ev.EventDate.Date + ev.EndTime)
            return ServiceResult.Fail("Registration must close before the event ends.");

        if (max < ev.RegistrationCount)
            return ServiceResult.Fail(
                $"{ev.RegistrationCount} people have already registered. The maximum cannot be lower than that.");

        return await _events.UpdateRegistrationSettingsAsync(ev.Id, organizationId, start, end, max)
            ? ServiceResult.Ok()
            : ServiceResult.Fail("Settings could not be saved.");
    }

    public async Task<TicketCategoryViewModel?> GetCategoryFormAsync(int organizationId, int eventId, int categoryId)
    {
        if (!await OwnsAsync(eventId, organizationId)) return null;
        if (categoryId == 0) return new TicketCategoryViewModel { EventId = eventId };

        var c = (await _tickets.GetByEventAsync(eventId)).FirstOrDefault(x => x.Id == categoryId);
        return c is null
            ? null
            : new TicketCategoryViewModel { EventId = eventId, Id = c.Id, Name = c.Name, Quantity = c.Quantity };
    }

    public async Task<ServiceResult> SaveCategoryAsync(int organizationId, TicketCategoryViewModel model)
    {
        if (!await OwnsAsync(model.EventId, organizationId)) return ServiceResult.Missing();

        var categories = await _tickets.GetByEventAsync(model.EventId);
        var name = model.Name.Trim();
        var quantity = model.Quantity!.Value;

        if (model.Id == 0)
        {
            if (categories.Count >= MaxCategories)
                return ServiceResult.Fail($"An event can have at most {MaxCategories} ticket categories.");

            var id = await _tickets.AddAsync(new TicketCategory { EventId = model.EventId, Name = name, Quantity = quantity });
            return id == -1 ? ServiceResult.Fail("A category with this name already exists.") : ServiceResult.Ok(id);
        }

        var existing = categories.FirstOrDefault(c => c.Id == model.Id);
        if (existing is null) return ServiceResult.Missing();

        var code = await _tickets.UpdateAsync(new TicketCategory
        {
            Id = model.Id,
            EventId = model.EventId,
            Name = name,
            Quantity = quantity
        });

        return code switch
        {
            > 0 => ServiceResult.Ok(model.Id),
            -1 => ServiceResult.Fail("A category with this name already exists."),
            -2 => ServiceResult.Fail(
                $"{existing.RegisteredCount} people have already registered for this ticket. The number of seats cannot be lower than that."),
            _ => ServiceResult.Missing()
        };
    }

    public async Task<ServiceResult> DeleteCategoryAsync(int organizationId, int eventId, int categoryId)
    {
        if (!await OwnsAsync(eventId, organizationId)) return ServiceResult.Missing();

        var code = await _tickets.DeleteAsync(categoryId, eventId);
        return code switch
        {
            > 0 => ServiceResult.Ok(),
            -2 => ServiceResult.Fail("People have already registered with this ticket, so it cannot be deleted."),
            _ => ServiceResult.Missing()
        };
    }
}