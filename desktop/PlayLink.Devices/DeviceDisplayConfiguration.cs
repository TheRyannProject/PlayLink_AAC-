using System.Text.Json;

namespace PlayLink.Devices;

public static class DeviceDisplayConfiguration
{
    public const string BoardId = "waveshare-esp32-s3-touch-lcd-1.83";
    public const string FileName = "display.json";
    public const string MinimumFirmware = "0.4.1";
    // Small, independent boot configuration, not a vocabulary/profile transfer.
    public static byte[] Export(bool highContrast) => JsonSerializer.SerializeToUtf8Bytes(new
    { schemaVersion = 1, boardId = BoardId, highContrast });
}
