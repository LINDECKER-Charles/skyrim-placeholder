# Building Skyrim Placeholders

The three repositories remain the source of their gameplay. The pack imports **published release ZIPs**.
The player only installs the pack. No sibling checkout or Git submodule is needed to build it.

| Key | Upstream project | Reserved local IDs |
|---|---|---|
| TGTP | [Thieves Guild Trophy Placeholders](https://github.com/LINDECKER-Charles/skyrim-thief-guilde-placeholder/releases) | 800–9FF |
| DPMP | [Dragon Priest Mask Placeholders](https://github.com/LINDECKER-Charles/skyrim-labyrinthian-placeholder/releases) | A00–BFF |
| UFTP | [Underforge Totem Placeholders](https://github.com/LINDECKER-Charles/skyrim-underforge-placeholder/releases) | C00–DFF |

## Pick up a fix

From the repository root on Windows with the .NET SDK from [global.json](../global.json) and GitHub CLI installed,
run one command for the changed component. Omit the version to select the latest stable release.

```powershell
./tools/update.ps1 TGTP -Version 1.2.1
```

The command updates the version and GitHub asset digest in [dependencies.json](../dependencies.json) and rebuilds
`dist/Skyrim Placeholders`. A failed build restores the old lock. Review the upstream changes and the Git diff.
The digest checks the chosen asset, including cached downloads. To work offline, put the original ZIPs in
`work/deps/` and restore NuGet once. You can also edit one pin manually and run the build below.

## Build, test and package

```powershell
dotnet run --project src/Pack -c Release -- build
dotnet test --solution SkyrimPlaceholders.slnx -c Release
dotnet run --project src/Pack -c Release -- verify
dotnet run --project src/Pack -c Release -- package
```

The build imports the records, gameplay scripts and meshes. It writes one ESP with the ESL flag, one SEQ and
the scripts and meshes under `dist/Skyrim Placeholders/`. A previous output folder is kept under `work/`.
Verification rebuilds from the lock and compares every file with the local output. CI rebuilds this folder from scratch.
Packaging uses only the verified build and adds the FOMOD metadata and banner from this repository.
Look for the ZIP and `SHA256SUMS.txt` under `artifacts/`.

## Change the menu or check against the game

```powershell
dotnet run --project src/Pack -c Release -- build --game "C:\Games\Skyrim Special Edition"
```

This needs the Creation Kit compiler, Data/Scripts.zip and Skyrim.esm. It compiles every Papyrus source, compares
the string tables of the upstream scripts, removes the username and machine from the new menu PEX and checks
the master references against the game. The SkyUI declaration is for compilation only. Other builds reuse the
committed menu PEX and check both its hash and the hash of its source. Use the game build to refresh both. The compiler can change timestamps
and string order. Repack from the same committed binaries to reproduce the ZIP with the same .NET runtime.

## Compatibility contract

The Guild retains its FormIDs because its scripts look up several records numerically. The build changes the
plugin name in TGTP_Room.psc and the matching whole string in the PEX, preserving the bytecode. The other
collections use fixed offsets. The three original menu quests resolve to one quest at 80A, including on player
load. The build recalculates interior cell groups and start-up quest IDs and compares the resulting links with
the original records by EditorID. Skyrim.esm is the only master. PlayerRef (14) is checked separately on each alias.

Compatible fixes to records, messages, scripts and meshes flow through a dependency update. A new menu option,
a renamed script, a new record type, a different master or a changed FormID contract needs review. Changes confined
to the standalone menus or installers are deliberately excluded.

## In-game release checks

Use a separate profile with none of the standalone mods and a save that has never loaded them.

- Without SkyUI, visit each site. Check missing, placed and removed items, hints and individual console toggles.
- With SkyUI, look for a single page. Change one hint at a time, reload and check persistence. Reset the defaults.
- In the Cistern, test a Delvin trophy, a job reward and the crown. Take and replace a trophy and check mode 2.
- At Bromjunaar, place and remove a mask and verify the ninth position before and after the altar opens.
- In the Underforge, check an empty stand before a hunt, during it, after speaking with Aela and after placement.

These are manual checks. Passing CI does not establish how a save behaves in Skyrim.
