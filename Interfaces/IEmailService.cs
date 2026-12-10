namespace EventMgmtRegn.Interfaces;

public interface IEmailService
{
    /// true agar email nikal gaya. Fail hone par exception nahi, false deta hai.
    Task<bool> SendAsync(string toEmail, string toName, string subject, string htmlBody);
}