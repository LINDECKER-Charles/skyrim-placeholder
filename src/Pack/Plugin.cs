using Mutagen.Bethesda;
using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Plugins.Binary.Parameters;
using Mutagen.Bethesda.Plugins.Records;
using Mutagen.Bethesda.Skyrim;
using Noggog;
using Activator = Mutagen.Bethesda.Skyrim.Activator;

namespace Pack;

internal static class Plugin
{
    public const string Name = "SkyrimPlaceholders";
    public const string FileName = Name + ".esp";
    public const string Menu = "SKPH_Menu";
    public const SkyrimRelease Release = SkyrimRelease.SkyrimSE;
    public static readonly ModKey Key = new(Name, ModType.Plugin);
    public static readonly ModKey Skyrim = new("Skyrim", ModType.Master);
    public static readonly FormKey MenuKey = new(Key, 0x80A);

    public static SkyrimMod Merge(IReadOnlyDictionary<Component, SkyrimMod> inputs)
    {
        var result = new SkyrimMod(Key, Release, 1.70f);
        result.ModHeader.Flags |= SkyrimModHeader.HeaderFlag.Small;
        result.ModHeader.Description = "Glass placeholders and hints for Thieves Guild trophies, Dragon Priest masks and the Totems of Hircine.";
        result.ModHeader.MasterReferences.Add(new MasterReference { Master = Skyrim });
        var links = new Dictionary<FormKey, FormKey>();
        foreach (var c in Component.All)
        {
            var input = inputs[c];
            if (input.ModKey.FileName != c.FileName || !input.ModHeader.MasterReferences.Select(x => x.Master).SequenceEqual([Skyrim]))
                throw new InvalidDataException($"Masters ou nom inattendus : {c.FileName}");
            foreach (var record in input.EnumerateMajorRecords())
            {
                var old = record.FormKey;
                if (old.ModKey != input.ModKey || old.ID is < 0x800 or >= 0xA00 ||
                    record.EditorID?.StartsWith(c.Prefix + "_", StringComparison.Ordinal) != true)
                    throw new InvalidDataException($"Record hors contrat : {old}");
                var key = record.EditorID == c.Menu ? MenuKey : new FormKey(Key, old.ID + c.Offset);
                links.Add(old, key);
            }
            CopyRecords(input, result, c, links);
        }
        result.RemapLinks(links);
        var menu = result.Quests[MenuKey];
        menu.EditorID = Menu;
        menu.VirtualMachineAdapter!.Scripts[0] = new ScriptEntry
        {
            Name = Menu,
            Flags = ScriptEntry.Flag.Local,
            Properties = [.. Bindings.Select(pair => new ScriptObjectProperty
            {
                Name = pair.Key,
                Flags = ScriptProperty.Flag.Edited,
                Object = new FormLink<ISkyrimMajorRecordGetter>(result.EnumerateMajorRecords().Single(r => r.EditorID == pair.Value).FormKey),
            })],
        };
        if (result.EnumerateMajorRecords().Count() != links.Count - 2)
            throw new InvalidDataException("Perte de records lors de la fusion.");
        return result;
    }

    public static readonly Dictionary<string, string> Bindings = new()
    {
        ["GuildHints"] = "TGTP_ShowHints", ["LockTrophies"] = "TGTP_LockTrophies",
        ["MaskHints"] = "DPMP_ShowHints", ["TotemHints"] = "UFTP_ShowHints", ["Shelf"] = "TGTP_Shelf",
    };

    private static void CopyRecords(SkyrimMod source, SkyrimMod target, Component c, Dictionary<FormKey, FormKey> map)
    {
        foreach (var record in source.EnumerateMajorRecords())
        {
            var key = map[record.FormKey];
            switch (record)
            {
                case GlobalShort g:
                    var global = new GlobalShort(key, Release);
                    global.DeepCopyIn(g);
                    target.Globals.Add(global);
                    break;
                case Activator a:
                    var activator = new Activator(key, Release);
                    activator.DeepCopyIn(a);
                    target.Activators.Add(activator);
                    break;
                case Static s:
                    var item = new Static(key, Release);
                    item.DeepCopyIn(s);
                    target.Statics.Add(item);
                    break;
                case Message m:
                    var message = new Message(key, Release);
                    message.DeepCopyIn(m);
                    target.Messages.Add(message);
                    break;
                case Quest q:
                    // Keep the Guild's player alias and its original ID for TGTP_Room.Ours.
                    if (q.EditorID == c.Menu && c.Offset != 0) break;
                    var quest = new Quest(key, Release);
                    quest.DeepCopyIn(q);
                    target.Quests.Add(quest);
                    break;
                case Cell cell:
                    CopyRoom(target, cell, map);
                    break;
                case PlacedObject:
                    break; // Children are copied by their cell.
                default:
                    throw new InvalidDataException($"Type à prendre en charge : {record.Registration.Name}.");
            }
        }
    }

    private static void CopyRoom(SkyrimMod target, Cell cell, Dictionary<FormKey, FormKey> map)
    {
        var room = new Cell(map[cell.FormKey], Release);
        room.DeepCopyIn(cell);
        room.Persistent.Clear();
        if (cell.Temporary.Count != 0 || !cell.Flags.HasFlag(Cell.Flag.IsInteriorCell))
            throw new InvalidDataException($"Cellule inattendue : {cell.EditorID}");
        foreach (var reference in cell.Persistent.Cast<PlacedObject>())
        {
            var copy = new PlacedObject(map[reference.FormKey], Release);
            copy.DeepCopyIn(reference);
            room.Persistent.Add(copy);
        }
        // Skyrim files interior cells by the last two decimal digits of the new ID.
        var id = (int)room.FormKey.ID;
        var block = target.Cells.SingleOrDefault(b => b.BlockNumber == id % 10);
        if (block == null)
        {
            block = new CellBlock { BlockNumber = id % 10, GroupType = GroupTypeEnum.InteriorCellBlock };
            target.Cells.Add(block);
        }
        var sub = block.SubBlocks.SingleOrDefault(b => b.BlockNumber == id / 10 % 10);
        if (sub == null)
        {
            sub = new CellSubBlock { BlockNumber = id / 10 % 10, GroupType = GroupTypeEnum.InteriorCellSubBlock };
            block.SubBlocks.Add(sub);
        }
        sub.Cells.Add(room);
    }

    public static byte[] Sequence(ISkyrimModGetter mod) =>
        [.. mod.Quests.Where(q => q.Flags.HasFlag(Quest.Flag.StartGameEnabled)).Select(q => q.FormKey.ID)
            .Order().SelectMany(id => BitConverter.GetBytes(0x0100_0000 | id))];

    public static void Write(SkyrimMod mod, string path) =>
        mod.WriteToBinary(path, new BinaryWriteParameters
        {
            MastersListContent = MastersListContentOption.NoCheck,
            MastersListOrdering = MastersListOrderingOption.NoCheck,
            NextFormID = NextFormIDOption.Iterate,
        });
}
