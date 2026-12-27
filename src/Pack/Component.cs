using System.IO.Compression;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;

namespace Pack;

internal sealed record Pin([property: JsonPropertyName("version")] string Version,
    [property: JsonPropertyName("sha256")] string Sha256);

/// <summary>These ranges belong to saves. A version bump must never change their assignment.</summary>
internal sealed record Component(string Prefix, string Repository, string Plugin, uint Offset, int MeshCount)
{
    public static readonly Component[] All =
    [
        new("TGTP", "skyrim-thief-guilde-placeholder", "ThievesGuildTrophyPlaceholders", 0, 15),
        new("DPMP", "skyrim-labyrinthian-placeholder", "DragonPriestMaskPlaceholders", 0x200, 9),
        new("UFTP", "skyrim-underforge-placeholder", "UnderforgeTotemPlaceholders", 0x400, 3),
    ];

    public string Menu => Prefix + "_Menu";
    public string FileName => Plugin + ".esp";

    public static Dictionary<string, Pin> ReadPins()
    {
        var pins = JsonSerializer.Deserialize<Dictionary<string, Pin>>(File.ReadAllText("dependencies.json"))!;
        if (!All.Select(c => c.Prefix).ToHashSet().SetEquals(pins.Keys))
            throw new InvalidDataException("Dépendances attendues : TGTP, DPMP, UFTP.");
        return pins;
    }

    public async Task<Dictionary<string, byte[]>> ReadAsync(HttpClient client, Pin pin)
    {
        if (!Regex.IsMatch(pin.Version, @"\A[0-9]+\.[0-9]+\.[0-9]+\z", RegexOptions.NonBacktracking))
            throw new InvalidDataException($"Version incorrecte : {Prefix}.");
        var name = $"{Plugin}-{pin.Version}.zip";
        var path = Path.Combine("work", "deps", name);
        var url = $"https://github.com/LINDECKER-Charles/{Repository}/releases/download/v{pin.Version}/{name}";
        var cached = File.Exists(path);
        var bytes = cached ? File.ReadAllBytes(path) : await client.GetByteArrayAsync(new Uri(url)).ConfigureAwait(false);
        CheckHash(bytes, pin.Sha256, name);
        if (!cached)
        {
            Directory.CreateDirectory("work/deps");
            File.WriteAllBytes(path, bytes);
        }
        Console.WriteLine($"{Prefix} {pin.Version} — SHA-256 vérifié");
        return ReadArchive(bytes);
    }

    public static void CheckHash(byte[] bytes, string hash, string name)
    {
        if (!Convert.ToHexString(SHA256.HashData(bytes)).Equals(hash, StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException($"SHA-256 incorrect : {name}.");
    }

    // Only the plugin, game scripts and meshes enter the build. No path from a ZIP is extracted as-is.
    public Dictionary<string, byte[]> ReadArchive(byte[] bytes)
    {
        using var zip = new ZipArchive(new MemoryStream(bytes));
        var files = new Dictionary<string, byte[]>(StringComparer.OrdinalIgnoreCase);
        var allowed = new Regex($@"\A(?:Meshes/{Prefix}/[A-Za-z0-9_]+\.nif|Scripts/(?:Source/{Prefix}_\w+\.psc|{Prefix}_\w+\.pex))\z",
            RegexOptions.NonBacktracking);
        foreach (var entry in zip.Entries)
        {
            var name = entry.FullName;
            if (name.StartsWith("fomod/", StringComparison.Ordinal) || name == $"Seq/{Plugin}.seq" ||
                name == $"Scripts/{Menu}.pex" || name == $"Scripts/Source/{Menu}.psc")
                continue;
            if (name != FileName && !allowed.IsMatch(name))
                throw new InvalidDataException($"Fichier inattendu dans {Prefix} : {name}.");
            using var stream = entry.Open();
            using var content = new MemoryStream();
            stream.CopyTo(content);
            files.Add(name, content.ToArray());
        }
        if (!files.ContainsKey(FileName) || files.Keys.Count(k => k.EndsWith(".nif", StringComparison.Ordinal)) != MeshCount)
            throw new InvalidDataException($"Contenu incomplet : {Prefix}.");
        return files;
    }
}
