"""
Draws the Sky Breeze app icon: a kintsugi bowl glazed with a crop of Hokusai's Great Wave, joined by gold seams,
on the game's sky. Writes Assets/_Game/Content/Icon/AppIcon.png (1024) and Store/icon-512.png.
Run from the repository root:  python Tools/Store/make_icon.py
"""
import os

from PIL import Image, ImageChops, ImageDraw, ImageFilter

ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
ART = os.path.join(ROOT, "Assets", "_Game", "Content", "Art", "great-wave.jpg")
OUT_ICON = os.path.join(ROOT, "Assets", "_Game", "Content", "Icon", "AppIcon.png")
OUT_STORE = os.path.join(ROOT, "Store", "icon-512.png")

S = 2048  # drawn at 2x, then reduced for smooth edges
SKY_TOP = (201, 240, 255)
SKY_BOTTOM = (120, 182, 255)
GOLD = (255, 201, 60)
GOLD_DARK = (196, 135, 18)
GOLD_LIGHT = (255, 238, 170)


def sky():
    img = Image.new("RGB", (S, S))
    d = ImageDraw.Draw(img)
    for y in range(S):
        t = y / (S - 1)
        d.line([(0, y), (S, y)], fill=tuple(round(SKY_TOP[i] + (SKY_BOTTOM[i] - SKY_TOP[i]) * t) for i in range(3)))
    glow = Image.new("L", (S, S), 0)
    g = ImageDraw.Draw(glow)
    g.ellipse((S * 0.18, S * 0.08, S * 0.82, S * 0.62), fill=170)
    glow = glow.filter(ImageFilter.GaussianBlur(S * 0.09))
    return Image.composite(Image.new("RGB", (S, S), (255, 255, 255)), img, glow)


def bowl_mask():
    """A wide tea bowl seen slightly from above: an elliptical rim on a rounded body with a short foot."""
    m = Image.new("L", (S, S), 0)
    d = ImageDraw.Draw(m)
    cx = S / 2
    top, rim_h = S * 0.34, S * 0.13
    left, right = S * 0.17, S * 0.83
    cy = top + rim_h / 2
    d.ellipse((left, top, right, top + rim_h), fill=255)
    d.chord((left, cy - S * 0.38, right, cy + S * 0.38), 0, 180, fill=255)
    d.rounded_rectangle((cx - S * 0.11, cy + S * 0.33, cx + S * 0.11, cy + S * 0.41), S * 0.02, fill=255)
    return m


def wave_texture():
    art = Image.open(ART).convert("RGB")
    w, h = art.size
    # The crest of the great wave, upper left of the print.
    box = (int(w * 0.08), int(h * 0.05), int(w * 0.58), int(h * 0.05 + w * 0.5))
    return art.crop(box).resize((S, S), Image.LANCZOS)


def seam(draw, pts, width):
    draw.line(pts, fill=GOLD_DARK, width=int(width * 1.35), joint="curve")
    draw.line(pts, fill=GOLD, width=int(width), joint="curve")
    draw.line([(x - width * 0.12, y - width * 0.12) for x, y in pts], fill=GOLD_LIGHT, width=max(2, int(width * 0.32)), joint="curve")


def main():
    base = sky().convert("RGBA")
    mask = bowl_mask()

    shadow = Image.new("RGBA", (S, S), (23, 48, 95, 0))
    shadow.putalpha(mask.point(lambda a: int(a * 0.35)))
    shadow = ImageChops.offset(shadow, 0, int(S * 0.035)).filter(ImageFilter.GaussianBlur(S * 0.03))
    base.alpha_composite(shadow)

    glaze = wave_texture().convert("RGBA")
    # Shade the body: lighter at the rim, deeper toward the foot, for a rounded look.
    shade = Image.new("L", (S, S), 0)
    sd = ImageDraw.Draw(shade)
    for y in range(S):
        t = max(0.0, min(1.0, (y - S * 0.4) / (S * 0.4)))
        sd.line([(0, y), (S, y)], fill=int(90 * t))
    dark = Image.new("RGBA", (S, S), (12, 24, 60, 255))
    glaze = Image.composite(dark, glaze, shade.point(lambda a: a))
    glaze.putalpha(mask)
    base.alpha_composite(glaze)

    d = ImageDraw.Draw(base)
    # The foot ring in a solid deep glaze, so the base reads as one piece.
    cx, cy = S / 2, S * 0.34 + S * 0.13 / 2
    d.rounded_rectangle((cx - S * 0.11, cy + S * 0.345, cx + S * 0.11, cy + S * 0.41), S * 0.02, fill=(28, 52, 104, 255))

    # Rim: the inside of the bowl as a darker ellipse with a white lip.
    left, right, top, rim_h = S * 0.17, S * 0.83, S * 0.34, S * 0.13
    d.ellipse((left, top, right, top + rim_h), fill=(32, 58, 110, 255), outline=(255, 255, 255, 255), width=int(S * 0.018))
    d.ellipse((left + S * 0.05, top + S * 0.02, right - S * 0.05, top + rim_h - S * 0.025), fill=(46, 82, 150, 255))

    # Gold kintsugi seams across the body.
    layer = Image.new("RGBA", (S, S), (0, 0, 0, 0))
    ld = ImageDraw.Draw(layer)
    w = S * 0.022
    seam(ld, [(S * 0.27, S * 0.45), (S * 0.35, S * 0.5), (S * 0.33, S * 0.56), (S * 0.42, S * 0.62), (S * 0.4, S * 0.69), (S * 0.47, S * 0.76)], w)
    seam(ld, [(S * 0.77, S * 0.47), (S * 0.68, S * 0.53), (S * 0.71, S * 0.59), (S * 0.61, S * 0.66)], w)
    seam(ld, [(S * 0.42, S * 0.62), (S * 0.52, S * 0.6), (S * 0.61, S * 0.66)], w * 0.8)
    clip = Image.new("L", (S, S), 0)
    ImageDraw.Draw(clip).rectangle((0, top + rim_h * 0.55, S, S), fill=255)
    layer.putalpha(ImageChops.multiply(layer.getchannel("A"), ImageChops.multiply(mask, clip)))
    base.alpha_composite(layer)

    # A soft highlight on the left of the body.
    hl = Image.new("L", (S, S), 0)
    ImageDraw.Draw(hl).ellipse((S * 0.22, S * 0.47, S * 0.34, S * 0.66), fill=110)
    hl = ImageChops.multiply(hl.filter(ImageFilter.GaussianBlur(S * 0.025)), mask)
    base.alpha_composite(Image.new("RGBA", (S, S), (255, 255, 255, 0)), (0, 0))
    white = Image.new("RGBA", (S, S), (255, 255, 255, 255))
    white.putalpha(hl)
    base.alpha_composite(white)

    icon = base.convert("RGB").resize((1024, 1024), Image.LANCZOS)
    icon.save(OUT_ICON, optimize=True)
    os.makedirs(os.path.dirname(OUT_STORE), exist_ok=True)
    icon.resize((512, 512), Image.LANCZOS).save(OUT_STORE, optimize=True)
    print(OUT_ICON)
    print(OUT_STORE)


if __name__ == "__main__":
    main()
