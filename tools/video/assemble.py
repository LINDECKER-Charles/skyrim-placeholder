"""Prepare the HyperFrames edit from the three local Blender plates. Never render."""
# SPDX-License-Identifier: GPL-3.0-or-later
import argparse
import html
import json
import os
import re
import shutil
import subprocess
from pathlib import Path

HERE = Path(__file__).resolve().parent
ROOT = HERE.parents[1]
PROJECT = ROOT / "work" / "video" / "film"
AVT = Path(os.environ.get("AVT_HOME") or Path(os.environ["LOCALAPPDATA"]) / "AIVideoToolkit") / "python/Scripts/avt.exe"
FPS = 30
EMBLEMS = ("emblem-guild.png", "emblem-mask.png", "emblem-claws.png")
SOURCES = {"guild": "skyrim-thief-guilde-placeholder", "totems": "skyrim-underforge-placeholder",
           "masks": "skyrim-labyrinthian-placeholder"}

# Shot boundaries in the original plates. In points inclusive, out points exclusive.
CUTS = (
    ("statue", "guild", 0, 966),          # see a cast, examine it, find the statue and return it
    ("stands", "totems", 146, 337),      # the three empty stands
    ("hunt", "totems", 572, 860),        # all three totems return
    ("busts", "masks", 150, 262),        # eight glass masks
    ("altar", "masks", 573, 932),        # the masks return, revealing the ninth
    ("shelves", "guild", 1143, 1500),    # the full shelves, menu and end card
)
STARTS = {}
LENGTH = 0
for name, source, first, last in CUTS:
    STARTS[name] = LENGTH
    LENGTH += last - first

# Frame numbers keyed to the shots, including the interaction from the Guild film.
SHELVES = STARTS["shelves"]
OVERLAYS = {
    "name": (44, 171), "missing": (237, 435), "hint": (450, 518),
    "aim": (473, 529), "prompt": (483, 529), "box": (524, 696), "place": (870, 958),
    "totems": (STARTS["stands"] + 10, STARTS["hunt"] - 5),
    "masks": (STARTS["busts"] + 2, STARTS["altar"] - 3),
    "settings": (SHELVES + 54, SHELVES + 206),
    "end": (SHELVES + 213, LENGTH),
}


def seconds(frame):
    return round(frame / FPS, 6)


def probe(path):
    result = subprocess.run([AVT, "ffprobe", "-v", "error", "-show_streams", "-of", "json", path],
                            capture_output=True, check=True, encoding="utf-8")
    stream, = json.loads(result.stdout)["streams"]
    return stream


def verify(inputs):
    for path in inputs.values():
        if not path.is_file() or path.stat().st_size == 0:
            raise SystemExit(f"Missing source: {path}")
    for source in SOURCES:
        image = probe(inputs[f"{source}.mp4"])
        sound = probe(inputs[f"{source}.wav"])
        stop = max(last for _, room, _, last in CUTS if room == source)
        if (image["width"], image["height"], image["r_frame_rate"]) != (1920, 1080, "30/1"):
            raise SystemExit(f"{source}: expected a 1920 x 1080 plate at 30 fps")
        if (sound["sample_rate"], sound["channels"]) != ("48000", 2):
            raise SystemExit(f"{source}: expected 48 kHz stereo effects")
        if int(image["nb_frames"]) < stop or float(sound["duration"]) < seconds(stop) - 0.000001:
            raise SystemExit(f"{source}: the edit needs {stop} frames")
    for name in EMBLEMS:
        emblem = probe(inputs[name])
        if (emblem["width"], emblem["height"], emblem["pix_fmt"]) != (900, 900, "rgba"):
            raise SystemExit(f"{name}: expected the 900 x 900 gold emblem with alpha")
    menu = probe(inputs["menu.jpg"])
    if (menu["width"], menu["height"]) != (1920, 1080):
        raise SystemExit("Expected the 1920 x 1080 menu illustration")
    for name, _, first, last in CUTS:
        if not 0 <= first < last:
            raise SystemExit(f"Bad trim: {name}")
    for name, (first, last) in OVERLAYS.items():
        if not 0 <= first < last <= LENGTH:
            raise SystemExit(f"Bad overlay: {name}")


def media():
    tracks = []
    for name, source, first, last in CUTS:
        start, end = STARTS[name], STARTS[name] + last - first
        timing = (f'data-start="{seconds(start)}" data-duration="{round(seconds(end) - seconds(start), 6)}" '
                  f'data-media-start="{seconds(first)}"')
        tracks.append(f'<video class="clip plate" id="{name}" src="assets/{source}.mp4" muted playsinline {timing} data-track-index="0"></video>')
        fade = 0.7 if end == LENGTH else 0.04
        tracks.append(f'<audio class="clip" id="{name}-fx" src="assets/{source}.wav" {timing} '
                      f'data-volume="1" data-fade-in="0.04" data-fade-out="{fade}" data-track-index="6"></audio>')
    return "\n      ".join(tracks)


def page(hint):
    times = {key: {"start": seconds(a), "end": seconds(b)} for key, (a, b) in OVERLAYS.items()}
    content = {"media": media(), "sigil": (HERE / "marks.html").read_text(encoding="utf-8"),
               "told": "".join(f"<p>{html.escape(p)}</p>" for p in hint.replace("\r", "").split("\n\n")),
               "times": json.dumps({**times, "press": seconds(522)}), "length": seconds(LENGTH)}
    for key, timing in times.items():
        content[f"{key}.start"] = timing["start"]
        content[f"{key}.length"] = round(timing["end"] - timing["start"], 6)
    template = (HERE / "page.html").read_text(encoding="utf-8")
    return re.sub(r"\{\{([\w.]+)\}\}", lambda match: str(content[match[1]]), template)


def prepare(projects):
    rooms = {key: projects / name / "work" for key, name in SOURCES.items()}
    assets = {room: folder / "video/film/assets" for room, folder in rooms.items()}
    files = {f"{room}.mp4": path / "plate.mp4" for room, path in assets.items()}
    files.update({f"{room}.wav": path / "effects.wav" for room, path in assets.items()})
    for name in ("gsap.min.js", "box.svg", "key.png", "marker.svg", "crosshair.svg",
                 "fonts/light.ttf", "fonts/medium.ttf", "fonts/bold.ttf"):
        files[name] = assets["guild"] / name
    for name in ("menu.jpg", *EMBLEMS):
        files[name] = ROOT / "docs/images" / name
    verify(files)
    guild = json.loads((rooms["guild"] / "visuals/cistern.json").read_text(encoding="utf-8"))
    hint = next(t["hint"] for t in guild["trophies"] if t["name"] == "BeeStatue")
    result = page(hint)

    # Local, independent copies. A later Studio edit must never affect a source project.
    for name, source in files.items():
        target = PROJECT / "assets" / name
        target.parent.mkdir(parents=True, exist_ok=True)
        if target.exists() and (target.stat().st_size, target.stat().st_mtime_ns) == (source.stat().st_size, source.stat().st_mtime_ns):
            continue
        partial = target.with_suffix(target.suffix + ".partial")
        shutil.copy2(source, partial)
        partial.replace(target)
    (PROJECT / "index.html").write_text(result, encoding="utf-8")
    config = {"paths": {"assets": "assets"}, "media": {"autoProxy": False}}
    (PROJECT / "hyperframes.json").write_text(json.dumps(config, indent=2), encoding="utf-8")
    print(f"{PROJECT} | {LENGTH} frames | {seconds(LENGTH)} s | {FPS} fps")


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--projects", type=Path, default=ROOT.parent, help="Parent of the three source checkouts")
    prepare(parser.parse_args().projects)
