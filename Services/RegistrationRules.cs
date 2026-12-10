using EventMgmtRegn.Models;
using EventMgmtRegn.Models.Entities;

namespace EventMgmtRegn.Services;

public static class RegistrationRules
{
    public static int OverallSeatsLeft(Event ev) =>
        Math.Max(0, ev.MaxRegistrations - ev.RegistrationCount);

    /// Ek category me asal seats: category ki limit aur poore event ki limit, dono me se kam.
    public static int SeatsFor(Event ev, TicketCategory c) =>
        Math.Min(c.Remaining, OverallSeatsLeft(ev));

    public static int TotalSeatsLeft(Event ev, IEnumerable<TicketCategory> categories) =>
        Math.Min(OverallSeatsLeft(ev), categories.Sum(c => c.Remaining));

    /// Kul kitne log aa sakte hain: event ka maximum ya saari categories ka jod, jo kam ho.
    public static int EffectiveCapacity(Event ev, IEnumerable<TicketCategory> categories) =>
        Math.Min(ev.MaxRegistrations, categories.Sum(c => c.Quantity));

    public static RegistrationAvailability Evaluate(Event ev, IReadOnlyCollection<TicketCategory> categories, DateTime now)
    {
        if (ev.Status == "Cancelled")
            return new(RegistrationState.Cancelled, "This event has been cancelled.", 0);

        if (ev.RegistrationClosed)
            return new(RegistrationState.ClosedByOrganizer, "Registrations are closed by the organizer.", 0);

        if (categories.Count == 0 || ev.MaxRegistrations <= 0 || ev.RegStartAt is null || ev.RegEndAt is null)
            return new(RegistrationState.NotConfigured, "Registration is not set up yet.", 0);

        if (now > ev.EventDate.Date + ev.EndTime)
            return new(RegistrationState.EventOver, "This event is over.", 0);

        if (now < ev.RegStartAt)
            return new(RegistrationState.NotStarted,
                $"Registration opens on {ev.RegStartAt:dd MMM yyyy, hh:mm tt}.", 0);

        if (now > ev.RegEndAt)
            return new(RegistrationState.Ended, "Registration has ended.", 0);

        var seats = TotalSeatsLeft(ev, categories);
        if (seats <= 0)
            return new(RegistrationState.SoldOut, "Sold out. No seats are left.", 0);

        return new(RegistrationState.Open, $"Open. {seats} seats left.", seats);
    }
}