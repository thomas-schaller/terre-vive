using System.Text.Json;
using TerreVive.Application;

namespace TerreVive.Infrastructure;

public sealed class JsonSaveStore(string directory) : ISaveStore
{
    private static readonly JsonSerializerOptions Options = new() { WriteIndented=false, MaxDepth=64 };
    private readonly string directory=Path.GetFullPath(directory);
    public static string DefaultDirectory => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"TerreVive","saves");
    private string PathFor(string slot)
    {
        if (slot is not ("quick" or "1" or "2" or "3" or "auto")) throw new ArgumentException("Invalid save slot",nameof(slot));
        return Path.Combine(directory,slot+".json");
    }
    public bool Exists(string slot) => File.Exists(PathFor(slot));
    public void Save(string slot,SessionSnapshot snapshot)
    {
        var target=PathFor(slot);
        Directory.CreateDirectory(directory);
        var temporary=target+"."+Guid.NewGuid().ToString("N")+".tmp";
        try
        {
            using (var stream=new FileStream(temporary,FileMode.CreateNew,FileAccess.Write,FileShare.None))
            {
                JsonSerializer.Serialize(stream,snapshot,Options);
                stream.Flush(flushToDisk:true);
            }
            File.Move(temporary,target,overwrite:true);
        }
        finally { if (File.Exists(temporary)) File.Delete(temporary); }
    }
    public SessionSnapshot Load(string slot)
    {
        var target=PathFor(slot);
        using var stream=File.OpenRead(target);
        try
        {
            var snapshot=JsonSerializer.Deserialize<SessionSnapshot>(stream,Options);
            if (snapshot is null || snapshot.Version!=1) throw new InvalidDataException("Unsupported save version");
            return snapshot;
        }
        catch(JsonException error) { throw new InvalidDataException("Invalid save JSON",error); }
    }
}
