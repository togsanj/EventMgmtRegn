namespace EventMgmtRegn.Models;

public enum RegistrationState
{
    NotConfigured, NotStarted, Open, Ended, SoldOut, ClosedByOrganizer, EventOver, Cancelled
}

public record RegistrationAvailability(RegistrationState State, string Message, int SeatsLeft)
{
    public bool IsOpen => State == RegistrationState.Open;
}