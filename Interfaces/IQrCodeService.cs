namespace EventMgmtRegn.Interfaces;

public interface IQrCodeService
{
    /// Diye gaye text/link ka QR code PNG image bytes me.
    byte[] GeneratePng(string content, int pixelsPerModule = 8);
}