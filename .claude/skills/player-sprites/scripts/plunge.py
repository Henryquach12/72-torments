"""Worked example: the approved sword-plunge sheets, built only from existing frames.

    python plunge.py OUT_DIR        writes the start / fall / land sheets, a preview GIF and contact.png

Read it before building a new pose: upper() and fall_at() show how one uncut upper body gets a new sword angle.
"""
import math, sys
from concurrent.futures import ProcessPoolExecutor
from pathlib import Path
import numpy as np
from PIL import Image
from spritekit import *

X = 709                             # sword axis inside the cell; the same in every frame from the drop to the pull-out
SX, TIP = 432, 977 + 111            # sword axis and sword tip in the coordinates of pickup_corpse 5
_sword = None


# ---------- pieces ----------
def sword():
    """vertical sword, tip down, both fists on the grip. Axis x=475, fists y=505, guard y=570, tip y=977"""
    global _sword
    if _sword is None:
        p = frame('pickup_corpse', 1); yy, xx = np.mgrid[0:WORK[1], 0:WORK[0]]
        hilt = cut(p, [(440, 366), (515, 366), (515, 470), (505, 545), (455, 545), (455, 508), (452, 500), (452, 458), (440, 450)])
        right = np.array(move(cut(p, [(476, 545), (505, 545), (565, 540), (572, 592), (527, 596), (527, 700), (476, 700)]), 0, 0))
        left = cut(p, [(441, 547), (476, 543), (476, 700), (441, 700)])
        guard = right.copy(); guard[:, :514] = 0; guard[596:] = 0; mirrored = np.zeros_like(guard)      # the body hides the left arm of the guard
        src = 477 * 2 - np.arange(WORK[0]); ok = (src >= 0) & (src < WORK[0]); mirrored[:, ok] = guard[:, src[ok]]
        # lower blade and tip come from the raised sword of pickup_corpse 5, turned upright and flipped
        blade = cut(frame('pickup_corpse', 5), [(440, 565), (500, 300), (540, 230), (600, 180), (625, 185), (620, 280), (560, 480), (520, 600)])
        up = np.array(place(blade, (463, 565), (473, 570), rot=-math.degrees(math.atan2(607 - 463, 565 - 190))))[::-1].copy()
        low = blank(); low.paste(Image.fromarray(up).crop((0, WORK[1] - 571, WORK[0], WORK[1])), (0, 570))
        low = np.array(pixelate(move(low, 4, 0))); seam = np.where(xx < 486, 694, 694 - (xx - 486) * 1.05)      # the seam follows a red vein
        low[yy < seam] = 0; right[yy >= seam + 2] = 0
        a = np.array(over(blank(), Image.fromarray(low), move(left, 0, 0), Image.fromarray(right), Image.fromarray(mirrored), move(hilt, 0, 0)))
        gap = a[..., 3] == 0; gap[:556] = False; gap[592:] = False; gap[:, :439] = False; gap[:, 444:] = False
        a[gap] = BLACK; a[596:700, 437:442] = BLACK
        _sword = Image.fromarray(a)
    return _sword.copy()


def cloak(): return cut(frame('combo_2_attack', 7), [(560, 480), (600, 500), (640, 530), (600, 560), (560, 572), (520, 600), (530, 640), (500, 700), (470, 730), (330, 750), (330, 600), (380, 540), (500, 545)])
def cloak_outer(): return cut(frame('combo_2_attack', 7), [(560, 480), (600, 500), (640, 530), (600, 556), (545, 575), (500, 602), (440, 628), (395, 655), (365, 720), (330, 750), (330, 600), (380, 540), (500, 545)])
def leg_front(): return tint(cut(frame('double_jump', 2), [(470, 600), (500, 604), (560, 625), (585, 650), (585, 680), (625, 705), (625, 735), (585, 755), (560, 745), (548, 690), (530, 668), (470, 662)]))
def leg_back(): return tint(cut(frame('double_jump', 2), [(440, 640), (490, 650), (492, 750), (500, 785), (525, 785), (526, 812), (490, 828), (470, 822), (468, 775), (440, 740)]))
def robe_flap(): return tint(cut(frame('hit', 2), [(450, 590), (520, 600), (670, 680), (670, 725), (600, 735), (480, 790), (440, 760), (440, 640)]))
def hood(): return cut(frame('combo_2_attack', 5), [(540, 385), (700, 385), (700, 520), (668, 532), (640, 546), (604, 536), (560, 516), (548, 505)])


# ---------- falling: the whole upper body of pickup_corpse 5 in one piece ----------
def upper():
    p = frame('pickup_corpse', 5)
    body = edge(cut(p, [(280, 360), (440, 360), (440, 500), (424, 520), (424, 536), (440, 560), (440, 640), (440, 760), (384, 776), (376, 764), (372, 788), (364, 772), (352, 796), (340, 770), (332, 784), (324, 764), (312, 780),
                        (304, 762), (292, 772), (294, 740), (296, 700), (300, 660), (304, 624), (300, 612), (292, 628), (288, 612), (276, 606), (268, 620), (262, 612), (268, 560), (280, 520), (296, 500)], grid=True,
                    minus=[[(380, 520), (404, 522), (406, 534), (424, 534), (440, 548), (440, 574), (424, 572), (400, 562), (380, 558)], [(388, 652), (440, 652), (440, 800), (388, 800)]]))
    chest = move(cut(frame('combo_2_attack', 5), [(618, 530), (684, 530), (684, 610), (618, 610)]), -252, -22)     # what the old guard covered
    a = np.array(over(blank(), patch([(376, 640), (440, 640), (440, 760), (376, 760)], BLACK), chest, move(body, 0, 0)))
    a[632:674, 344:380] = a[684:726, 344:380].copy()                                                             # the vial moves to the hip
    return tint(Image.fromarray(a))


def near_hand(): return tint(cut(frame('pickup_corpse', 5), [(376, 612), (386, 602), (398, 604), (414, 616), (440, 616), (450, 622), (453, 634), (449, 648), (440, 657), (422, 655), (404, 642), (376, 640)]))


def sword_without_lower_fist():
    a = np.array(sword()); grip = a[424:458].copy()
    for y in range(504, 548, 34): h = min(34, 548 - y); a[y:y + h, 448:502] = grip[:h, 448:502]
    return Image.fromarray(a)


def fall_body(cloak_in, cloak_out, flap_r, flap_l, back, front, flap_size=.72):       # all but the last are angles
    b = over(blank(), tint(place(cloak(), (575, 520), (342, 530), rot=cloak_in, sx=.93, sy=.95, px=G)), tint(place(cloak_outer(), (600, 515), (324, 552), rot=cloak_out, sx=.95, px=G)),
             place(robe_flap(), (450, 620), (408, 700), rot=flap_r, sx=flap_size, sy=flap_size, px=G), place(robe_flap(), (450, 620), (334, 700), rot=flap_l, sx=-flap_size * .95, sy=flap_size, px=G),
             place(leg_front(), (490, 620), (428, 708), rot=front, px=G), place(leg_back(), (462, 650), (330, 722), rot=back, px=G), upper())
    vial = cut(frame('pickup_corpse', 5), [(344, 632), (378, 632), (378, 676), (344, 676)], minus=[[(340, 620), (352, 620), (352, 640), (340, 640)], [(370, 620), (382, 620), (382, 640), (370, 640)]])
    return over(clean(b), move(vial, -32, 44))


def fall_at(tip, *pose, **k):
    """body, and sword with the near hand on top of it, with the sword tip at y=tip"""
    dx, dy = X - SX, tip - TIP
    return move(fall_body(*pose, **k), dx, dy), over(move(sword_without_lower_fist(), X - 475, tip - 976), move(near_hand(), dx, dy + 1))


# ---------- other poses ----------
def windup():
    up = cut(frame('pickup_corpse', 2), [(236, 372), (300, 372), (352, 372), (384, 410), (402, 440), (402, 470), (420, 455), (418, 410), (414, 360), (398, 345), (405, 322), (450, 322), (452, 360), (460, 410), (466, 440), (468, 498), (440, 506),
                                         (425, 520), (408, 560), (420, 620), (440, 700), (452, 790), (440, 800), (400, 800), (366, 812), (330, 790), (300, 795), (262, 832), (214, 800), (240, 700), (272, 560), (270, 520), (236, 460)])
    s = np.array(sword()); s[:546] = 0
    b = over(blank(), place(leg_back(), (462, 650), (388, 742), rot=-4, px=G), place(leg_back(), (462, 650), (318, 745), rot=18, px=G),
             patch([(438, 486), (470, 486), (476, 524), (444, 524)], (0x2c, 0x0e, 0x16, 255)), move(up, 0, 0))
    return move(clean(b), 256, 0), place(Image.fromarray(s), (475, 570), (457 + 256, 528), rot=-9)


def crouch(cloak_angle, size):
    c = frame('double_jump', 1); x0, y0, x1, y1 = belt = (440, 655, 560, 745)
    body = remove_sword(cut(c, [(460, 500), (480, 476), (560, 476), (600, 510), (602, 590), (572, 620), (576, 650), (560, 672), (580, 712), (615, 760), (605, 800), (606, 840), (585, 810), (552, 806), (556, 862), (500, 878), (465, 870), (465, 810),
                                (445, 835), (415, 800), (416, 865), (362, 820), (362, 740), (372, 700), (385, 660), (398, 650), (420, 610), (470, 590)]), [belt])
    a, t = np.array(body), np.array(tint(body)); colourful = np.ptp(a[y0:y1, x0:x1, :3].astype(int), axis=-1) >= 22
    t[y0:y1, x0:x1] = np.where(colourful[..., None], a[y0:y1, x0:x1], t[y0:y1, x0:x1])
    yy, xx = np.mgrid[0:t.shape[0], 0:t.shape[1]]
    t[(t[..., 3] > 0) & (xx < np.interp(yy, [560, 700, 800, 870], [470, 384, 374, 372])) & ((t[..., :3] * LUM).sum(-1) > 40)] = BLACK       # violet fringe of the old sword
    b = over(blank(), place(cloak(), (575, 520), (470, 650), rot=cloak_angle, sx=size, sy=size, px=G), patch([(500, 610), (590, 600), (600, 690), (520, 700)]), edge(Image.fromarray(t)),
             move(hood(), -95, 80), cut(c, [(456, 700), (492, 700), (492, 738), (456, 738)]),
             patch([(404, 664), (412, 646), (456, 650), (458, 700), (452, 744), (404, 744)]))                     # hides the arm that hangs down in the jump
    arm = cut(frame('pickup_corpse', 1), [(330, 506), (410, 520), (420, 508), (462, 505), (462, 548), (420, 562), (330, 570), (318, 560)])
    return tint(over(move(clean(b), 88, 0), move(arm, X - 475, 95))), move(sword(), X - 475, 95)


def stand():
    up = cut(frame('pickup_corpse', 1), [(280, 350), (440, 350), (440, 470), (400, 500), (420, 508), (458, 505), (458, 548), (428, 562), (428, 800), (230, 830), (230, 740)], minus=[[(384, 560), (428, 556), (428, 597), (400, 597), (384, 585)]])
    legs = cut(frame('pickup_corpse', 5), [(290, 790), (450, 790), (450, 884), (290, 884)])
    b = over(blank(), patch([(384, 556), (430, 556), (430, 598), (384, 598)], (0x16, 0x0f, 0x1b, 255)), move(legs, 0, 0), move(up, 0, 0))
    return move(clean(b), 234, 0), move(sword(), X - 475, 0)


# ---------- effects ----------
def wake(seed, k):
    """red crescents with a white edge around the falling blade, like the slash arcs"""
    f = FX(seed); yy, xx = np.mgrid[0:CH // G, 0:CW // G]; a = np.zeros((CH // G, CW // G, 4), np.uint8); x = (xx + .5) * G - X; h = GROUND - (yy + .5) * G
    for side, top, wid in ((1, [430, 380][k], [112, 122][k]), (-1, [380, 430][k], [120, 110][k])):
        u = np.clip(h / top, 0, 1); inside = (h >= 0) & (h < top); thick = 34 * np.sin(np.clip(u, .02, 1) * math.pi) ** .75 * inside
        d = x * side - 14 - wid * np.sin(np.clip(u * 1.25, 0, 1) * math.pi / 2) ** .8; on = (np.abs(d) < thick / 2) & inside; tear = ((yy * 7 + xx * 3 + seed * 5) % 23 < 2) & (u > .55)
        a[on & ~tear] = RED; a[on & (d < -thick * .18) & ~tear] = DARKRED; a[on & (d > thick * .24) & (u < .8)] = WHITE
    lines = FX(seed)
    for _ in range(7):
        xo = lines.r.choice((-1, 1)) * lines.r.randint(125, 235); y0 = lines.r.randint(60, 520); lines.speedline(X + xo, y0, y0 + lines.r.randint(70, 190), lines.r.choice((WHITE, WHITE, PURPLE, RED)))
    f.im = Image.fromarray(a)
    return over(f.layer(), lines.layer())


def burst(k):
    """0 = hit, 1 = spreading, 2 = fading. Returns the layer behind the body and the one in front"""
    b, f = FX(11 + k), FX(31 + k)
    if k == 0:
        for i in range(15):
            a = 12 + 156 * i / 14 + b.r.uniform(-5, 5); up = math.sin(math.radians(a)); n = b.r.uniform(.75, 1.1)
            b.spike(X, GROUND - 4, a, (300 - 90 * up) * n, 20, DARKRED); b.spike(X, GROUND - 4, a + 3, (240 - 70 * up) * n, 15, RED)
        for i in range(9): a = 20 + 140 * i / 8 + f.r.uniform(-6, 6); f.spike(X, GROUND, a, f.r.uniform(80, 150), 11, WHITE)
        f.spike(X, GROUND - 3, 0, 300, 7, WHITE); f.spike(X, GROUND - 3, 180, 300, 7, WHITE); f.d.ellipse(((X - 60) // G, (GROUND - 22) // G, (X + 60) // G, (GROUND + 8) // G), fill=WHITE)
        b.debris(26, X, GROUND - 10, 310, 260, (RED, DARKRED, BLACK, WHITE))
    if k == 1:
        for s in (1, -1):
            for r, h, c in ((290, 124, DARKRED), (277, 100, RED), (264, 60, WHITE)):
                b.poly([(X + s * (r - 150), GROUND), (X + s * (r - 60), GROUND - h * .35), (X + s * (r - 10), GROUND - h), (X + s * (r - 18), GROUND - h * .45), (X + s * (r + 8), GROUND - h * .3), (X + s * r, GROUND)], c)
            for i in range(4): f.spike(X + s * f.r.randint(60, 190), GROUND, 90 - s * f.r.randint(10, 40), f.r.randint(24, 60), 7, f.r.choice((RED, DARKRED, WHITE)))
        b.debris(34, X, GROUND - 30, 295, 230, (RED, DARKRED, BLACK, PURPLE, WHITE))
    if k == 2:
        b.debris(20, X, GROUND - 20, 310, 130, (RED, DARKRED, BLACK, PURPLE))
        for q in (-70, 70, -150, 160): f.spike(X + q, GROUND, 90 + q * .2, 18, 6, DARKRED)
    return b.layer(), f.layer()


def rubble(n=9, w=70):
    f = FX(5)
    for i in range(n):
        x = X - w + 2 * w * i / (n - 1) + f.r.uniform(-6, 6); h = f.r.uniform(10, 26) * (1 - .45 * abs(x - X) / w); q = f.r.uniform(8, 14)
        f.poly([(x - q, GROUND - 1), (x - q * .4, GROUND - h), (x + q * .5, GROUND - h * .8), (x + q, GROUND - 1)], BLACK); f.d.point(((x - q * .3) // G, (GROUND - h + 3) // G), fill=PURPLE)
    return f.layer()


def bury(s):
    a = np.array(s); a[GROUND - 6:] = 0; return Image.fromarray(a)          # the part of the blade under the ground


# ---------- frames ----------
def start_1(): b, s = windup(); return over(blank(), move(b, 0, -70), move(s, 0, -70))


def start_2():
    f = FX(3)
    for x, y, c in ((-170, 420, PURPLE), (150, 330, WHITE), (-120, 640, RED), (190, 560, PURPLE)): f.speedline(X + x, y, y + 90, c)
    return over(blank(), f.layer(), *fall_at(876, 62, 40, -12, 16, 20, -4, flap_size=.62))


def fall(k): return over(blank(), wake(4 + k, k), *fall_at(GROUND, *((100, 74, -46, 48, 28, -4), (106, 80, -52, 42, 32, -8))[k]))
def hit(): (b, s), (back, front) = fall_at(1000, 96, 70, -58, 60, 34, -14), burst(0); return over(blank(), back, b, bury(s), rubble(), front)
def landed(k): (b, s), (back, front) = crouch(*((66, .95), (20, .8))[k]), burst(1 + k); return over(blank(), back, b, bury(s), rubble(), front)
def pull(): b, s = stand(); return over(blank(), b, bury(s), rubble())


def raised():
    q = move(cut(frame('pickup_corpse', 5), [(230, 170), (640, 170), (640, 625), (504, 604), (470, 620), (470, 884), (230, 884)]), 234, 0)
    return tint(q, keep=[(672, 170, 900, 525), (617, 522, 900, 592), (612, 655, 668, 735)])


def sheathe(n): return move(frame('combo_2_attack', n), 0, 0)


JOBS = [('start', start_1, ()), ('start', start_2, ()), ('fall', fall, (0,)), ('fall', fall, (1,)), ('land', hit, ()), ('land', landed, (0,)), ('land', landed, (1,)),
        ('land', pull, ()), ('land', raised, ()), ('land', sheathe, (9,)), ('land', sheathe, (10,))]


def build(j): return np.array(JOBS[j][1](*JOBS[j][2]).crop((0, 0, CW, CH)))


def main(out):
    out.mkdir(parents=True, exist_ok=True); F = {}
    with ProcessPoolExecutor(4) as pool:
        for (name, _, _), a in zip(JOBS, pool.map(build, range(len(JOBS)))): F.setdefault(name, []).append(Image.fromarray(a))
    for name, cols in (('start', 2), ('fall', 2), ('land', 4)): sheet(F[name], cols).save(out / f'player_sword_plunge_{name}_sheet.png')
    contact(sum(F.values(), []), out / 'contact.png')
    # preview with the game's gravity (30 units per second squared), from the last air slash to the end
    top = 2.6; steps = [(f, top) for f in [frame('combo_2_attack', n) for n in (2, 3, 4, 5)] + F['start'] for _ in (0, 1)]; y, v, n = top, 0., 0
    while y > 0:
        v -= 30 / 24; y = max(0, y + v / 24)
        if y > 0: steps.append((F['fall'][n // 2 % 2], y))
        n += 1
    gif(steps + [(f, 0) for f in F['land'] for _ in (0, 1)] + [(F['land'][-1], 0)] * 12, out / 'player_sword_plunge_preview.gif', top)


if __name__ == '__main__':
    if len(sys.argv) != 2: sys.exit(__doc__)
    main(Path(sys.argv[1]))
