using System.IO.Compression;
using System.Text;
using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Plugins.Records;
using Mutagen.Bethesda.Skyrim;

namespace Pack.Tests;

public sealed class DeliveryTests
{
    private static readonly string Root = FindRoot();
    private static string FindRoot()
    {
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir != null; dir = dir.Parent)
            if (File.Exists(Path.Combine(dir.FullName, "SkyrimPlaceholders.slnx"))) return dir.FullName;
        throw new DirectoryNotFoundException();
    }

    private static string Dist(string name) => Path.Combine(Root, Build.Dist, name);
    private static SkyrimMod Load() => SkyrimMod.CreateFromBinary(new ModPath(Dist(Plugin.FileName)), Plugin.Release);

    [Fact]
    public void One_light_plugin_owns_the_entire_record_graph()
    {
        var mod = Load();
        Assert.Single(Directory.GetFiles(Dist(""), "*.esp"));
        Assert.Equal(Plugin.Skyrim, Assert.Single(mod.ModHeader.MasterReferences).Master);
        Assert.True(mod.ModHeader.Flags.HasFlag(SkyrimModHeader.HeaderFlag.Small));
        var records = mod.EnumerateMajorRecords().ToDictionary(r => r.FormKey);
        Assert.All(records.Keys, key =>
        {
            Assert.Equal(Plugin.Key, key.ModKey);
            Assert.InRange(key.ID, 0x800u, 0xFFFu);
        });
        Assert.All(records.Values.SelectMany(r => r.EnumerateFormLinks()).Where(l => !l.FormKey.IsNull),
            link => Assert.True(link.FormKey.ModKey == Plugin.Skyrim || records.ContainsKey(link.FormKey)));
    }

    [Fact]
    public void Sequence_and_runtime_lookups_use_stable_ids()
    {
        var mod = Load();
        uint[] ids = [0x800, 0x80A, 0xA00, 0xC00];
        Assert.Equal(ids, mod.Quests.Select(q => q.FormKey.ID).Order());
        Assert.Equal(ids.SelectMany(id => BitConverter.GetBytes(0x1000000 | id)), File.ReadAllBytes(Dist(Build.SequenceFile)));
        var records = mod.EnumerateMajorRecords().ToDictionary(r => r.FormKey.ID);
        Assert.Equal("TGTP_ShowHints", records[0x807].EditorID);
        Assert.Equal("TGTP_HintsOffMessage", records[0x808].EditorID);
        Assert.Equal("SKPH_Menu", records[0x80A].EditorID);
        foreach (var item in records.Values.OfType<IPlacedObjectGetter>().Where(r => r.EditorID!.EndsWith("LoanRef", StringComparison.Ordinal)))
        {
            var index = item.FormKey.ID - 0x8E0;
            Assert.Equal(item.EditorID!.Replace("LoanRef", "SlotRef", StringComparison.Ordinal), records[0x920 + index].EditorID);
        }
    }

    [Fact]
    public void Three_quests_recover_the_same_optional_menu_after_load()
    {
        var mod = Load();
        foreach (var q in mod.Quests.Where(q => q.EditorID != "SKPH_Menu"))
        {
            var script = Assert.Single(q.VirtualMachineAdapter!.Scripts);
            var menu = Assert.Single(script.Properties.OfType<ScriptObjectProperty>(), p => p.Name == "Menu");
            Assert.Equal(Plugin.MenuKey, menu.Object.FormKey);
        }
        var adapter = mod.Quests[Plugin.MenuKey].VirtualMachineAdapter!;
        Assert.Equal("SKI_PlayerLoadGameAlias", Assert.Single(Assert.Single(adapter.Aliases).Scripts).Name);
        var props = Assert.Single(adapter.Scripts).Properties.Cast<ScriptObjectProperty>().ToDictionary(p => p.Name, p => p.Object.FormKey.ID);
        Assert.Equal(0x807u, props["GuildHints"]);
        Assert.Equal(0x801u, props["LockTrophies"]);
        Assert.Equal(0xA01u, props["MaskHints"]);
        Assert.Equal(0xC01u, props["TotemHints"]);
        Assert.Equal(0x800u, props["Shelf"]);
    }

    [Fact]
    public void Mcm_declares_four_distinct_states_and_refreshes_the_shelf()
    {
        var text = File.ReadAllText(Path.Combine(Root, "src/Papyrus/SKPH_Menu.psc"));
        Assert.Equal(text, File.ReadAllText(Dist("Scripts/Source/SKPH_Menu.psc")));
        var pex = Scripts.Strings(File.ReadAllBytes(Dist("Scripts/SKPH_Menu.pex"))).ToHashSet(StringComparer.OrdinalIgnoreCase);
        foreach (var state in new[] { "Guild", "Taking", "Masks", "Totems" })
        {
            Assert.Contains($"AddToggleOptionST(\"{state}\"", text, StringComparison.Ordinal);
            Assert.Contains(state, pex);
        }
        Assert.Contains("Watch", pex);
        Assert.Contains("LockTrophies.SetValue((!abAllowed) as Float)", text, StringComparison.Ordinal);
        Assert.Contains("SetTaking(False)", text, StringComparison.Ordinal);
        Assert.Equal(3, text.Split(", True)", StringSplitOptions.None).Length - 1);
    }

    [Theory]
    [InlineData("TGTP", 15)]
    [InlineData("DPMP", 9)]
    [InlineData("UFTP", 3)]
    public void Each_room_keeps_its_glass_hidden_until_setup(string prefix, int count)
    {
        var room = Assert.Single(Load().EnumerateMajorRecords<ICellGetter>(), c => c.EditorID == prefix + "_Room");
        var glass = room.Persistent.Where(r => r.EditorID!.EndsWith("GlassRef", StringComparison.Ordinal)).ToArray();
        Assert.Equal(count, glass.Length);
        Assert.All(glass, r => Assert.Equal(0xC00, r.MajorRecordFlagsRaw & 0xC00));
    }

    [Fact]
    public void No_old_plugin_name_or_SkyUI_stub_ships()
    {
        foreach (var file in Directory.GetFiles(Dist("Scripts"), "*.pex"))
        {
            var name = Path.GetFileNameWithoutExtension(file);
            Assert.False(name.StartsWith("SKI_", StringComparison.OrdinalIgnoreCase));
            var bytes = File.ReadAllBytes(file);
            Assert.Equal(bytes, PexHeader.Anonymize(bytes));
            var strings = Scripts.Strings(bytes).ToArray();
            Assert.Contains(name, strings);
            Assert.All(Component.All, c => Assert.DoesNotContain(c.FileName, strings));
        }
    }

    [Fact]
    public void Retargeting_changes_one_string_and_preserves_every_other_byte()
    {
        var header = new byte[22];
        var old = Encoding.ASCII.GetBytes("Old.esp");
        var tail = new byte[] { 0, 3, 65, 66, 67, 1, 2, 3 };
        byte[] source = [.. header, 0, 2, 0, 7, .. old, .. tail];
        byte[] expected = [.. header, 0, 2, 0, (byte)Plugin.FileName.Length, .. Encoding.ASCII.GetBytes(Plugin.FileName), .. tail];
        Assert.Equal(expected, Scripts.Retarget(source, "Old.esp"));
        Assert.Throws<InvalidDataException>(() => Scripts.Retarget(source, "Old"));
    }

    [Fact]
    public void Broken_pins_are_rejected_before_unpacking() =>
        Assert.Throws<InvalidDataException>(() => Component.CheckHash([1], new string('0', 64), "bad.zip"));

    [Theory]
    [InlineData("../surprise.esp")]
    [InlineData("Scripts/SKI_ConfigBase.pex")]
    [InlineData("Meshes/TGTP/../../x.nif")]
    [InlineData("Scripts/Source/DPMP_Watcher.psc")]
    public void Rejects_foreign_or_escaping_archive_entries(string path)
    {
        using var buffer = new MemoryStream();
        using (var zip = new ZipArchive(buffer, ZipArchiveMode.Create, leaveOpen: true)) zip.CreateEntry(path);
        var error = Assert.Throws<InvalidDataException>(() => Component.All[0].ReadArchive(buffer.ToArray()));
        Assert.Contains(path, error.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Fomod_installs_only_the_pack_and_its_three_folders()
    {
        var config = FomodInstaller.ModuleConfig(Build.Version,
            ["Scripts/a.pex", "Scripts/Source/a.psc", "Meshes/TGTP/a.nif", "Seq/SkyrimPlaceholders.seq", Plugin.FileName]);
        var required = config.Element("requiredInstallFiles")!;
        Assert.Equal(["Scripts", "Meshes", "Seq", Plugin.FileName], required.Elements().Select(e => (string?)e.Attribute("source")));
        Assert.Equal("HexAnti", FomodInstaller.Info(Build.Version).Element("Author")!.Value);
    }
}
