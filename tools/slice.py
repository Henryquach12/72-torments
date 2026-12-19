#!/usr/bin/env python3
"""Cắt khung từ ảnh gốc trong tham-khao/ theo manifest JSON. KHÔNG vẽ lại, KHÔNG sửa ảnh gốc.

Việc duy nhất script làm với pixel:
  1. Cắt hình chữ nhật (rect) từ ảnh gốc.
  2. Tạo kênh alpha: nền (loang từ mép ô vào, màu gần nền) thành trong suốt, còn lại giữ alpha 255.
  3. Xóa các đốm lẻ nhỏ hơn min_speck px (chỉ đặt alpha = 0, không đổi màu).
Sau khi cắt, script kiểm tra lại: mọi pixel có alpha > 0 phải trùng màu RGB với ảnh gốc.

Cách dùng: python3 tools/slice.py tools/manifests/main.json [--preview]
Ra: <out_dir>/<clip>_<i>.png và <out_dir>/<entity>.frames.json (pivot chuẩn hóa cho Unity, clip, thời lượng).
"""
import hashlib
import json
import os
import sys
from collections import deque

from PIL import Image

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))


def sha256(path):
    h = hashlib.sha256()
    with open(path, "rb") as f:
        for chunk in iter(lambda: f.read(1 << 20), b""):
            h.update(chunk)
    return h.hexdigest()


def cdist(a, b):
    return max(abs(a[0] - b[0]), abs(a[1] - b[1]), abs(a[2] - b[2]))


def build_mask(cell, bg_cfg):
    """Trả về list bool: True = giữ (nhân vật), False = nền."""
    w, h = cell.size
    px = cell.load()
    tol_n = bg_cfg.get("neighbor_tol", 10)      # chênh lệch tối đa giữa 2 pixel nền kề nhau
    tol_g = bg_cfg.get("global_tol", 40)        # chênh lệch tối đa so với màu nền trung bình ở mép
    # Màu nền tham chiếu: trung bình các pixel mép ô.
    border = [px[x, 0] for x in range(w)] + [px[x, h - 1] for x in range(w)] + \
             [px[0, y] for y in range(h)] + [px[w - 1, y] for y in range(h)]
    ref = tuple(sorted(c[i] for c in border)[len(border) // 2] for i in range(3))  # trung vị mép
    if bg_cfg.get("ref"):   # màu nền chỉ định (khi mép ô lẫn nền ngoài khung / hình chạm mép)
        ref = tuple(bg_cfg["ref"])
    extra = [tuple(c) for c in bg_cfg.get("extra_bg", [])]  # màu nền phụ (vd bóng đổ)

    # Mô hình nền: nội suy màu mép trái/phải (theo hàng) và mép trên/dưới (theo cột), đã làm mượt.
    # Dùng cho nền gradient/vignette, nơi một màu tham chiếu chung không đủ chính xác.
    model = None
    if bg_cfg.get("mode") == "model":
        k = bg_cfg.get("smooth", 9)

        def smooth(seq):
            out = []
            for i in range(len(seq)):
                win = seq[max(0, i - k):i + k + 1]
                # trung vị từng kênh: bỏ qua bóng đổ, chi tiết nhân vật chạm mép
                out.append(tuple(sorted(c[j] for c in win)[len(win) // 2] for j in range(3)))
            return out
        left = smooth([px[0, y] for y in range(h)]); right = smooth([px[w - 1, y] for y in range(h)])
        top = smooth([px[x, 0] for x in range(w)]); bot = smooth([px[x, h - 1] for x in range(w)])

        def model(x, y):
            u, v = x / (w - 1), y / (h - 1)
            hz = [left[y][j] * (1 - u) + right[y][j] * u for j in range(3)]
            vt = [top[x][j] * (1 - v) + bot[x][j] * v for j in range(3)]
            return [(hz[j] + vt[j]) / 2 for j in range(3)]

    # gray_bg: nền lưới (ô vuông + đường kẻ xám). Pixel xám ít bão hòa có độ sáng trong khoảng [lo, hi] coi là
    # nền; viền đen của nhân vật (tối hơn lo) chặn đường loang nên thân bên trong không bị ăn. Chỉ đổi alpha.
    gray = bg_cfg.get("gray_bg")

    def is_bgish(c, x=None, y=None):
        if gray:
            L = (c[0] * 299 + c[1] * 587 + c[2] * 114) // 1000
            if gray["lum"][0] <= L <= gray["lum"][1] and max(c) - min(c) <= gray.get("sat_max", 14):
                return True
        if model is not None and x is not None:
            if cdist(c, model(x, y)) <= bg_cfg.get("model_tol", 7):
                return True
            if "global_tol" in bg_cfg and cdist(c, ref) <= tol_g:   # nền phẳng: thêm phép so màu chung
                return True
        elif cdist(c, ref) <= tol_g:
            return True
        return any(cdist(c, e) <= bg_cfg.get("extra_tol", 14) for e in extra)

    bg = bytearray(w * h)
    q = deque()
    for x in range(w):
        for y in (0, h - 1):
            if is_bgish(px[x, y], x, y) and not bg[y * w + x]:
                bg[y * w + x] = 1; q.append((x, y))
    for y in range(h):
        for x in (0, w - 1):
            if is_bgish(px[x, y], x, y) and not bg[y * w + x]:
                bg[y * w + x] = 1; q.append((x, y))
    while q:
        x, y = q.popleft()
        c = px[x, y]
        for nx, ny in ((x + 1, y), (x - 1, y), (x, y + 1), (x, y - 1)):
            if 0 <= nx < w and 0 <= ny < h and not bg[ny * w + nx]:
                n = px[nx, ny]
                if cdist(n, c) <= tol_n and is_bgish(n, nx, ny):
                    bg[ny * w + nx] = 1; q.append((nx, ny))
    # Mảng nền bị kẹt kín (giữa cánh và thân): vùng liền gồm pixel rất gần màu nền, đủ lớn thì coi là nền.
    # bg_pockets: túi nền kẹt kín trong một vùng chỉ định (tọa độ ô, do main đổi từ tọa độ ảnh gốc):
    # cụm liền gồm pixel cách mô hình nền <= tol, đủ min_px thì coi là nền. Chỉ áp trong vùng, nên không chạm
    # cánh hay chi tiết sẫm ở chỗ khác.
    for lx0, ly0, lx1, ly1, ptol, pmin in bg_cfg.get("_pockets_local", []):
        if model is None:
            break
        lx0, ly0, lx1, ly1 = max(0, lx0), max(0, ly0), min(w, lx1), min(h, ly1)
        inr = lambda xx, yy: lx0 <= xx < lx1 and ly0 <= yy < ly1
        seen = set()
        for yy in range(ly0, ly1):
            for xx in range(lx0, lx1):
                if (xx, yy) in seen or bg[yy * w + xx] or cdist(px[xx, yy], model(xx, yy)) > ptol:
                    continue
                comp = [(xx, yy)]; seen.add((xx, yy)); i = 0
                while i < len(comp):
                    x0_, y0_ = comp[i]; i += 1
                    for nx, ny in ((x0_ + 1, y0_), (x0_ - 1, y0_), (x0_, y0_ + 1), (x0_, y0_ - 1)):
                        if inr(nx, ny) and (nx, ny) not in seen and not bg[ny * w + nx] \
                                and cdist(px[nx, ny], model(nx, ny)) <= ptol:
                            seen.add((nx, ny)); comp.append((nx, ny))
                if len(comp) >= pmin:
                    for x0_, y0_ in comp:
                        bg[y0_ * w + x0_] = 1
    hole_min = bg_cfg.get("hole_min", 0)
    if hole_min and model is not None:
        tight = bg_cfg.get("hole_tol", 4)
        cand = bytearray(w * h)
        for yy in range(h):
            for xx in range(w):
                i = yy * w + xx
                # hole_ref_tol: thêm phép so với màu nền trung vị ở mép (khi hình chạm mép làm lệch mô hình nền)
                if not bg[i] and (cdist(px[xx, yy], model(xx, yy)) <= tight or
                                  cdist(px[xx, yy], ref) <= bg_cfg.get("hole_ref_tol", -1)):
                    cand[i] = 1
        seen = bytearray(w * h)
        for start in range(w * h):
            if not cand[start] or seen[start]:
                continue
            comp = [start]; seen[start] = 1; i = 0
            while i < len(comp):
                p0 = comp[i]; i += 1
                x0, y0 = p0 % w, p0 // w
                for nx, ny in ((x0 + 1, y0), (x0 - 1, y0), (x0, y0 + 1), (x0, y0 - 1)):
                    if 0 <= nx < w and 0 <= ny < h:
                        n = ny * w + nx
                        if cand[n] and not seen[n]:
                            seen[n] = 1; comp.append(n)
            if len(comp) >= hole_min:
                for p0 in comp:
                    bg[p0] = 1
    return bg, ref


def remove_specks(bg, w, h, min_speck, flat_max=0):
    """Đốm giữ lại nhỏ hơn min_speck pixel thì chuyển thành nền."""
    seen = bytearray(w * h)
    for start in range(w * h):
        if bg[start] or seen[start]:
            continue
        comp = [start]; seen[start] = 1; i = 0
        while i < len(comp):
            p = comp[i]; i += 1
            x, y = p % w, p // w
            for nx, ny in ((x + 1, y), (x - 1, y), (x, y + 1), (x, y - 1)):
                if 0 <= nx < w and 0 <= ny < h:
                    n = ny * w + nx
                    if not bg[n] and not seen[n]:
                        seen[n] = 1; comp.append(n)
        ys = [p // w for p in comp]
        flat_bottom = flat_max and (max(ys) - min(ys) + 1) <= flat_max and min(ys) > h * 0.8
        if len(comp) < min_speck or flat_bottom:
            for p in comp:
                bg[p] = 1



def remove_halo_glow(cell, bg, w, h, cfg):
    """Vầng sáng quanh hào quang pha màu nền: trong elip quanh vòng sáng, pixel tối/xám (không phải vòng,
    tóc, da) chuyển thành trong suốt. Chỉ đổi alpha."""
    px = cell.load()
    lum = lambda c: (c[0] * 299 + c[1] * 587 + c[2] * 114) // 1000
    if cfg.get("_ring_local"):   # vòng chỉ định sẵn trong manifest (khi dò tự động bắt nhầm hoặc không thấy)
        rx0, ry0, rx1, ry1 = cfg["_ring_local"]
        return _halo_ellipse(px, bg, w, h, cfg, (rx0, rx1, ry0, ry1), lum)
    bright = [(x, y) for y in range(int(h * cfg.get("search_from", 0)), int(h * cfg.get("search_top", 0.45)))
              for x in range(w)
              if not bg[y * w + x] and min(px[x, y]) >= cfg.get("ring_min_channel", 200)]
    if not bright:
        return 0
    # Gom cụm sáng (lân cận 8, nối qua khe 2 px); vòng hào quang là cụm dẹt ngang, rộng 25..2*ring_max_width.
    bset = set(bright); seen = set(); best = None
    for b in bright:
        if b in seen:
            continue
        comp = [b]; seen.add(b); i = 0
        while i < len(comp):
            x, y = comp[i]; i += 1
            for dx in range(-2, 3):
                for dy in range(-2, 3):
                    n = (x + dx, y + dy)
                    if n in bset and n not in seen:
                        seen.add(n); comp.append(n)
        cx0 = min(x for x, _ in comp); cx1 = max(x for x, _ in comp)
        cy0 = min(y for _, y in comp); cy1 = max(y for _, y in comp)
        cw, ch = cx1 - cx0 + 1, cy1 - cy0 + 1
        if 25 <= cw <= 2 * cfg.get("ring_max_width", 70) and cw >= 2.5 * ch:
            if best is None or cy0 < best[2]:
                best = (cx0, cx1, cy0, cy1)
    if best is None:
        return 0
    return _halo_ellipse(px, bg, w, h, cfg, best, lum)


def _halo_ellipse(px, bg, w, h, cfg, best, lum):
    x0, x1, y0, y1 = best
    pad = cfg.get("pad", 14)
    cx, cy = (x0 + x1) / 2, (y0 + y1) / 2
    rx, ry = (x1 - x0) / 2 + pad, (y1 - y0) / 2 + pad
    removed = 0
    for y in range(max(0, int(cy - ry)), min(h, int(cy + ry) + 1)):
        for x in range(max(0, int(cx - rx)), min(w, int(cx + rx) + 1)):
            if ((x - cx) / rx) ** 2 + ((y - cy) / ry) ** 2 > 1 or bg[y * w + x]:
                continue
            c = px[x, y]
            L = lum(c); sat = max(c) - min(c)
            if L >= cfg.get("keep_lum_ge", 150) or sat > cfg.get("keep_sat_gt", 40):
                continue
            if L < cfg.get("keep_dark_lt", 40) and y > y1 + cfg.get("below_ring_px", 4):
                continue
            bg[y * w + x] = 1; removed += 1
    return removed

def remove_dark_specks(cell, bg, w, h, cfg):
    """Sau bước halo_glow có thể còn mẩu vầng sáng sẫm tách rời. Cụm giữ (lân cận 4) nhỏ hơn cfg['px'] và
    có độ sáng trung bình < cfg['max_lum'] thì thành trong suốt. Mẩu sáng (vòng hào quang, tia lấp lánh) giữ nguyên."""
    px = cell.load()
    seen = bytearray(w * h)
    for start in range(w * h):
        if bg[start] or seen[start]:
            continue
        comp = [start]; seen[start] = 1; i = 0
        while i < len(comp) and len(comp) <= cfg.get("px", 12):
            p = comp[i]; i += 1
            x, y = p % w, p // w
            for nx, ny in ((x + 1, y), (x - 1, y), (x, y + 1), (x, y - 1)):
                if 0 <= nx < w and 0 <= ny < h:
                    n = ny * w + nx
                    if not bg[n] and not seen[n]:
                        seen[n] = 1; comp.append(n)
        if len(comp) > cfg.get("px", 12):
            # cụm lớn: đánh dấu hết để khỏi duyệt lại
            while i < len(comp):
                p = comp[i]; i += 1
                x, y = p % w, p // w
                for nx, ny in ((x + 1, y), (x - 1, y), (x, y + 1), (x, y - 1)):
                    if 0 <= nx < w and 0 <= ny < h:
                        n = ny * w + nx
                        if not bg[n] and not seen[n]:
                            seen[n] = 1; comp.append(n)
            continue
        lum = sum((lambda c: (c[0] * 299 + c[1] * 587 + c[2] * 114) // 1000)(px[p % w, p // w]) for p in comp) / len(comp)
        if lum < cfg.get("max_lum", 90):
            for p in comp:
                bg[p] = 1


def pivot_from_mask(bg, w, h, foot_band):
    """Pivot = giữa đường chân: hàng thấp nhất có pixel giữ, x = giữa các pixel trong dải foot_band px phía trên."""
    lowest = -1
    for y in range(h - 1, -1, -1):
        if any(not bg[y * w + x] for x in range(w)):
            lowest = y; break
    if lowest < 0:
        return w / 2, h
    xs = [x for y in range(max(0, lowest - foot_band), lowest + 1) for x in range(w) if not bg[y * w + x]]
    return (min(xs) + max(xs)) / 2, lowest + 1


def main():
    if len(sys.argv) < 2:
        print(__doc__); return 2
    man_path = sys.argv[1]
    preview = "--preview" in sys.argv
    with open(man_path, encoding="utf-8") as f:
        man = json.load(f)
    src = os.path.join(ROOT, man["source"])
    if not os.path.abspath(src).startswith(os.path.join(ROOT, "tham-khao")):
        raise SystemExit("source phải nằm trong tham-khao/")
    digest = sha256(src)
    if man.get("sha256") and man["sha256"] != digest:
        raise SystemExit(f"Ảnh gốc đã đổi (sha256 {digest}), kiểm tra lại manifest trước khi cắt.")
    out_dir = os.path.join(ROOT, man["out_dir"])
    if os.path.abspath(out_dir).startswith(os.path.join(ROOT, "tham-khao")):
        raise SystemExit("Không được ghi vào tham-khao/")
    os.makedirs(out_dir, exist_ok=True)

    img = Image.open(src).convert("RGB")
    bg_cfg = man.get("background", {})
    inset = man.get("inset", 0)
    frames_out, problems = {}, []

    # Danh sách khung: từ lưới (grid) hoặc từ khung lẻ (frames).
    frames = list(man.get("frames", []))
    g = man.get("grid")
    if g:
        for r, row in enumerate(g["rows"]):
            for c in range(len(g["x"]) - 1):
                if c in row.get("skip", []):
                    continue
                x0, x1 = g["x"][c] + inset, g["x"][c + 1] - inset
                y0, y1 = g["y"][r] + inset, g["y"][r + 1] - inset
                frames.append({"name": f"{row['name']}_{c + 1}", "rect": [x0, y0, x1 - x0, y1 - y0],
                               "row": row["name"], "note": row.get("notes", {}).get(str(c + 1), "")})

    row_pivots = {}
    for fr in frames:
        x, y, w, h = fr["rect"]
        cell = img.crop((x, y, x + w, y + h))
        # background trong từng khung (nếu có) ghi đè tham số nền chung của manifest.
        fcfg = {**bg_cfg, **fr.get("background", {})}
        if fr.get("bg_pockets"):
            fcfg["_pockets_local"] = [[a - x, b - y, c - x, d - y, t, m] for a, b, c, d, t, m in fr["bg_pockets"]]
        bg, ref = build_mask(cell, fcfg)
        # mask_color_out: trong vùng (tọa độ ảnh gốc) chỉ làm trong suốt pixel xám sáng (watermark), giữ nét vẽ khác.
        for mc in fr.get("mask_color_out", []):
            mx0, my0, mx1, my1 = mc["rect"]; lo = mc.get("lum_min", 95); sat_max = mc.get("sat_max", 18)
            cpx = cell.load()
            for yy in range(max(0, my0 - y), min(h, my1 - y)):
                for xx in range(max(0, mx0 - x), min(w, mx1 - x)):
                    c = cpx[xx, yy]
                    if (c[0] * 299 + c[1] * 587 + c[2] * 114) // 1000 >= lo and max(c) - min(c) <= sat_max:
                        bg[yy * w + xx] = 1
        # mask_out: vùng (tọa độ ảnh gốc) đặt trong suốt, dùng cho chữ nhãn in sát hình. Chỉ đổi alpha.
        for mx0, my0, mx1, my1 in fr.get("mask_out", []):
            for yy in range(max(0, my0 - y), min(h, my1 - y)):
                for xx in range(max(0, mx0 - x), min(w, mx1 - x)):
                    bg[yy * w + xx] = 1
        # line_out: đường kẻ lưới chạy xuyên qua VFX. Trong vùng (tọa độ ảnh gốc), pixel có độ sáng
        # < lum_keep thành trong suốt (đường kẻ, nền), pixel sáng hơn (mũi tên, tia sáng vẽ đè) giữ nguyên. Chỉ đổi alpha.
        cp0 = cell.load()
        # Tham số thứ 6 tùy chọn "brighter": chỉ bỏ pixel sáng hơn cả hai pixel cách 3 px ở hai bên đường kẻ
        # (đường kẻ ngang so trên/dưới, đường kẻ dọc so trái/phải), nên viền tối của vật vẽ đè lên đường kẻ được giữ.
        lumf = lambda c: (c[0] * 299 + c[1] * 587 + c[2] * 114) // 1000
        for lo in fr.get("line_out", []):
            mx0, my0, mx1, my1, lum_keep = lo[:5]
            brighter = len(lo) > 5 and lo[5] == "brighter"
            sat_lim = lo[6] if len(lo) > 6 else 32   # tham số thứ 7 tùy chọn: độ bão hòa tối đa của đường kẻ
            dn = lo[7] if len(lo) > 7 else 3         # tham số thứ 8 tùy chọn: khoảng cách pixel so sánh hai bên
            horiz = (mx1 - mx0) >= (my1 - my0)
            for yy in range(max(0, my0 - y), min(h, my1 - y)):
                for xx in range(max(0, mx0 - x), min(w, mx1 - x)):
                    c = cp0[xx, yy]
                    L = lumf(c)
                    if L >= lum_keep:
                        continue
                    if brighter:
                        if max(c) - min(c) > sat_lim:   # đường kẻ xám, ít bão hòa; chi tiết màu vẽ đè thì giữ
                            continue
                        sx, sy = x + xx, y + yy
                        if horiz:
                            n1, n2 = (sx, max(0, sy - dn)), (sx, min(img.height - 1, sy + dn))
                        else:
                            n1, n2 = (max(0, sx - dn), sy), (min(img.width - 1, sx + dn), sy)
                        if L <= max(lumf(img.getpixel(n1)), lumf(img.getpixel(n2))) + 6:
                            continue
                    bg[yy * w + xx] = 1
        # flat_max: bỏ mảng dẹt nằm sát đáy ô, tách rời thân (bóng đổ in sẵn khi nhân vật đang bay/nhảy)
        remove_specks(bg, w, h, man.get("min_speck", 30), man.get("drop_detached_shadow_px", 0))
        if man.get("halo_glow") and fr.get("halo_glow", {}) is not False:
            hcfg = {**man["halo_glow"], **(fr.get("halo_glow") or {})}
            if hcfg.get("ring"):   # [x0, y0, x1, y1] tọa độ ảnh gốc, bbox của vòng hào quang
                a, b, c, d = hcfg["ring"]
                hcfg["_ring_local"] = [a - x, b - y, c - x, d - y]
            remove_halo_glow(cell, bg, w, h, hcfg)
        if man.get("dark_speck_after_halo"):
            remove_dark_specks(cell, bg, w, h, man["dark_speck_after_halo"])
        out = Image.new("RGBA", (w, h))
        cp, op = cell.load(), out.load()
        kept = 0
        for yy in range(h):
            for xx in range(w):
                r_, g_, b_ = cp[xx, yy]
                keep = not bg[yy * w + xx]
                op[xx, yy] = (r_, g_, b_, 255 if keep else 0)
                kept += keep
        # Kiểm tra độ trung thực: pixel giữ lại phải trùng ảnh gốc.
        sp, chk = img.load(), out.load()
        for yy in range(h):
            for xx in range(w):
                a = chk[xx, yy]
                if a[3] and a[:3] != sp[x + xx, y + yy]:
                    raise SystemExit(f"Lỗi trung thực ở {fr['name']} ({xx},{yy})")
        ratio = kept / (w * h)
        if ratio < 0.03 or ratio > 0.85:
            problems.append(f"{fr['name']}: tỉ lệ pixel giữ {ratio:.0%} bất thường, kiểm tra tham số nền")
        px_, py_ = pivot_from_mask(bg, w, h, man.get("foot_band", 6))
        if fr.get("pivotPx"):
            px_, py_ = fr["pivotPx"]
        row_pivots.setdefault(fr.get("row", fr["name"]), []).append((px_, py_))
        fname = fr["name"] + ".png"
        out.save(os.path.join(out_dir, fname))
        frames_out[fr["name"]] = {"file": fname, "rect": fr["rect"], "size": [w, h], "pivotPx": [round(px_, 1), round(py_, 1)],
                                  "flipX": fr.get("flipX", False), "keptRatio": round(ratio, 3), "note": fr.get("note", "")}

    # Pivot chung cho mỗi hàng (trung vị) để khung trong một clip không bị rung.
    if man.get("row_pivot", True):
        for name, info in frames_out.items():
            row = next((f.get("row") for f in frames if f["name"] == name), None)
            if row and row in row_pivots and not any(f.get("pivotPx") for f in frames if f["name"] == name):
                pts = sorted(row_pivots[row])
                xs = sorted(p[0] for p in pts); ys = sorted(p[1] for p in pts)
                info["pivotPx"] = [xs[len(xs) // 2], ys[len(ys) // 2]]
    for info in frames_out.values():
        w, h = info["size"]
        # Unity: pivot chuẩn hóa, gốc ở góc dưới trái.
        info["pivotPx"][1] += man.get("pivot_y_offset", 0)   # vd bóng đổ in sẵn: chân đứng giữa bóng
        info["pivot"] = [round(info["pivotPx"][0] / w, 4), round(1 - info["pivotPx"][1] / h, 4)]

    result = {"entity": man["entity"], "source": man["source"], "sha256": digest, "ppu": man.get("ppu", 100),
              "frames": frames_out, "clips": man.get("clips", []), "generatedBy": "tools/slice.py"}
    for clip in result["clips"]:
        for fn in clip["frames"]:
            if fn not in frames_out:
                problems.append(f"clip {clip['name']} trỏ tới khung không có: {fn}")
        if len(clip.get("durations", [])) not in (0, len(clip["frames"])):
            problems.append(f"clip {clip['name']}: số durations khác số khung")
    with open(os.path.join(out_dir, man["entity"] + ".frames.json"), "w", encoding="utf-8") as f:
        json.dump(result, f, ensure_ascii=False, indent=1)

    if preview:
        names = list(frames_out)
        cols = 6
        cw = max(frames_out[n]["size"][0] for n in names); ch = max(frames_out[n]["size"][1] for n in names)
        sheet = Image.new("RGBA", (cols * cw, ((len(names) + cols - 1) // cols) * ch), (255, 0, 255, 255))
        for i, n in enumerate(names):
            fr_img = Image.open(os.path.join(out_dir, frames_out[n]["file"]))
            ox, oy = (i % cols) * cw, (i // cols) * ch
            sheet.alpha_composite(fr_img, (ox, oy))
            pxp, pyp = frames_out[n]["pivotPx"]
            for d in range(-6, 7):
                for (a, b) in ((ox + int(pxp) + d, oy + int(pyp) - 1), (ox + int(pxp), oy + int(pyp) - 1 + d)):
                    if 0 <= a < sheet.width and 0 <= b < sheet.height:
                        sheet.putpixel((a, b), (0, 255, 0, 255))
        pv = os.path.join(man.get("preview_dir", "/tmp"), man["entity"] + "_preview.png")
        sheet.save(pv)
        print("preview:", pv)

    print(f"{man['entity']}: {len(frames_out)} khung, sha256 {digest[:12]}…")
    for p in problems:
        print("CẢNH BÁO:", p)
    return 0


if __name__ == "__main__":
    sys.exit(main())
