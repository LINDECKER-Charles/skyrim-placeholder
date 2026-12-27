using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Skyrim;
using System.IO.Compression;
using System.Security.Cryptography;

namespace Pack;

internal static class Build
{
    public const string Dist = "dist/Skyrim Placeholders";
    public const string Version = "1.0.0";
    public const string SequenceFile = "Seq/" + Plugin.Name + ".seq";

    public static async Task<Dictionary<string, byte[]>> AssembleAsync(string? game)
    {
        var pins = Component.ReadPins();
        var files = new Dictionary<string, byte[]>(StringComparer.OrdinalIgnoreCase);
        var plugins = new Dictionary<Component, SkyrimMod>();
        var stage = Directory.CreateDirectory(Path.GetFullPath($"work/build/{Guid.NewGuid():N}")).FullName;
        using var client = new HttpClient { MaxResponseContentBufferSize = 32 * 1024 * 1024 };
        foreach (var component in Component.All)
        {
            var archive = await component.ReadAsync(client, pins[component.Prefix]).ConfigureAwait(false);
            var path = Path.Combine(stage, component.FileName);
            File.WriteAllBytes(path, archive[component.FileName]);
            plugins.Add(component, SkyrimMod.CreateFromBinary(new ModPath(path), Plugin.Release));
            archive.Remove(component.FileName);
            foreach (var file in archive) files.Add(file.Key, file.Value);
        }
        var result = Plugin.Merge(plugins);
        var pluginPath = Path.Combine(stage, Plugin.FileName);
        Plugin.Write(result, pluginPath);
        files.Add(Plugin.FileName, File.ReadAllBytes(pluginPath));
        files.Add(SequenceFile, Plugin.Sequence(result));
        Scripts.Prepare(files, game);
        var readback = SkyrimMod.CreateFromBinary(new ModPath(pluginPath), Plugin.Release);
        Verify.Check(readback, files);
        Verify.Compare(readback, plugins);
        if (game != null) Verify.CheckMaster(readback, game);
        return files;
    }

    public static void Install(Dictionary<string, byte[]> files)
    {
        // Replace the generated folder as a unit, so removed upstream files cannot survive an update.
        var stage = Directory.CreateDirectory($"work/dist-{Guid.NewGuid():N}").FullName;
        foreach (var (name, content) in files)
        {
            var path = Path.Combine(stage, name);
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            File.WriteAllBytes(path, content);
        }
        Directory.CreateDirectory("dist");
        var backup = $"work/previous-{Guid.NewGuid():N}";
        if (Directory.Exists(Dist)) Directory.Move(Dist, backup);
        try { Directory.Move(stage, Dist); }
        catch
        {
            if (Directory.Exists(backup)) Directory.Move(backup, Dist);
            throw;
        }
    }

    public static void CheckDist(Dictionary<string, byte[]> files)
    {
        var paths = Directory.GetFiles(Dist, "*", SearchOption.AllDirectories)
            .Select(f => Path.GetRelativePath(Dist, f).Replace('\\', '/')).ToHashSet(StringComparer.Ordinal);
        foreach (var (name, content) in files)
        {
            if (!paths.Remove(name) || !File.ReadAllBytes(Path.Combine(Dist, name)).SequenceEqual(content))
                throw new InvalidDataException($"Fichier absent ou différent des dépendances : {name}.");
        }
        if (paths.Count != 0) throw new InvalidDataException($"Fichier inattendu : {paths.First()}.");
    }

    public static void Package(Dictionary<string, byte[]> files)
    {
        var entries = FomodInstaller.Entries(Version, files.Keys.Order(StringComparer.Ordinal), File.ReadAllBytes("docs/images/banner.jpg"));
        foreach (var (name, data) in entries) files.Add(name, data);
        Directory.CreateDirectory("artifacts");
        var archive = $"{Plugin.Name}-{Version}.zip";
        using var buffer = new MemoryStream();
        using (var zip = new ZipArchive(buffer, ZipArchiveMode.Create, leaveOpen: true))
        {
            foreach (var (name, data) in files.OrderBy(p => p.Key, StringComparer.Ordinal))
            {
                var entry = zip.CreateEntry(name, CompressionLevel.SmallestSize);
                entry.LastWriteTime = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero);
                using var stream = entry.Open();
                stream.Write(data);
            }
        }
        var bytes = buffer.ToArray();
        File.WriteAllBytes("artifacts/" + archive, bytes);
        var checksum = $"{Convert.ToHexStringLower(SHA256.HashData(bytes))}  {archive}";
        File.WriteAllText("artifacts/SHA256SUMS.txt", checksum + "\n");
        Console.WriteLine(checksum);
    }
}
