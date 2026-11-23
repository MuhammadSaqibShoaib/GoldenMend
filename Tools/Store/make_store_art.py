"""
Builds the Google Play graphics from the game's own screen captures (Golden Mend > Capture Screen Screenshots):
five captioned 1080x1920 phone screenshots, the 1024x500 feature graphic and the 512x512 icon, into Store/.
Run from the repository root:  python Tools/Store/make_store_art.py
"""
import os

from PIL import Image, ImageDraw, ImageFilter, ImageFont

ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
SCREENS = os.path.join(ROOT, "Logs", "Screens")
OUT = os.path.join(ROOT, "Store")
FONTS = os.path.join(ROOT, "Assets", "ThirdParty", "Fonts", "Fredoka")
ICON = os.path.join(ROOT, "Assets", "_Game", "Content", "Icon", "AppIcon.png")

SKY_TOP = (201, 240, 255)
SKY_BOTTOM = (142, 197, 255)
TITLE = (35, 80, 181)
LIP = (255, 255, 255)
GOLD = (255, 201, 60)

SHOTS = [
    ("L12-phone.png", "Mend masterpieces,\nshard by shard"),
    ("8b-level-complete-next-hard-phone.png", "Seal every crack\nwith gold"),
    ("2-museum-phone.png", "Fill your own\nmuseum"),
    ("L30-phone.png", "Hard levels for\npuzzle lovers"),
    ("9-hint-offer-phone.png", "Stuck? A hint\nshows the way"),
]


def font(weight, size):
    return ImageFont.truetype(os.path.join(FONTS, f"Fredoka-{weight}.ttf"), size)


def sky(w, h):
    img = Image.new("RGB", (w, h))
    px = img.load()
    for y in range(h):
        t = y / (h - 1)
        c = tuple(round(SKY_TOP[i] + (SKY_BOTTOM[i] - SKY_TOP[i]) * t) for i in range(3))
        for x in range(w):
            px[x, y] = c
    # Two soft clouds so the band is not flat.
    glow = Image.new("L", (w, h), 0)
    d = ImageDraw.Draw(glow)
    d.ellipse((-w * 0.2, -h * 0.05, w * 0.55, h * 0.35), fill=120)
    d.ellipse((w * 0.5, h * 0.45, w * 1.25, h * 0.8), fill=90)
    glow = glow.filter(ImageFilter.GaussianBlur(w * 0.08))
    return Image.composite(Image.new("RGB", (w, h), (255, 255, 255)), img, glow)


def rounded(img, radius):
    mask = Image.new("L", img.size, 0)
    ImageDraw.Draw(mask).rounded_rectangle((0, 0, img.size[0] - 1, img.size[1] - 1), radius, fill=255)
    out = Image.new("RGBA", img.size)
    out.paste(img.convert("RGB"), (0, 0), mask)
    return out


def drop_shadow(base, card, pos, blur=28, alpha=70):
    shadow = Image.new("RGBA", base.size, (0, 0, 0, 0))
    sil = Image.new("RGBA", card.size, (23, 48, 95, alpha))
    shadow.paste(sil, (pos[0], pos[1] + 18), card)
    shadow = shadow.filter(ImageFilter.GaussianBlur(blur))
    base.alpha_composite(shadow)
    base.alpha_composite(card, pos)


def text_with_lip(draw, xy, text, fnt, fill, lip, spacing, anchor="ma"):
    x, y = xy
    draw.multiline_text((x, y + 6), text, font=fnt, fill=lip, spacing=spacing, anchor=anchor, align="center")
    draw.multiline_text((x, y), text, font=fnt, fill=fill, spacing=spacing, anchor=anchor, align="center")


def phone_screenshot(src, caption, index):
    W, H = 1080, 1920
    base = sky(W, H).convert("RGBA")
    d = ImageDraw.Draw(base)
    text_with_lip(d, (W // 2, 70), caption, font("Bold", 92), TITLE, LIP, 10)

    shot = Image.open(os.path.join(SCREENS, src))
    scale = 1420 / shot.height
    shot = shot.resize((round(shot.width * scale), 1420), Image.LANCZOS)
    card = rounded(shot, 48)
    framed = Image.new("RGBA", (card.width + 20, card.height + 20), (0, 0, 0, 0))
    ImageDraw.Draw(framed).rounded_rectangle((0, 0, framed.width - 1, framed.height - 1), 58, fill=(255, 255, 255, 255))
    framed.alpha_composite(card, (10, 10))
    drop_shadow(base, framed, ((W - framed.width) // 2, H - framed.height - 60))
    path = os.path.join(OUT, f"phone-{index}.png")
    base.convert("RGB").save(path, optimize=True)
    return path


def feature_graphic():
    W, H = 1024, 500
    base = sky(W, H).convert("RGBA")
    d = ImageDraw.Draw(base)
    text_with_lip(d, (300, 140), "Golden Mend", font("Bold", 96), TITLE, LIP, 0)
    text_with_lip(d, (300, 268), "A calm kintsugi puzzle", font("SemiBold", 40), (43, 74, 139), LIP, 0)
    d.rounded_rectangle((150, 340, 450, 348), 4, fill=GOLD)

    for i, (src, angle, x, y) in enumerate([("L12-phone.png", 8, 640, 40), ("8b-level-complete-next-hard-phone.png", -6, 800, 70)]):
        shot = Image.open(os.path.join(SCREENS, src))
        shot = shot.resize((round(shot.width * 520 / shot.height), 520), Image.LANCZOS)
        card = rounded(shot, 26)
        framed = Image.new("RGBA", (card.width + 12, card.height + 12), (0, 0, 0, 0))
        ImageDraw.Draw(framed).rounded_rectangle((0, 0, framed.width - 1, framed.height - 1), 32, fill=(255, 255, 255, 255))
        framed.alpha_composite(card, (6, 6))
        framed = framed.rotate(angle, resample=Image.BICUBIC, expand=True)
        drop_shadow(base, framed, (x, y), blur=18, alpha=60)
    path = os.path.join(OUT, "feature-graphic.png")
    base.convert("RGB").save(path, optimize=True)
    return path


def icon():
    path = os.path.join(OUT, "icon-512.png")
    Image.open(ICON).convert("RGB").resize((512, 512), Image.LANCZOS).save(path, optimize=True)
    return path


if __name__ == "__main__":
    os.makedirs(OUT, exist_ok=True)
    for i, (src, caption) in enumerate(SHOTS, 1):
        print(phone_screenshot(src, caption, i))
    print(feature_graphic())
    print(icon())
