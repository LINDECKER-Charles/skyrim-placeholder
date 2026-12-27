using System.Buffers.Binary;
using System.Diagnostics;
using System.Security.Cryptography;
using System.IO.Compression;
using System.Text;

namespace Pack;

internal static class Scripts
{
    private const string Source = "Scripts/Source/";
    private const string MenuSource = Source + Plugin.Menu + ".psc";
    private const string MenuBinary = "Scripts/" + Plugin.Menu + ".pex";

    private const string Compiled = "src/Papyrus/Compiled/SKPH_Menu.pex";
    private const string Stamp = "src/Papyrus/Compiled/SHA256SUMS.txt";

    private static string Fingerprint(Dictionary<string, byte[]> files) =>
        string.Concat(new[] { MenuSource, MenuBinary }.Select(key =>
            $"{Convert.ToHexStringLower(SHA256.HashData(files[key]))}  {Path.GetFileName(key)}\n"));

    public static void SaveMenu(Dictionary<string, byte[]> files)
    {
        File.WriteAllBytes(Compiled, files[MenuBinary]);
        File.WriteAllText(Stamp, Fingerprint(files));
    }

    public static void Prepare(Dictionary<string, byte[]> files, string? game)
    {
        const string room = "TGTP_Room";
        var old = Component.All[0].FileName;
        var source = Encoding.UTF8.GetString(files[Source + room + ".psc"]);
        files[Source + room + ".psc"] = Encoding.UTF8.GetBytes(source.Replace(old, Plugin.FileName, StringComparison.Ordinal));
        var binary = "Scripts/" + room + ".pex";
        files[binary] = Retarget(files[binary], old);
        files[MenuSource] = File.ReadAllBytes("src/Papyrus/SKPH_Menu.psc");
        if (game != null)
        {
            files[MenuBinary] = Compile(game, files);
        }
        else
        {
            files[MenuBinary] = File.ReadAllBytes(Compiled);
            if (File.ReadAllText(Stamp).ReplaceLineEndings("\n") != Fingerprint(files))
                throw new InvalidDataException("Le menu a changé : recompiler avec build --game <dossier>.");
        }
    }

    // Only change a whole literal in the string table. Its index, all opcodes and all other strings stay intact.
    public static byte[] Retarget(byte[] pex, string old)
    {
        var offset = PexHeader.Body(pex);
        var count = BinaryPrimitives.ReadUInt16BigEndian(pex.AsSpan(offset));
        offset += 2;
        for (var i = 0; i < count; i++)
        {
            var length = BinaryPrimitives.ReadUInt16BigEndian(pex.AsSpan(offset));
            if (Encoding.UTF8.GetString(pex, offset + 2, length) == old)
            {
                var name = Encoding.UTF8.GetBytes(Plugin.FileName);
                var size = new byte[2];
                BinaryPrimitives.WriteUInt16BigEndian(size, checked((ushort)name.Length));
                return [.. pex[..offset], .. size, .. name, .. pex[(offset + 2 + length)..]];
            }
            offset += 2 + length;
        }
        throw new InvalidDataException("TGTP_Room : référence au plugin introuvable, vérifier la nouvelle version.");
    }

    public static IEnumerable<string> Strings(byte[] pex)
    {
        var offset = PexHeader.Body(pex);
        var count = BinaryPrimitives.ReadUInt16BigEndian(pex.AsSpan(offset));
        offset += 2;
        for (var i = 0; i < count; i++)
        {
            var length = BinaryPrimitives.ReadUInt16BigEndian(pex.AsSpan(offset));
            yield return Encoding.UTF8.GetString(pex, offset + 2, length);
            offset += 2 + length;
        }
    }

    private static byte[] Compile(string game, Dictionary<string, byte[]> files)
    {
        var root = Directory.CreateDirectory(Path.GetFullPath($"work/papyrus/{Guid.NewGuid():N}")).FullName;
        var inputs = Directory.CreateDirectory(Path.Combine(root, "inputs")).FullName;
        var vanilla = Directory.CreateDirectory(Path.Combine(root, "vanilla")).FullName;
        var output = Directory.CreateDirectory(Path.Combine(root, "output")).FullName;
        using var zip = ZipFile.OpenRead(Path.Combine(game, "Data", "Scripts.zip"));
        foreach (var e in zip.Entries.Where(e => e.Name.Length > 0 && e.FullName.Equals("Source/Scripts/" + e.Name, StringComparison.OrdinalIgnoreCase)))
            e.ExtractToFile(Path.Combine(vanilla, e.Name));
        foreach (var (name, data) in files.Where(p => p.Key.StartsWith(Source, StringComparison.Ordinal)))
            File.WriteAllBytes(Path.Combine(inputs, Path.GetFileName(name)), data);
        var start = new ProcessStartInfo(Path.GetFullPath(Path.Combine(game, "Papyrus Compiler", "PapyrusCompiler.exe")))
        {
            WorkingDirectory = root,
            UseShellExecute = false,
            CreateNoWindow = true,
            ArgumentList =
            {
                inputs, "-all", "-q", "-op", "-f=TESV_Papyrus_Flags.flg",
                $"-i={inputs};{Path.GetFullPath("src/Papyrus/Stubs")};{vanilla}", $"-o={output}",
            },
        };
        using var process = Process.Start(start) ?? throw new InvalidOperationException("Compilateur Papyrus indisponible.");
        if (!process.WaitForExit(TimeSpan.FromMinutes(3)))
        {
            process.Kill(true);
            throw new TimeoutException("Compilation Papyrus interrompue.");
        }
        if (process.ExitCode != 0) throw new InvalidDataException("Échec de la compilation Papyrus.");
        foreach (var name in files.Keys.Where(k => k.EndsWith(".pex", StringComparison.Ordinal)))
        {
            var compiled = File.ReadAllBytes(Path.Combine(output, Path.GetFileName(name)));
            if (!Strings(compiled).Order(StringComparer.Ordinal).SequenceEqual(Strings(files[name]).Order(StringComparer.Ordinal)))
                throw new InvalidDataException($"Table de chaînes différente : {name}.");
        }
        return PexHeader.Anonymize(File.ReadAllBytes(Path.Combine(output, Path.GetFileName(MenuBinary))));
    }
}
