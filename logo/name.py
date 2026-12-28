"""Draws the big name: نبرة and Nabra in the icon's round, plain hand. The icon's bowl and mic are the ن and its dot; the ر runs down into the first logo's oud, whose strings go to the right.
Run: python logo/name.py -> site/img/name.webp and mic.webp (the mic dances and the strings move, see site/oud.js), site/img/og.png, logo/word.png (installer), logo/nabra-logo-transparent.png"""
import os, numpy as np; from PIL import Image, ImageDraw, ImageFilter
H = os.path.join(os.path.dirname(os.path.abspath(__file__)), ".."); F = lambda *a: os.path.join(H, *a)
W, HT, Q = 2203, 856, 3; INK, GOLD = (0xff, 0xf4, 0xe8), (0xdf, 0xa9, 0x3f); PEN = 62; K = PEN / 42; RX, B = 962, 395   # RX: the ر; B: baseline
hi = Image.open(F("logo/original/nabra-logo-transparent.png")).convert("RGBA"); lo = Image.open(F("logo/original/nabra.webp")).convert("RGBA").resize((W, HT), Image.LANCZOS)   # lo has no strings
def gold(im):
    a = np.asarray(im).astype(float); t = np.clip(((a[..., 0] - a[..., 2]) / np.maximum(a[..., 0], 1) - .2) / .25, 0, 1); return a[..., 3] * t
def oud(strings):
    a = gold(hi); y, x = np.mgrid[0:HT, 0:W]; near = np.asarray(Image.fromarray(gold(lo).astype("uint8")).filter(ImageFilter.MaxFilter(7)))
    keep = ((x < 1000) & (y >= 505)) | ((x > 1560) & (y >= 490)) | (y >= 605); keep &= ~((x > 1190) & (x < 1300) & (y < 600))
    if not strings: keep &= (near > 25) | (x < 800) | (x > 1575)
    return np.where(keep, a, 0)
class Pen:
    def __init__(s): s.im = Image.new("L", (W * Q, HT * Q)); s.d = ImageDraw.Draw(s.im)
    def dot(s, x, y, r): s.d.ellipse([(x - r) * Q, (y - r) * Q, (x + r) * Q, (y + r) * Q], fill=255)
    def line(s, w, *pts):
        for (a, b), (c, d) in zip(pts, pts[1:]):
            n = max(1, int(np.hypot(c - a, d - b)));
            for i in range(n + 1): s.dot(a + (c - a) * i / n, b + (d - b) * i / n, w / 2)
    def curve(s, w, p, *c):
        for a, b, e in zip(c[::3], c[1::3], c[2::3]):
            t = np.linspace(0, 1, 160)[:, None]; q = (1-t)**3*np.array(p) + 3*(1-t)**2*t*np.array(a) + 3*(1-t)*t*t*np.array(b) + t**3*np.array(e); s.line(w, *q); p = e
    def ring(s, w, x, y, r): s.line(w, *[(x + r * np.cos(a), y + r * np.sin(a)) for a in np.linspace(0, 2 * np.pi, 90)])
    def get(s): return np.asarray(s.im.resize((W, HT), Image.LANCZOS)).astype(float) / 255
A = lambda x, y: (RX + (x - 612) * K, B + (y - 328) * K)   # the icon's own numbers, scaled
def arabic(p):
    p.curve(PEN, A(724, 164), A(708, 264), A(764, 328), A(840, 328), A(916, 328), A(972, 264), A(956, 164)); p.line(PEN, A(840, 328), A(612, 328)); p.ring(PEN, *A(366, 254), 74 * K)
    p.line(PEN, (RX, 296), (RX, 400)); p.curve(PEN, (RX, 400), (RX, 462), (925, 520), (868, 558))
    for t in np.linspace(0, 1, 60): p.dot(868 - 88 * t, 558 + 54 * t, PEN / 2 * (1 - .55 * t))   # melts into the oud's edge
def dots(p):
    for q in ((840, 408), (331, 118), (401, 118)): p.dot(*A(*q), 27 * K)
def latin(p, x, y, s):
    w = 44 * s; r, h = 86 * s, 236 * s
    def a(x): p.ring(w, x + r, y - r, r); p.line(w, (x + 2*r, y - 2*r), (x + 2*r, y))
    p.line(w, (x, y), (x, y - h), (x + 176*s, y), (x + 176*s, y - h)); x += 246 * s; a(x); x += 2*r + 88*s
    p.line(w, (x, y - h - 12*s), (x, y)); p.ring(w, x + r, y - r, r); x += 2*r + 80*s
    p.line(w, (x, y), (x, y - 2*r)); p.curve(w, (x, y - r + 8*s), (x, y - 2*r + 18*s), (x + 38*s, y - 2*r), (x + 88*s, y - 2*r)); x += 144 * s; a(x); return x + 2*r
def mic(p): x, y = A(840, 68); p.line(92 * K, (x, y + 46 * K), (x, y + 134 * K))
def layer(al, rgb):
    o = np.zeros((HT, W, 4)); o[..., :3] = rgb; o[..., 3] = np.clip(al, 0, 1) * 255; return Image.fromarray(o.round().astype("uint8"), "RGBA")
def whole(strings, withmic):
    p = Pen(); arabic(p); end = latin(p, 1606, B, .53); y = np.clip((np.arange(HT) - 415) / 165, 0, 1)[:, None, None]; rgb = np.array(INK) * (1 - y) + np.array(GOLD) * y   # the ر turns to gold on its way down
    d = Pen(); dots(d); im = layer(oud(strings) / 255, GOLD); im.alpha_composite(layer(p.get(), rgb)); im.alpha_composite(layer(d.get(), GOLD))
    if withmic: m = Pen(); mic(m); im.alpha_composite(layer(m.get(), INK))
    return im
if __name__ == "__main__":
    whole(False, False).resize((1680, 653), Image.LANCZOS).save(F("site/img/name.webp"), quality=92, method=6)
    x, y = A(840, 68); m = Pen(); mic(m); box = (round(x - 46*K) - 3, round(y) - 3, round(x + 46*K) + 3, round(y + 180*K) + 3); layer(m.get(), INK).crop(box).save(F("site/img/mic.webp"), quality=95, method=6)
    print("mic box", box, "left %.3f%% top %.3f%% width %.3f%%" % (box[0]/W*100, box[1]/HT*100, (box[2]-box[0])/W*100))
    full = whole(True, True); full.save(F("logo/nabra-logo-transparent.png"), optimize=True); full.resize((860, 334), Image.LANCZOS).save(F("logo/word.png"), optimize=True)
    y, x = np.mgrid[0:630, 0:1200]; t = np.clip((x / 1200 * .5 + (630 - y) / 630 * .5), 0, 1)[..., None]; bg = np.array([7, 32, 43]) * (1 - t) + np.array([15, 62, 77]) * t; og = Image.fromarray(bg.round().astype("uint8"), "RGB").convert("RGBA")
    og.alpha_composite(full.resize((1040, 404), Image.LANCZOS), (72, 113)); og.convert("RGB").save(F("site/img/og.png"), optimize=True)
