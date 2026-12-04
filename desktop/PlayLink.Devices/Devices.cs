using PlayLink.Core;
using PlayLink.Profiles;

namespace PlayLink.Devices;

public sealed record DeviceCapabilities(string BoardId, string Model, string FirmwareVersion, int ProtocolVersion, int[] SchemaVersions, long FreeBytes, int Width, int Height, string[] AudioFormats, bool IsSimulation);
public sealed record TransferRequest(Guid TransferId, int ProtocolVersion, string Command, int Sequence, byte[] Payload, string Sha256);
public sealed record TransferReply(Guid TransferId, int Sequence, bool Acknowledged, string Status);
public interface IDeviceTransport
{
    Task<DeviceCapabilities?> DiscoverAsync(CancellationToken cancellationToken);
    Task<TransferReply> ExchangeAsync(TransferRequest request, TimeSpan timeout, CancellationToken cancellationToken);
}
public sealed record DevicePackage(string BoardId, string ProfileId, int Revision, byte[] Content, string Sha256, bool IsSimulation);
public interface IDevicePackageCompiler { DevicePackage Compile(ProfileDocument master, DeviceCapabilities capabilities); }
public sealed class SimulationCompiler : IDevicePackageCompiler
{
    public DevicePackage Compile(ProfileDocument master, DeviceCapabilities capabilities)
    {
        if (!capabilities.IsSimulation || capabilities.BoardId != "SIMULATOR") throw new InvalidOperationException("This compiler only supports simulated devices.");
        var errors = ProfileValidator.Validate(master.Profile, true);
        if (errors.Count > 0) throw new InvalidDataException(string.Join("\n", errors));
        var bytes = ProfileArchive.Write(master);
        if (bytes.Length > capabilities.FreeBytes) throw new InvalidDataException("The simulated device has insufficient storage.");
        return new("SIMULATOR", master.Profile.Id, master.Profile.Revision, bytes, ProfileArchive.Hash(bytes), true);
    }
}
public sealed class SimulatedDevice
{
    public DeviceCapabilities Capabilities { get; } = new("SIMULATOR", "Simulated PlayLink — no USB connection", "simulation-1", 1, [1], 128 * 1024 * 1024, 240, 284, ["PCM mono 16-bit 16 kHz (proposed package)"], true);
    public DevicePackage? Active { get; private set; }
    public DevicePackage? Previous { get; private set; }
    public Task<DeviceCapabilities> DiscoverAsync() => Task.FromResult(Capabilities);
    public void Synchronize(DevicePackage package, bool failBeforeCommit = false)
    {
        if (!package.IsSimulation || package.BoardId != "SIMULATOR" || ProfileArchive.Hash(package.Content) != package.Sha256) throw new InvalidDataException("Simulation package integrity check failed.");
        using var stream = new MemoryStream(package.Content); var staged = ProfileArchive.Read(stream);
        if (staged.Profile.Id != package.ProfileId || staged.Profile.Revision != package.Revision) throw new InvalidDataException("Simulation revision mismatch.");
        if (failBeforeCommit) throw new IOException("Simulated transfer failure. The active simulated profile is unchanged.");
        Previous = Active; Active = package with { Content = package.Content.ToArray() };
    }
    public void Rollback()
    {
        if (Previous is null) throw new InvalidOperationException("No previous simulated revision is available.");
        (Active, Previous) = (Previous, Active);
    }
}
