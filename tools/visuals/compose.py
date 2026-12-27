"""Compose the Skyrim Placeholders gallery from the three original Blender projects."""
# SPDX-License-Identifier: GPL-3.0-or-later
# Adapted from the three compose.py scripts credited in docs/images/CREDITS.md.
import argparse
import re
import shutil
from pathlib import Path

from PIL import Image, ImageDraw, ImageFilter, ImageFont, ImageOps

ROOT = Path(__file__).resolve().parents[2]
FACE = Path("C:/Windows/Fonts/bahnschrift.ttf")

WHITE, GREY, GLASS, INK = (238, 238, 232), (186, 190, 192), (170, 214, 240), (8, 10, 12)
TITLE = "Skyrim Placeholders"
GUILD = "skyrim-thief-guilde-placeholder"
MASKS = "skyrim-labyrinthian-placeholder"
TOTEMS = "skyrim-underforge-placeholder"
GALLERY = {
    GUILD: ("shelves-missing", "shelves-progress", "shelves-full", "left-shelf", "right-shelf", "bust-and-crown", "hint"),
    MASKS: ("altar-missing", "altar-progress", "altar-full", "whose", "hint"),
    TOTEMS: ("totems-missing", "totems-progress", "totems-found", "receptacle", "underforge", "hint"),
}
FULL = (1920, 1080)
CREAM = (226, 214, 184)
NOTICE = "Rendered in Blender from the files of the game, not an in-game screenshot"


def font(size, style="Light Condensed"):
    face = ImageFont.truetype(str(FACE), size)
    face.set_variation_by_name(style)
    return face


class Picture:
    """One view or montage, with the typography and marks of the original projects."""

    def __init__(self, image):
        self.image = image
        self.size, self.grounded = image.size, False

    def shade(self, stops, horizontal):
        """Darkens along one axis: (position 0..1, strength 0..255) stops."""
        length = self.size[0] if horizontal else self.size[1]
        line = []
        for i in range(length):
            at = i / (length - 1)
            (p0, v0), (p1, v1) = next((a, b) for a, b in zip(stops, stops[1:]) if at <= b[0])
            line.append(round(v0 + (v1 - v0) * (at - p0) / ((p1 - p0) or 1)))
        mask = Image.new("L", (length, 1) if horizontal else (1, length))
        mask.putdata(line)
        self.image.paste(Image.new("RGB", self.size, INK), mask=mask.resize(self.size))

    def text(self, at, words, size, colour=WHITE, style="Light Condensed", anchor="ls", spacing=0.0):
        """One line over a soft halo, letters `spacing` ems apart. Returns its width."""
        face, x, y = font(size, style), *at
        widths = [face.getlength(c) + size * spacing for c in words]
        total = sum(widths) - size * spacing
        left = x - total / 2 if anchor[0] == "m" else x - total if anchor[0] == "r" else x
        halo = Image.new("L", self.size)
        pen = ImageDraw.Draw(halo)
        places = [left + sum(widths[:i]) for i in range(len(words))]
        for place, letter in zip(places, words):
            pen.text((place, y), letter, 200, face, anchor="l" + anchor[1])
        self.image.paste(Image.new("RGB", self.size, INK), mask=halo.filter(ImageFilter.GaussianBlur(max(2, size / 9))))
        pen = ImageDraw.Draw(self.image)
        for place, letter in zip(places, words):
            pen.text((place, y), letter, colour, face, anchor="l" + anchor[1])
        return total

    def rule(self, x, y, width):
        """A thin line that fades at its right end."""
        fade = Image.linear_gradient("L").rotate(90).resize((round(width), 3))
        self.image.paste(Image.new("RGB", fade.size, GLASS), (round(x), round(y)), ImageOps.invert(fade) if fade.getpixel((0, 0)) < 128 else fade)

    def ground(self):
        """Darkens the lower edge, once, for the notice that every picture carries."""
        if not self.grounded:
            self.shade([(0, 0), (0.92, 0), (1, 170)], horizontal=False)
            self.grounded = True

    def marks(self, left, y, height):
        """Gold emblems, reduced with premultiplied alpha to avoid a dark fringe."""
        for name in ("guild", "mask", "claws"):
            with Image.open(ROOT / "docs" / "images" / f"emblem-{name}.png") as image:
                mark = image.crop(image.getchannel("A").getbbox()).convert("RGBa")
            size = (round(mark.width * height / mark.height), height)
            mark = mark.resize(size, Image.Resampling.LANCZOS).convert("RGBA")
            at = (left, round(y - height / 2))
            silhouette = Image.new("L", self.size)
            silhouette.paste(mark.getchannel("A"), at)
            self.image.paste(INK, (0, 0, *self.size), silhouette.filter(ImageFilter.GaussianBlur(height / 11)))
            self.image.paste(mark, at, mark)
            left += size[0] + round(0.30 * height)

    def save(self, out, name):
        width, height = self.size
        self.ground()
        self.text((width - 20, height - 14), NOTICE, max(13, round(height / 62)), GREY, anchor="rs")
        self.image.save(out / f"{name}.jpg", quality=90, optimize=True, progressive=True)
        print(f"{name}.jpg {width}x{height}")


def wrap(text, face, width):
    lines = []
    for paragraph in text.split("\n"):
        line = ""
        for word in paragraph.split():
            if face.getlength(f"{line} {word}") > width:
                lines.append(line)
                line = word
            else:
                line = f"{line} {word}".strip()
        lines.append(line)
    return lines


def menu(frame, script):
    """The page of the mod in the menu of SkyUI, drawn from its script, over the view."""
    source = script.read_text(encoding="utf-8")
    title = re.search(r'ModName = "(.+?)"', source)[1]
    options = re.findall(r'AddToggleOptionST\("(\w+)", "([^"]+)",', source)
    states = dict(re.findall(r"^State (\w+)\n(.*?)^EndState", source, re.MULTILINE | re.DOTALL))
    if title != TITLE or len(options) != 4 or {key for key, _ in options} != states.keys():
        raise ValueError(f"Check the title, option list and states of {script}")
    default = {}
    for key, block in states.items():
        value = re.search(r"OnDefaultST\(\)\n\s*\w+\((?:\w+, )?(True|False)\)", block)
        if not value:
            raise ValueError(f"Cannot read the default of {key} in {script}")
        default[key] = value[1] == "True"
    chosen = "Taking"
    about = re.search(r'SetInfoText\("([^"]+)"\)', states[chosen])[1]

    with Image.open(frame) as scene:
        picture = Picture(scene.convert("RGB"))
    left, top, right, bottom, split = 72, 116, 1210, 820, 420
    box = (left, top, right, bottom)
    behind = picture.image.crop(box).filter(ImageFilter.GaussianBlur(9))
    picture.image.paste(Image.blend(behind, Image.new("RGB", behind.size, INK), 0.84), box[:2])
    pen, line = ImageDraw.Draw(picture.image), (112, 114, 112)
    pen.rectangle(box, outline=line, width=2)
    pen.line([(split, top + 96), (split, bottom - 210)], fill=line, width=1)
    for y in (top + 96, bottom - 210):
        pen.line([(left + 34, y), (right - 34, y)], fill=line, width=1)
    picture.text((left + 40, top + 62), "MOD CONFIGURATION", 32, GREY, spacing=0.05)
    picture.text((split + 36, top + 62), title.upper(), 40, style="SemiBold Condensed", spacing=0.05)
    picture.text((left + 40, top + 172), title, 34, style="SemiBold Condensed")
    for i, (state, label) in enumerate(options):
        y = top + 176 + 84 * i
        if state == chosen:
            band = Image.new("L", picture.size)
            ImageDraw.Draw(band).rectangle([split + 20, y - 46, right - 34, y + 22], fill=46)
            picture.image.paste(Image.new("RGB", picture.size, GLASS), mask=band)
        picture.text((split + 40, y), label, 38, WHITE if state == chosen else GREY)
        x = right - 96
        pen = ImageDraw.Draw(picture.image)
        pen.rectangle([x, y - 30, x + 34, y + 4], outline=CREAM, width=2)
        if default[state]:
            pen.line([(x + 7, y - 14), (x + 15, y - 5), (x + 28, y - 24)], fill=CREAM, width=4, joint="curve")
    y = bottom - 162
    for told in wrap(about.replace("\\n", "\n"), font(30), right - left - 90):
        picture.text((left + 44, y), told, 30, WHITE)
        y += 40
    picture.shade([(0, 0), (0.75, 0), (1, 225)], horizontal=False)
    picture.marks(74, 967, 96)
    picture.text((378, 958), "One menu for all three collections", 60, style="SemiBold Condensed", spacing=0.02)
    picture.text((378, 1010), "Optional settings in SkyUI", 34, GREY)
    return picture


def montage(frames, size):
    """Three adjacent crops, centred on the Guild's bust, Volsung and the Totem of Fear."""
    w, h = size
    canvas = Image.new("RGB", size, INK)
    # Source rectangles in pixels of the Blender renders. Keep each subject at its original aspect ratio.
    if size == FULL:
        panels = [(GUILD, "cover", 1120, 320, 0, 1080),
                  (MASKS, "close", 1510, 1114, 0, 1080),
                  (TOTEMS, "fear", w, 174, 145, 845)]
    else:
        panels = [(GUILD, "wide", 734, 205, 0, 600),
                  (MASKS, "close", 998, 1097, 217, 646),
                  (TOTEMS, "cover", w, 1323 - round(444 * (w - 998) / h), 185, 888)]
    start = 0
    for location, name, end, x, y, height in panels:
        width = round(height * (end - start) / h)
        with Image.open(frames[location] / f"{name}.png") as frame:
            if x + width > frame.width or y + height > frame.height:
                raise ValueError(f"{location}/{name}.png requires the full resolution render")
            panel = frame.crop((x, y, x + width, y + height))
            canvas.paste(panel.resize((end - start, h), Image.Resampling.LANCZOS), (start, 0))
        if start:
            ImageDraw.Draw(canvas).line((start, 0, start, h), fill=INK, width=4 if size == FULL else 3)
        start = end
    return Picture(canvas)


def title(picture, cover):
    picture.shade([(0, 215), (0.29, 160), (0.50, 0), (1, 0)], horizontal=True)
    scale, top = (1, 380) if cover else (0.66, 98)
    left = round(76 * scale)
    if cover:
        picture.marks(left, 238, 170)
    picture.text((left, top), "SKYRIM SPECIAL EDITION", round(27 * scale), GREY, spacing=0.22)
    for word in TITLE.split():
        top += round(104 * scale)
        width = picture.text((left, top), word, round(100 * scale), style="SemiBold Condensed", spacing=0.01)
    top += round(34 * scale)
    picture.rule(left, top, width)
    picture.text((left, top + round(54 * scale)), "See what is missing. Know where to look.", round(38 * scale))
    if cover:
        picture.text((left, top + 108), "15 trophies, 9 masks and 3 totems", 38, GREY)
    return picture


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--projects", type=Path, default=ROOT.parent, help="Parent of the three source checkouts")
    parser.add_argument("--out", type=Path, default=ROOT / "docs" / "images")
    args = parser.parse_args()
    args.out.mkdir(parents=True, exist_ok=True)
    frames = {mod: args.projects / mod / "work" / "visuals" / "frames" for mod in GALLERY}
    for mod, names in GALLERY.items():
        for name in names:
            original = args.projects / mod / "docs" / "images" / f"{name}.jpg"
            prefix = {MASKS: "mask-", TOTEMS: "totem-"}.get(mod, "") if name == "hint" else ""
            shutil.copyfile(original, args.out / (prefix + original.name))
    title(montage(frames, FULL), True).save(args.out, "nexus-cover")
    title(montage(frames, (1280, 400)), False).save(args.out, "banner")
    header = montage(frames, (1300, 372))
    header.shade([(0, 150), (0.4, 0), (1, 0)], horizontal=True)
    header.save(args.out, "nexus-header")
    script = ROOT / "src" / "Papyrus" / "SKPH_Menu.psc"
    menu(frames[GUILD] / "progress.png", script).save(args.out, "menu")


if __name__ == "__main__":
    main()
