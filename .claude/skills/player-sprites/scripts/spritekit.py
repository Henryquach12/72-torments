"""Pixel tools for building 72 Torments player sprites out of the frames that already exist.

Needs Pillow, numpy, scipy. Frames are numbered from 1, like the sheets are read: left to right, top to bottom.

    python spritekit.py overview OUT.png                          every WithSword frame, numbered
    python spritekit.py zoom ACTION N X0 Y0 X1 Y1 OUT.png          one frame enlarged, with coordinates for cutting
    python spritekit.py compare ACTION N X0 Y0 X1 Y1 SHEET COLS M X0 Y0 X1 Y1 OUT.png   original (left) vs new frame (right)
    python spritekit.py check SHEET COLS FRAMES                    is the sheet ready for Unity?
"""
import json, math, random, sys
from pathlib import Path
import numpy as np
from PIL import Image, ImageDraw
from scipy import ndimage as nd

ROOT = Path(__file__).resolve().parents[4]
KIT = ROOT / 'unity_ready_assets'
G = 4                                   # one art pixel is about 4 image pixels
CW, CH, GROUND = 1024, 896, 880         # cell size of the attack sheets, y of the ground line inside a cell
WORK = (1040, 1200)                     # working canvas: a cell plus room for parts that stick out
BLACK, RED, DARKRED = (0x12, 0x0a, 0x17, 255), (0xc4, 0x18, 0x1f, 255), (0x7e, 0x1f, 0x23, 255)
PURPLE, WHITE, LINING = (0x5e, 0x40, 0x69, 255), (255, 255, 255, 255), (0x14, 0x0c, 0x1b, 255)
LUM = [.3, .59, .11]
_frames = {}


def animations(group='WithSword'):
    return {a['action']: a for a in json.loads((KIT / 'sprite_manifest.json').read_text(encoding='utf-8'))['animations'] if a['group'] == group}


def frame(action, n, group='WithSword'):
    """frame n (from 1) of an existing sheet, RGBA"""
    key = (group, action, n)
    if key not in _frames:
        a = animations(group)[action]; w, h = a['cellWidth'], a['cellHeight']; cols = a.get('columns') or a['frames']
        c, r = (n - 1) % cols, (n - 1) // cols
        _frames[key] = Image.open(KIT / a['sheetPath']).convert('RGBA').crop((c * w, r * h, (c + 1) * w, (r + 1) * h))
    return _frames[key].copy()


# ---------- cutting and placing ----------
def blank():
    return Image.new('RGBA', WORK, (0, 0, 0, 0))


def _polymask(size, polys):
    m = Image.new('L', size, 0); d = ImageDraw.Draw(m)
    for p in polys: d.polygon([tuple(q) for q in p], fill=255)
    return np.array(m) > 0


def cut(im, *polys, minus=(), grid=False):
    """keep what is inside the polygons and outside `minus`. grid=True: the cut follows the art pixels (use it for visible edges)"""
    a = np.array(im); m = _polymask(im.size, polys) & (a[..., 3] > 127)
    if minus: m &= ~_polymask(im.size, minus)
    if grid:
        h, w = m.shape; b = m.reshape(h // G, G, w // G, G).mean((1, 3)) >= .5
        m = np.repeat(np.repeat(b, G, 0), G, 1) & (a[..., 3] > 127)
    a[~m] = 0; a[m, 3] = 255
    return Image.fromarray(a)


def pixelate(im, g=G):
    """back onto the pixel grid after a rotation. Picks a real colour from each block, so nothing gets blurred"""
    a = np.array(im).astype(int); H, W = a.shape[:2]; H2, W2 = H // g * g, W // g * g
    b = a[:H2, :W2].reshape(H2 // g, g, W2 // g, g, 4).swapaxes(1, 2).reshape(H2 // g, W2 // g, g * g, 4)
    al = b[..., 3] > 127; n = al.sum(-1); on = n >= g * g / 2
    mean = np.where(al[..., None], b[..., :3], 0).sum(2) / np.maximum(n, 1)[..., None]
    k = (np.abs(b[..., :3] - mean[:, :, None]).sum(-1) + np.where(al, 0, 9999)).argmin(-1)
    pick = np.take_along_axis(b[..., :3], k[..., None, None], 2)[:, :, 0]
    o = np.zeros((H2 // g, W2 // g, 4), np.uint8); o[..., :3] = pick * on[..., None]; o[..., 3] = on * 255
    out = np.zeros((H, W, 4), np.uint8); out[:H2, :W2] = np.repeat(np.repeat(o, g, 0), g, 1)
    return Image.fromarray(out)


def place(im, anchor, to, rot=0, sx=1., sy=1., px=0):
    """point `anchor` of im lands on `to` in the working canvas. rot = degrees clockwise, sx=-1 mirrors, px=G after any rotation or scaling"""
    t = math.radians(rot); c, s = math.cos(t), math.sin(t); a, b, d, e = c / sx, s / sx, -s / sy, c / sy
    M = (a, b, anchor[0] - a * to[0] - b * to[1], d, e, anchor[1] - d * to[0] - e * to[1])
    o = im.transform(WORK, Image.AFFINE, M, Image.NEAREST)
    return pixelate(o, px) if px else o


def move(im, dx, dy):
    return place(im, (0, 0), (dx, dy))


def over(base, *layers):
    for l in layers: base.alpha_composite(l)
    return base


# ---------- making pieces match ----------
_cloth = None


def tint(im, keep=()):
    """give cloth the exact colours of the idle sheet (the sheets differ slightly). keep = boxes to leave alone, e.g. the sword"""
    global _cloth
    if _cloth is None:
        c = np.concatenate([np.array(frame('idle', q))[380:800, 430:600].reshape(-1, 4) for q in (1, 3)]).astype(int)
        c = c[c[:, 3] > 0][:, :3]; c = c[(np.ptp(c, axis=1) < 34) & (c[:, 0] - c[:, 2] <= 8)]; l = (c * LUM).sum(1)
        ks = [v for v in range(8, 90) if (abs(l - v) <= 1).sum() > 25]
        _cloth = np.array([np.median(c[abs(l - min(ks, key=lambda z: abs(z - v))) <= 1], axis=0) for v in range(256)])
    a = np.array(im).astype(int); l = (a[..., :3] * LUM).sum(-1).round().astype(int)
    m = (a[..., 3] > 0) & (np.ptp(a[..., :3], axis=-1) < 34) & (a[..., 0] - a[..., 2] <= 8) & (a[..., 2] >= a[..., 1] - 1) & (l < 62)
    for x0, y0, x1, y1 in keep: m[y0:y1, x0:x1] = False
    a[m, :3] = _cloth[l[m]]
    return Image.fromarray(a.astype(np.uint8))


def edge(im, g=G):
    """dark contour where a cut left a light edge"""
    a = np.array(im); on = a[..., 3] > 0; inner = on.copy()
    for dx, dy in ((g, 0), (-g, 0), (0, g), (0, -g)): inner &= np.roll(on, (dy, dx), (0, 1))
    a[on & ~inner & ((a[..., :3] * LUM).sum(-1) > 26)] = BLACK
    return Image.fromarray(a)


def remove_sword(im, keep=()):
    """delete red / bright violet leftovers of the old sword from a cut body. keep = boxes with belt or vial"""
    a = np.array(im); r, g, b = (a[..., i].astype(int) for i in range(3)); on = a[..., 3] > 0
    bad = on & (((r - g) > 30) | ((r + b - 2 * g > 62) & (r > 95)))
    for x0, y0, x1, y1 in keep: bad[y0:y1, x0:x1] = False
    bad = nd.binary_dilation(bad, iterations=3) & on
    for x0, y0, x1, y1 in keep: bad[y0:y1, x0:x1] = False
    a[bad] = 0
    return Image.fromarray(a)


def clean(im, speck=160, hole=900):
    """drop stray specks and close small see-through holes in a body"""
    a = np.array(im)
    for solid, limit, value in ((True, speck, 0), (False, hole, LINING)):
        l, n = nd.label((a[..., 3] > 0) == solid)
        for i, v in enumerate(nd.sum(l > 0, l, range(1, n + 1))):
            if v < limit: a[l == i + 1] = value
    return Image.fromarray(a)


def patch(points, colour=LINING):
    """flat dark shape for shadow behind pieces. Not for arms, hands or anything the eye looks at"""
    a = np.zeros((WORK[1], WORK[0], 4), np.uint8); a[_polymask(WORK, [points])] = colour
    return pixelate(Image.fromarray(a))


class FX:
    """effects drawn on the pixel grid, repeatable through the seed. Coordinates are cell pixels"""
    def __init__(s, seed):
        s.im = Image.new('RGBA', (CW // G, CH // G), (0, 0, 0, 0)); s.d = ImageDraw.Draw(s.im); s.r = random.Random(seed)

    def layer(s):
        o = blank(); o.paste(s.im.resize((CW, CH), 0), (0, 0)); return o

    def poly(s, points, colour):
        s.d.polygon([(x / G, y / G) for x, y in points], fill=colour)

    def spike(s, x, y, angle, length, half, colour):        # tapered shard, angle 90 = up
        t = math.radians(angle); ux, uy = math.cos(t), -math.sin(t)
        s.poly([(x - uy * half, y + ux * half), (x + ux * length, y + uy * length), (x + uy * half, y - ux * half)], colour)

    def speedline(s, x, y0, y1, colour):
        x //= G; y0 //= G; y1 //= G; s.d.line((x, y0, x, y1), fill=colour); s.d.line((x + 1, y0 + (y1 - y0) // 4, x + 1, y1 - (y1 - y0) // 4), fill=colour)

    def debris(s, n, cx, cy, rx, ry, colours):
        for _ in range(n):
            a = s.r.uniform(0, math.pi); q = s.r.uniform(.45, 1); x = cx + math.cos(a) * rx * q; y = cy - math.sin(a) * ry * q; k = s.r.choice((1, 1, 2, 2, 3))
            s.d.rectangle((x // G, y // G, x // G + k - 1, y // G + s.r.choice((0, 1, k - 1))), fill=s.r.choice(colours))


# ---------- output and checks ----------
def sheet(frames, cols):
    s = Image.new('RGBA', (CW * cols, CH * -(-len(frames) // cols)), (0, 0, 0, 0))
    for i, f in enumerate(frames): s.paste(f, (i % cols * CW, i // cols * CH))
    return s


def contact(frames, path, cols=4, scale=.5):
    """all frames on one picture, numbered, on a grey that shows dark edges and holes"""
    w, h = (int(max(f.size[i] for f in frames) * scale) for i in (0, 1)); o = Image.new('RGB', (w * cols, h * -(-len(frames) // cols)), (120, 120, 130)); d = ImageDraw.Draw(o)
    for i, f in enumerate(frames):
        g = f.resize((int(f.width * scale), int(f.height * scale)), 0); p = (i % cols * w, i // cols * h); o.paste(g, p, g)
        d.rectangle((*p, p[0] + w - 1, p[1] + h - 1), outline=(200, 200, 0)); d.text((p[0] + 4, p[1] + 2), str(i + 1), fill=(255, 255, 0))
    o.save(path)


def gif(steps, path, top=2.6, gravity_scale=128):
    """steps = [(frame, height above ground in units), ...] at 24 per second, shown half size over a ground line"""
    W, H = 512, int((top + 3.45) * gravity_scale); out = []
    for f, h in steps:
        im = Image.new('RGB', (W, H), DARKRED[:3]); gy = H - 18; ImageDraw.Draw(im).rectangle((0, gy, W, H), fill=(0x12, 0x0a, 0x19))
        g = f.resize((512, 448), 0); im.paste(g, (0, int(gy + 8 - 448 - h * gravity_scale)), g); out.append(im.quantize(96, dither=0))
    out[0].save(path, save_all=True, append_images=out[1:], duration=42, loop=0)


def zoom(im, box, scale=4, step=20):
    f = im.crop(box); f = f.resize((int(f.width * scale), int(f.height * scale)), 0); b = Image.new('RGB', f.size, (150, 150, 165)); b.paste(f, (0, 0), f)
    d = ImageDraw.Draw(b)
    for axis in (0, 1):
        for v in range(-(-box[axis] // step) * step, box[axis + 2], step) if step else ():
            q = (v - box[axis]) * scale; d.line((q, 0, q, b.height) if axis == 0 else (0, q, b.width, q), fill=(230, 230, 0) if v % 100 == 0 else (120, 120, 70))
            d.text((q + 2, 0) if axis == 0 else (0, q), str(v), fill=(255, 255, 255))
    return b


def check(path, cols, count):
    """prints problems that would show up in Unity; returns True when there are none"""
    s = np.array(Image.open(path).convert('RGBA')); H, W = s.shape[:2]; bad = []
    if W != CW * cols or H % CH: bad.append(f'size {W}x{H} is not {cols} columns of {CW}x{CH}')
    if max(W, H) > 4096: bad.append('larger than 4096, Unity would shrink it: use more rows or fewer columns')
    if set(np.unique(s[..., 3])) - {0, 255}: bad.append('half-transparent pixels')
    for i in range(H // CH * cols):
        c = s[i // cols * CH:(i // cols + 1) * CH, i % cols * CW:(i % cols + 1) * CW, 3] > 0
        if i >= count:
            if c.any(): bad.append(f'spare cell {i + 1} is not empty')
            continue
        if not c.any(): bad.append(f'frame {i + 1} is empty'); continue
        ys, xs = np.where(c); print(f'frame {i + 1}: x {xs.min()}-{xs.max()}  y {ys.min()}-{ys.max()}')
        if c[0].any() or c[:, 0].any() or c[:, -1].any(): bad.append(f'frame {i + 1} is cut off at the cell edge')
    print('OK' if not bad else 'PROBLEMS: ' + '; '.join(bad))
    return not bad


def main(a):
    if a[:1] == ['overview']:
        contact([frame(k, n + 1) for k, v in animations().items() if (KIT / v['sheetPath']).exists() for n in range(v['frames'])], a[1], cols=10, scale=.22)
        n = 1
        for k, v in animations().items():
            if (KIT / v['sheetPath']).exists(): print(f"{n}-{n + v['frames'] - 1}: {k}"); n += v['frames']
    elif a[:1] == ['zoom']:
        zoom(frame(a[1], int(a[2])), tuple(map(int, a[3:7]))).save(a[7])
    elif a[:1] == ['compare']:
        cols, m = int(a[8]), int(a[9]) - 1; new = Image.open(a[7]).convert('RGBA').crop((m % cols * CW, m // cols * CH, (m % cols + 1) * CW, (m // cols + 1) * CH))
        l, r = zoom(frame(a[1], int(a[2])), tuple(map(int, a[3:7])), step=0), zoom(new, tuple(map(int, a[10:14])), step=0)
        o = Image.new('RGB', (l.width + r.width + 20, max(l.height, r.height))); o.paste(l, (0, 0)); o.paste(r, (l.width + 20, 0)); o.save(a[14])
    elif a[:1] == ['check']:
        sys.exit(0 if check(a[1], int(a[2]), int(a[3])) else 1)
    else:
        print(__doc__)


if __name__ == '__main__':
    main(sys.argv[1:])
