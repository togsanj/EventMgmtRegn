namespace EventMgmtRegn.Interfaces;

/// Email ke andar jodi hui image (HTML me cid:ContentId se dikhti hai).
public record EmailInlineImage(string ContentId, byte[] Bytes, string MediaType);

public interface IEmailService
{
    /// true agar email nikal gaya. Fail hone par exception nahi, false deta hai.
    Task<bool> SendAsync(string toEmail, string toName, string subject, string htmlBody,
                         EmailInlineImage? inlineImage = null);
}