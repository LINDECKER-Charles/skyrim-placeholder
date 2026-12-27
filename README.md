![Skyrim Placeholders](docs/images/banner.jpg)

# Skyrim Placeholders

**English** | [Français](README.fr.md)

[![CI](https://github.com/LINDECKER-Charles/skyrim-placeholder/actions/workflows/ci.yml/badge.svg)](https://github.com/LINDECKER-Charles/skyrim-placeholder/actions/workflows/ci.yml)
[![CodeQL](https://github.com/LINDECKER-Charles/skyrim-placeholder/actions/workflows/codeql.yml/badge.svg)](https://github.com/LINDECKER-Charles/skyrim-placeholder/actions/workflows/codeql.yml)
[![License: GPL-3.0-or-later](https://img.shields.io/badge/license-GPL--3.0--or--later-blue.svg)](LICENSE)

A glass cast marks each missing item in the Cistern, at the altar of Bromjunaar and in the Underforge.
Examine the empty spot for a hint. The glass disappears when the real thing takes its place.

- **15 Thieves Guild trophies.** Find the items to give Delvin and see how many jobs you have done.
- **9 Dragon Priest masks.** Ask a bust which mask belongs there and where to look for its owner.
- **3 Totems of Hircine.** The hints change as you follow the Companions’ story and hunt with Aela.

One light plugin, one optional SkyUI menu. No SKSE needed, no new quest in your journal and no edits to game records.

[Download the mod](https://github.com/LINDECKER-Charles/skyrim-placeholder/releases/latest) ·
[Installation](#installation) · [Settings](#settings)

*The illustrations are Blender renders. The messages and menu are mock-ups.
[Credits and method](docs/images/CREDITS.md).*

## The 15 trophies

![The shelves at the start, with 15 glass casts](docs/images/shelves-missing.jpg)

| Examining a cast | A few jobs later |
|---|---|
| ![The message of a cast: quest and hint](docs/images/hint.jpg) | ![Some trophies in place, the others in glass](docs/images/shelves-progress.jpg) |

Every hint, shelf by shelf:

| Left shelf | Right shelf | Bust and crown |
|---|---|---|
| ![The left shelf and its seven hints](docs/images/left-shelf.jpg) | ![The right shelf and its six hints](docs/images/right-shelf.jpg) | ![The bust, the crown and their hints](docs/images/bust-and-crown.jpg) |

| Trophies | How they are earned | What the hint says |
|---|---|---|
| Queen Bee Statue, Honningbrew Decanter, East Empire Shipping Map, Model Ship, Dwemer Puzzle Cube, Bust of the Gray Fox, Left Eye of the Falmer | Found during the quests of the Guild, then given to Delvin Mallory | The quest and the place. Once you carry the item, it sends you to Delvin. |
| Jeweled Candlestick, Ornate Drinking Horn, Golden Ship Model, Golden Urn, Jeweled Goblet, Jeweled Pitcher, Jeweled Flagon | Gifts for the odd jobs of Delvin and Vex | The usual number of jobs, and how many you have done |
| Barenziah's Crown | *No Stone Unturned* | How many stones you have found, and who to talk to |

## The nine masks

![The altar at the start, with eight glass masks](docs/images/altar-missing.jpg)

| Examining a bust | A few priests later |
|---|---|
| ![The message of a bust: name, place and hint](docs/images/mask-hint.jpg) | ![Some masks in place, the others in glass](docs/images/altar-progress.jpg) |

| Whose is it? | All of them, together |
|---|---|
| ![Each bust, its priest and his place](docs/images/whose.jpg) | ![The altar open, with the nine masks](docs/images/altar-full.jpg) |

| Bust | What the hint says |
|---|---|
| Volsung, Vokun, Otar, Krosis | The place, which side of a town it is on, and where the priest rests |
| Rahgot, Hevnoraak | The same, with the quest of the place |
| Morokei | *The Staff of Magnus*, the quest that opens Labyrinthian |
| Nahkriin | *The World-Eater's Eyrie*. You go there only once: the hint warns you not to leave without the mask. |
| Konahrik | He is inside the head of the altar, which opens once the other eight are in place together |

Konahrik stays hidden until the altar opens, as in the base game. After that, his glass shows when you take his mask. A
mask that you have already brought to the altar no longer needs a hint: once it has opened, the busts only tell that their
place is kept.

## The three Totems of Hircine

![The three stands, each with its glass cast](docs/images/totems-missing.jpg)

| Examining a stand | The first totem is back |
|---|---|
| ![The message of a stand: totem, quest, hint and progress](docs/images/totem-hint.jpg) | ![One totem in place, the two others in glass](docs/images/totems-progress.jpg) |

| The room | When a totem can be placed |
|---|---|
| ![The Underforge and its three stands](docs/images/underforge.jpg) | ![The same stand twice: the hint of the mod, then the receptacle of the game](docs/images/receptacle.jpg) |

The totems come one by one, always in the same order: Totem of the Hunt, Totem of Brotherhood, Totem of Fear.

| When | What the hint says |
|---|---|
| The story of the Companions is not over | To finish it first. Nothing more, so nothing is spoiled. |
| The story is over | Who to ask for work, which totem comes first, how many are back |
| You are after this very totem | What to do once you have it |
| You do not carry the beast blood, or no longer do | Who usually takes part in the hunt |
| You have shown the totem to Aela | Nothing: the stand is the one of the game, and you place the totem |

## Installation

[Download the archive](https://github.com/LINDECKER-Charles/skyrim-placeholder/releases/latest), install it with your
mod manager and enable `SkyrimPlaceholders.esp` (ESL flagged). Skyrim Special Edition 1.5.97 or later is required.
[SkyUI](https://www.nexusmods.com/skyrimspecialedition/mods/12604) adds the optional menu.

**Choose the pack or the standalone mods.** This pack replaces
[the trophies](https://github.com/LINDECKER-Charles/skyrim-thief-guilde-placeholder),
[the masks](https://github.com/LINDECKER-Charles/skyrim-labyrinthian-placeholder) and
[the totems](https://github.com/LINDECKER-Charles/skyrim-underforge-placeholder). Disable the standalone mods,
including their scripts. Use a save that has never loaded them. The pack does not migrate their saved data.

## Settings

SkyUI puts all four settings on one page, **Skyrim Placeholders**. Without SkyUI, use the console.

| Setting | Default | Console |
|---|---|---|
| Thieves Guild - Show hints | On | `set TGTP_ShowHints to 0` / `1` |
| Allow taking trophies back | Off | `set TGTP_LockTrophies to 1` / `0` |
| Dragon Priest Masks - Show hints | On | `set DPMP_ShowHints to 0` / `1` |
| Underforge - Show hints | On | `set UFTP_ShowHints to 0` / `1` |

Only the seven items given to Delvin can be taken back from the shelves. Take a mask back as usual and the glass returns. Once you show a totem to Aela, use the original stand.

![The settings page: hints on, taking trophies back off](docs/images/menu.jpg)

A trophy that you take leaves its glass on the shelf. Activate that glass with the item in your bag to put it back,
even once the setting is off again. The gifts for the odd jobs and the crown never leave, as in the base game.

Some mods look for the items of the base game themselves: the museum of
[Legacy of the Dragonborn](https://www.nexusmods.com/skyrimspecialedition/mods/11802), for example, collects them from
these shelves. `set TGTP_LockTrophies to 2` brings those very items back a few seconds later.

## Compatibility

- **Bromjunaar Sanctuary.** Glass follows the original busts. Extra masks and busts from other mods are left alone.
- **Underforge.** The glass follows the totems themselves, even if another mod changes the conditions of the hunt.

- **Overhauls of the Cistern:** the plugin does not touch the cell, so their light, music and furniture stay. If one
  moves the trophies, the placeholders follow.
- **Mesh and texture replacers:** a trophy given to the Guild uses your replacer. The glass cast keeps the shape of the
  base game.
- **Mods that change the number of odd jobs:** the placeholders follow the quest, whatever the number. Only the "usually"
  of the hint is the one of the base game.
- **Unofficial Skyrim Special Edition Patch:** works with it and without it. Without it, the Jeweled Pitcher never
  reaches its shelf in the base game; this mod puts it there.

## Uninstalling

Go to the Cistern, type `set TGTP_LockTrophies to 2`, wait about ten seconds so that the items of the game come back,
leave the Cistern and save. Then remove the mod. A trophy that you carry stays in your bag.

## Building it yourself

[Build the pack or update a dependency](docs/build.md) · [Recreate the gallery](tools/visuals/README.md) ·
[Prepare the film](tools/video/README.md)

## License

[GPL-3.0-or-later](LICENSE) for the plugin, the scripts and the tool. The glass meshes of the release derive from those
of Skyrim, which belong to Bethesda Softworks.
