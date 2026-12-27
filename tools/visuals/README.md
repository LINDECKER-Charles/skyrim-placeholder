# Rebuild the gallery

The gallery uses the original Blender renders. The three source projects are listed in
[the credits](../../docs/images/CREDITS.md). Place their checkouts beside this repository,
using the repository names as folder names. Alternatively, pass their parent directory to
`--projects`. The tool reads the source projects without changing them.

Each checkout supplies its published JPEGs in `docs/images/` and these full-resolution files in
`work/visuals/frames/`.

| Repository | Blender renders |
|---|---|
| `skyrim-thief-guilde-placeholder` | `cover.png`, `wide.png`, `progress.png` |
| `skyrim-labyrinthian-placeholder` | `close.png` |
| `skyrim-underforge-placeholder` | `cover.png`, `fear.png` |

The room renders are local build outputs. To recreate them from an installed copy of Skyrim Special Edition,
follow the export and Blender steps in each source project's `tools/visuals/README.md`. Use the full
renders, since the crops depend on the original camera framing and dimensions. Match the gallery revisions
linked in the credits to reproduce the original illustrations.

## Gold emblems

The three transparent PNGs are included in `docs/images/`. To rebuild just these models, run Blender 5.1
from the repository root. This step uses no game assets or source checkouts.

```powershell
blender -b --factory-startup -t 4 --python-exit-code 3 --python tools/visuals/emblem.py -- docs/images --device cpu
```

Use `--only guild`, `--only mask` or `--only claws` after the output directory to select one model.
The optional `--device gpu` uses OptiX. The gallery was composed with the CPU renders.

## Compose the JPEGs

Run the following command at the root of this repository with Python 3.13, Pillow 13 and the
Windows Bahnschrift font installed.

```powershell
python tools/visuals/compose.py
```

By default the command writes 22 JPEGs to `docs/images/`. Use `--out DIR` to preview them elsewhere.
It copies 18 illustrations unchanged, composes the banner and both Nexus images, and draws one menu from
the names, defaults and help text in [SKPH_Menu.psc](../../src/Papyrus/SKPH_Menu.psc).
