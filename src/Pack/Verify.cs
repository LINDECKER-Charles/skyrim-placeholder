using System.Text;
using Mutagen.Bethesda;
using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Plugins.Records;
using Mutagen.Bethesda.Skyrim;

namespace Pack;

internal static class Verify
{
    private static readonly string[] OptionalTrophyProperties = ["Trophy", "Loan", "Slot", "FoundHint", "Progress"];
    private const string SkyAlias = "SKI_PlayerLoadGameAlias";

    private static void Require(bool condition, string message)
    {
        if (!condition) throw new InvalidDataException(message);
    }

    public static void Check(ISkyrimModGetter mod, Dictionary<string, byte[]> files)
    {
        Require(mod.ModKey == Plugin.Key && mod.ModHeader.Flags.HasFlag(SkyrimModHeader.HeaderFlag.Small)
            && mod.ModHeader.Stats.Version is > 1.695f and < 1.705f, "ESL 1.70 attendu.");
        Require(mod.ModHeader.MasterReferences.Select(m => m.Master).SequenceEqual([Plugin.Skyrim]), "Seul master autorisé : Skyrim.esm.");
        var records = mod.EnumerateMajorRecords().ToDictionary(r => r.FormKey);
        var names = records.Values.Select(r => r.EditorID).ToHashSet(StringComparer.OrdinalIgnoreCase);
        Require(!names.Contains(null) && names.Count == records.Count, "EditorID absent ou dupliqué.");
        foreach (var record in records.Values)
        {
            Require(record.FormKey.ModKey == Plugin.Key && record.FormKey.ID is >= 0x800 and <= 0xFFF,
                $"Override ou FormID hors plage ESL : {record.FormKey}.");
            foreach (var link in record.EnumerateFormLinks().Where(l => !l.FormKey.IsNull))
                Require(records.ContainsKey(link.FormKey) || link.FormKey.ModKey == Plugin.Skyrim,
                    $"{record.EditorID} : lien invalide {link.FormKey}.");
        }
        CheckQuests(mod, records, files);
        CheckScripts(records.Values, files);
        CheckRooms(mod, records, files);
        Console.WriteLine($"{records.Count} records, {files.Count} fichiers.");
    }

    public static void Compare(ISkyrimModGetter result, Dictionary<Component, SkyrimMod> originals)
    {
        var merged = result.EnumerateMajorRecords().ToDictionary(r => r.EditorID!);
        foreach (var (component, source) in originals)
        {
            var names = source.EnumerateMajorRecords().ToDictionary(r => r.FormKey, r => r.EditorID!);
            // Compare by editor ID, independently of the link map used to build the plugin.
            FormKey Target(FormKey key) => !names.TryGetValue(key, out var name) ? key :
                merged[name == component.Menu ? Plugin.Menu : name].FormKey;
            foreach (var original in source.EnumerateMajorRecords().Where(r => r.EditorID != component.Menu))
            {
                var copy = merged[original.EditorID!];
                Require(copy.FormKey.ID == original.FormKey.ID + component.Offset &&
                    copy.MajorRecordFlagsRaw == original.MajorRecordFlagsRaw &&
                    copy.EnumerateFormLinks().Select(l => l.FormKey).SequenceEqual(original.EnumerateFormLinks().Select(l => Target(l.FormKey))),
                    $"Références ou indicateurs modifiés : {original.EditorID}.");
            }
        }
    }

    public static void CheckMaster(ISkyrimModGetter mod, string game)
    {
        var path = Path.Combine(game, "Data", "Skyrim.esm");
        using var master = SkyrimMod.CreateFromBinaryOverlay(new ModPath(Path.GetFullPath(path)), Plugin.Release);
        var wanted = mod.EnumerateMajorRecords().SelectMany(r => r.EnumerateFormLinks())
            .Select(l => l.FormKey).Where(k => k.ModKey == Plugin.Skyrim).ToHashSet();
        // PlayerRef is supplied by the engine. Each player alias is checked separately above.
        wanted.Remove(new FormKey(Plugin.Skyrim, 0x14));
        var count = wanted.Count;
        foreach (var record in master.EnumerateMajorRecords())
            wanted.Remove(record.FormKey);
        Require(wanted.Count == 0, $"Références absentes de Skyrim.esm : {string.Join(", ", wanted)}");
        Console.WriteLine($"{count} références résolues dans Skyrim.esm.");
    }

    private static void CheckQuests(ISkyrimModGetter mod, Dictionary<FormKey, IMajorRecordGetter> records, Dictionary<string, byte[]> files)
    {
        Require(mod.Quests.Count == 4 && mod.Quests.All(q => q.Flags.HasFlag(Quest.Flag.StartGameEnabled)) &&
            files[Build.SequenceFile].SequenceEqual(Plugin.Sequence(mod)), "Quêtes de démarrage ou SEQ incorrectes.");
        Require(mod.Globals.Count == 4 && mod.Globals.All(g => g is IGlobalShortGetter { Data: 1 }), "Réglages initiaux incorrects.");
        foreach (var quest in mod.Quests)
        {
            var adapter = quest.VirtualMachineAdapter!;
            var script = adapter.Scripts.Single();
            var alias = adapter.Aliases.Single();
            Require(quest.Aliases.Single().ForcedReference.FormKey == new FormKey(Plugin.Skyrim, 0x14) &&
                alias.Property.Object.FormKey == quest.FormKey && alias.Property.Alias == 0, $"Alias joueur incorrect : {quest.EditorID}.");
            var props = script.Properties.OfType<IScriptObjectPropertyGetter>().ToDictionary(p => p.Name, p => p.Object.FormKey);
            if (quest.FormKey == Plugin.MenuKey)
            {
                Require(script.Name == Plugin.Menu && quest.EditorID == Plugin.Menu && alias.Scripts.Single().Name == SkyAlias,
                    "Menu SkyUI incorrect.");
                foreach (var (property, target) in Plugin.Bindings)
                    Require(props.TryGetValue(property, out var id) && records[id].EditorID == target, $"Menu : {property} mal relié.");
            }
            else
            {
                Require(props.GetValueOrDefault("Menu") == Plugin.MenuKey && alias.Scripts.Single().Name == script.Name[..4] + "_Player",
                    $"Menu ou joueur mal relié : {quest.EditorID}.");
            }
        }
    }

    private static void CheckRooms(ISkyrimModGetter mod, Dictionary<FormKey, IMajorRecordGetter> records, Dictionary<string, byte[]> files)
    {
        foreach (var block in mod.Cells)
        foreach (var sub in block.SubBlocks)
        foreach (var cell in sub.Cells)
        {
            var id = cell.FormKey.ID;
            Require(id % 10 == block.BlockNumber && id / 10 % 10 == sub.BlockNumber, $"Classement de {cell.EditorID} incorrect.");
        }
        foreach (var component in Component.All)
        {
            var room = records.Values.OfType<ICellGetter>().Single(c => c.EditorID == component.Prefix + "_Room");
            var glass = room.Persistent.OfType<IPlacedObjectGetter>().Where(r => r.EditorID!.EndsWith("GlassRef", StringComparison.Ordinal)).ToArray();
            Require(glass.Length == component.MeshCount, $"Nombre de moulages incorrect : {room.EditorID}.");
            foreach (var item in glass)
            {
                var shape = records[item.Base.FormKey];
                var model = shape switch
                {
                    IActivatorGetter a => a.Model?.File.GivenPath,
                    IStaticGetter s => s.Model?.File.GivenPath,
                    _ => null,
                };
                Require((item.MajorRecordFlagsRaw & 0xC00) == 0xC00 && item.EditorID == shape.EditorID + "Ref" &&
                    model != null && files.TryGetValue("Meshes/" + model.Replace('\\', '/'), out var mesh) &&
                    mesh.AsSpan().StartsWith("Gamebryo File Format"u8), $"Moulage incorrect : {item.EditorID}.");
            }
        }
    }

    private static void CheckScripts(IEnumerable<IMajorRecordGetter> records, Dictionary<string, byte[]> files)
    {
        var sources = new Dictionary<string, ScriptSource>(StringComparer.OrdinalIgnoreCase);
        foreach (var (name, data) in files.Where(p => p.Key.EndsWith(".psc", StringComparison.Ordinal)))
        {
            var text = Encoding.UTF8.GetString(data);
            var source = ScriptSource.Parse(text);
            sources.Add(source.Name, source);
            var pex = files[$"Scripts/{source.Name}.pex"];
            var strings = Scripts.Strings(pex).ToHashSet(StringComparer.OrdinalIgnoreCase);
            Require(name == $"Scripts/Source/{source.Name}.psc" && strings.Contains(source.Name) &&
                PexHeader.Anonymize(pex).SequenceEqual(pex), $"En-tête ou source incorrect : {name}.");
            foreach (var c in Component.All)
                Require(!strings.Contains(c.FileName) && !text.Contains(c.FileName, StringComparison.OrdinalIgnoreCase) &&
                    !strings.Contains(c.Menu), $"Dépendance résiduelle : {name}.");
            if (source.Name == Plugin.Menu)
                Require(strings.Contains("Skyrim Placeholders") && Plugin.Bindings.Keys.All(strings.Contains), "PEX du menu incohérent.");
            if (source.Name == "TGTP_Room")
                Require(strings.Contains(Plugin.FileName) && text.Contains(Plugin.FileName, StringComparison.Ordinal), "TGTP_Room mal relié.");
        }
        Require(sources.Count == files.Keys.Count(n => n.EndsWith(".pex", StringComparison.Ordinal)), "PEX sans source.");
        foreach (var record in records)
        {
            var scripts = record switch
            {
                IQuestGetter { VirtualMachineAdapter: { } quest } => quest.Scripts.Concat(quest.Aliases.SelectMany(a => a.Scripts)),
                IPlacedObjectGetter { VirtualMachineAdapter: { } reference } => reference.Scripts,
                _ => [],
            };
            foreach (var script in scripts.Where(s => s.Name != SkyAlias))
            {
                var declared = sources[script.Name].Properties;
                var filled = script.Properties.Select(p => p.Name).ToHashSet(StringComparer.OrdinalIgnoreCase);
                var optional = script.Name == "TGTP_Placeholder" ? OptionalTrophyProperties : [];
                Require(filled.IsSubsetOf(declared) && !declared.Except(filled).Except(optional).Any(),
                    $"Propriétés Papyrus incompatibles : {record.EditorID}, {script.Name}.");
            }
        }
    }
}
