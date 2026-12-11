using EventMgmtRegn.Interfaces;
using QRCoder;

namespace EventMgmtRegn.Services;

public class QrCodeService : IQrCodeService
{
    public byte[] GeneratePng(string content, int pixelsPerModule = 8)
    {
        // ECCLevel.Q: thoda kharab ya print se dhundhla hone par bhi scan ho jaata hai
        using var generator = new QRCodeGenerator();
        using var data = generator.CreateQrCode(content, QRCodeGenerator.ECCLevel.Q);
        var png = new PngByteQRCode(data);
        return png.GetGraphic(pixelsPerModule);
    }
}