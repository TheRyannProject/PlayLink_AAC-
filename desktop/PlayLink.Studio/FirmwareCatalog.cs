using System.IO;
using System.Security.Cryptography;
using System.Text.Json;

namespace PlayLink.Studio;

internal sealed record FirmwareTarget(string BoardId,string Directory,string Label)
{
    public override string ToString()=>Label;
}

internal static class FirmwareCatalog
{
    private const string CatalogSha256="c1c3435b871c42dbd7cbaa76f7a6126a9d9591b92f065bc56a08e7c5ab3aa539";

    public static (IReadOnlyList<FirmwareTarget> Targets,string DefaultBoardId) Load(string assets)
    {
        var path=Path.Combine(assets,"firmware-catalog.json");
        var bytes=File.ReadAllBytes(path);
        if(Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant()!=CatalogSha256)
            throw new InvalidDataException("The bundled firmware catalog is damaged. Re-extract the complete app download.");
        using var json=JsonDocument.Parse(bytes);
        var root=json.RootElement;
        if(root.GetProperty("schemaVersion").GetInt32()!=1)throw new InvalidDataException("Unsupported firmware catalog version.");
        var targets=new List<FirmwareTarget>();
        var seen=new HashSet<string>(StringComparer.Ordinal);
        foreach(var item in root.GetProperty("devices").EnumerateArray())
        {
            var boardId=item.GetProperty("boardId").GetString()??throw new InvalidDataException("Firmware board ID is missing.");
            var directory=item.GetProperty("directory").GetString()??throw new InvalidDataException("Firmware directory is missing.");
            var label=item.GetProperty("label").GetString()??throw new InvalidDataException("Firmware device label is missing.");
            if(!seen.Add(boardId)||Path.GetFileName(directory)!=directory||directory=="."||directory=="..")
                throw new InvalidDataException("The bundled firmware catalog contains an invalid device entry.");
            var manifestPath=Path.Combine(assets,directory,"manifest.json");
            var manifestBytes=File.ReadAllBytes(manifestPath);
            var expected=item.GetProperty("manifestSha256").GetString();
            if(Convert.ToHexString(SHA256.HashData(manifestBytes)).ToLowerInvariant()!=expected)
                throw new InvalidDataException("The bundled firmware manifest is damaged. Re-extract the complete app download.");
            using var manifest=JsonDocument.Parse(manifestBytes);
            if(manifest.RootElement.GetProperty("boardId").GetString()!=boardId)
                throw new InvalidDataException("Firmware catalog and device manifest do not match.");
            targets.Add(new FirmwareTarget(boardId,directory,label));
        }
        var defaultBoardId=root.GetProperty("defaultBoardId").GetString()??throw new InvalidDataException("Default firmware device is missing.");
        if(targets.Count==0||!seen.Contains(defaultBoardId))throw new InvalidDataException("Default firmware device is not in the catalog.");
        return(targets,defaultBoardId);
    }
}
