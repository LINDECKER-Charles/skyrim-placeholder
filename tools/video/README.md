# Skyrim Placeholders film

The combined edit runs for 2,273 frames at 30 fps (75.77 seconds, 1920 × 1080). It uses the original
Blender camera moves, glass and lighting. The interface and the [settings page](../../docs/images/menu.jpg)
are illustrations. The transitions from glass to an item are slower than the swaps in the game.

## Prepare without rendering

From the repository root on Windows, with Python 3 and the local AI Video Toolkit installed, run

```powershell
powershell.exe -NoProfile -ExecutionPolicy RemoteSigned -File tools/video/render.ps1 -Check
```

This checks stream metadata with FFprobe, assembles a local HyperFrames project in
`work/video/film/` and runs static lint. No camera, browser, preview or encoder runs in this mode.
The Guild template keeps the titles and key press in one page, so lint recommends sub-compositions.
The runtime layout and the final sound still need to be reviewed when rendering is scheduled.

The launcher looks for the three source folders beside this repository. Use `-Projects <parent>` to
choose another parent folder and `AVT_HOME` to override the default toolkit in local app data.
The [original projects](../../docs/images/CREDITS.md) must already have their local media. A fresh
Git checkout alone has no game assets.

| Source folder | Local inputs |
|---|---|
| `skyrim-thief-guilde-placeholder` | `work/video/film/assets/plate.mp4`, `effects.wav`, fonts, GSAP, key and message graphics, plus the statue hint in `work/visuals/cistern.json` |
| `skyrim-underforge-placeholder` | `work/video/film/assets/plate.mp4` and `effects.wav` |
| `skyrim-labyrinthian-placeholder` | `work/video/film/assets/plate.mp4` and `effects.wav` |

The edit copies the silent plates and separate ambient sounds and effects without re-encoding.
It contains no music. All copied media stay in the ignored `work/` folder. Preparing again refreshes
the project from [assemble.py](assemble.py), [page.html](page.html) and [marks.html](marks.html).
The page adapts Charles Lindecker's Guild film. The opening and end card use the gold emblems from
the [combined cover](../../docs/images/nexus-cover.jpg). A reflection follows the alpha of each PNG.
Their visible height and spacing match the cover, with 170 px of gold and 51 px between emblems.

## Shot list

| Output frames, inclusive | Action |
|---|---|
| 0–965 | Open in the Cistern. Examine the Queen Bee Statue, follow its hint to Goldenglow and see the trophy on the shelf. |
| 966–1444 | Three glass shapes mark the stands in the Underforge. Each gives way to its totem. |
| 1445–1915 | Eight masks return to the altar of Bromjunaar and reveal the ninth. |
| 1916–2272 | Return to the full Guild shelves. The four settings share one SkyUI menu. Close on all three emblems. |

## Scheduled render

The batch entry point follows the three source projects. Invoke `tools/video/render.ps1` without
`-Check` for `work/video/film.mp4`, or with `-Draft` for `work/video/film-draft.mp4`. Both modes
wait for Skyrim to close, run the HyperFrames runtime check and validate the resulting file with
`avt check`. Delivery uses PNG frame extraction and HyperFrames delivery quality. Neither mode
launches Blender since the three projects already supply the finished plates.
