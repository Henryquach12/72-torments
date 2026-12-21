import json
import os
from collections import deque
from pathlib import Path
from PIL import Image

ROOT = Path(r"c:\Users\haoqu\project\Programming\72-torments")
ASSETS_DIR = ROOT / "assets"
OUT_DIR = ROOT / "unity_ready_assets"

# Consistent target standing height (px) so the character NEVER changes size between animations in Unity!
# With PixelsPerUnit = 256, a 512px standing character is cleanly 2.0 Unity units tall.
# Every animation shares ONE Master Uniform Cell (864x896) so Unity & Explorer Previews align 1:1.
TARGET_STANDING_H = 512
MASTER_CELL_W = 864
MASTER_CELL_H = 896

# Expected animation definitions: (relative_src, group, action_name, frames, fps, loop, scale_mode, target_ref_px)
# scale_mode: "height" scales tallest frame to target_ref_px; "width" scales widest frame (for lying down) to target_ref_px
ANIMATIONS = [
    # No-Sword (Complete 8/8) — deliberate, heavy dark-gothic Souls-like pacing
    ("characters/player/no_sword/player_nosword_idle.jpg", "NoSword", "idle", 4, 4, True, "height", 512),
    ("characters/player/no_sword/player_nosword_lying.jpg", "NoSword", "lying", 2, 2, True, "width", 560),
    ("characters/player/no_sword/player_nosword_stand_up.jpg", "NoSword", "stand_up", 6, 5, False, "height", 512),
    ("characters/player/no_sword/player_nosword_run.jpg", "NoSword", "run", 6, 7, True, "height", 508),
    ("characters/player/no_sword/player_nosword_dash.jpg", "NoSword", "dash", 5, 10, False, "height", 508),
    ("characters/player/no_sword/player_nosword_heal.jpg", "NoSword", "heal", 6, 5, False, "height", 512),
    ("characters/player/no_sword/player_nosword_hit.jpg", "NoSword", "hit", 4, 7, False, "height", 512),
    ("characters/player/no_sword/player_nosword_death.jpg", "NoSword", "death", 6, 5, False, "height", 512),
    ("characters/player/no_sword/player_nosword_jump.jpg", "NoSword", "jump", 6, 9, False, "height", 512),
    ("characters/player/no_sword/player_nosword_double_jump.jpg", "NoSword", "double_jump", 4, 10, False, "height", 548),
    # With-Sword — pixel-exact calibration to 512px hood-top ruler line
    ("characters/player/with_sword/player_sword_idle.jpg", "WithSword", "idle", 4, 4, True, "height", 594),
    ("characters/player/with_sword/player_sword_run.jpg", "WithSword", "run", 6, 7, True, "height", 600),
    ("characters/player/with_sword/player_sword_dash.jpg", "WithSword", "dash", 5, 10, False, "height", 580),
    ("characters/player/with_sword/player_sword_jump.jpg", "WithSword", "jump", 6, 9, False, "height", 604),
    ("characters/player/with_sword/player_sword_double_jump.jpg", "WithSword", "double_jump", 4, 10, False, "height", 624),
    ("characters/player/with_sword/player_sword_attack_draw_slash1.jpg", "WithSword", "attack_draw_slash1", 6, 12, False, "height", 776),
    ("characters/player/with_sword/player_sword_attack_slash2_r2l.jpg", "WithSword", "attack_slash2_r2l", 5, 13, False, "height", 660),
    ("characters/player/with_sword/player_sword_attack_slash3_l2r.jpg", "WithSword", "attack_slash3_l2r", 5, 13, False, "height", 740),
    ("characters/player/with_sword/player_sword_attack_sheathe.jpg", "WithSword", "attack_sheathe", 5, 10, False, "height", 592),
    ("characters/player/with_sword/player_sword_guard_start.jpg", "WithSword", "guard_start", 4, 10, False, "height", 660),
    ("characters/player/with_sword/player_sword_guard_hold.jpg", "WithSword", "guard_hold", 2, 4, True, "height", 660),
    ("characters/player/with_sword/player_sword_guard_hit.jpg", "WithSword", "guard_hit", 4, 12, False, "height", 660),
    ("characters/player/with_sword/player_sword_pickup_corpse.jpg", "WithSword", "pickup_corpse", 7, 6, False, "height", 760),
    ("characters/player/with_sword/player_sword_heal.jpg", "WithSword", "heal", 6, 5, False, "height", 528),
    ("characters/player/with_sword/player_sword_hit.jpg", "WithSword", "hit", 4, 7, False, "height", 582),
    ("characters/player/with_sword/player_sword_death.jpg", "WithSword", "death", 6, 5, False, "height", 594),
]


def is_neutral_gray_bg(r: int, g: int, b: int, bg_r: int, bg_g: int, bg_b: int) -> bool:
    sat = max(r, g, b) - min(r, g, b)
    if sat > 22:
        return False
    return abs(r - bg_r) <= 30 and abs(g - bg_g) <= 30 and abs(b - bg_b) <= 30


def is_gray_halo(r: int, g: int, b: int) -> bool:
    sat = max(r, g, b) - min(r, g, b)
    avg = (r + g + b) // 3
    return sat <= 24 and 65 <= avg <= 165


def remove_gray_background(img: Image.Image) -> Image.Image:
    rgba = img.convert("RGBA")
    w, h = rgba.size
    px = rgba.load()

    # Sample background from 4 corners
    corners = [px[4, 4], px[w - 5, 4], px[4, h - 5], px[w - 5, h - 5]]
    bg_r = sum(c[0] for c in corners) // 4
    bg_g = sum(c[1] for c in corners) // 4
    bg_b = sum(c[2] for c in corners) // 4

    # Pass 1: Clear all neutral mid-gray background pixels (safe because none of our 5 palette colors
    # #120a19, #5e4069, #7e1f23, #c4181f, #ffffff fall in this low-sat mid-gray band)
    transparent = bytearray(w * h)
    for y in range(h):
        row_off = y * w
        for x in range(w):
            r, g, b, _ = px[x, y]
            if is_neutral_gray_bg(r, g, b, bg_r, bg_g, bg_b):
                px[x, y] = (0, 0, 0, 0)
                transparent[row_off + x] = 1

    # Pass 2: Clean 1-pixel JPEG gray fringe adjacent to transparent pixels
    fringe_coords = []
    for y in range(1, h - 1):
        row_off = y * w
        for x in range(1, w - 1):
            if transparent[row_off + x]:
                continue
            if (
                transparent[row_off + x - 1]
                or transparent[row_off + x + 1]
                or transparent[row_off - w + x]
                or transparent[row_off + w + x]
            ):
                r, g, b, _ = px[x, y]
                if is_gray_halo(r, g, b):
                    fringe_coords.append((x, y))

    for x, y in fringe_coords:
        px[x, y] = (0, 0, 0, 0)

    return rgba


def find_frame_cuts(rgba: Image.Image, expected_frames: int) -> list[tuple[int, int]]:
    w, h = rgba.size
    alpha = rgba.getchannel("A")
    a_bytes = alpha.tobytes()

    # Count foreground pixels per X column
    col_counts = [0] * w
    for y in range(h):
        row_start = y * w
        for x in range(w):
            if a_bytes[row_start + x] > 0:
                col_counts[x] += 1

    # 1. Extract all contiguous foreground X-intervals (islands separated by empty columns)
    islands: list[list[int]] = []
    start = None
    for x, c in enumerate(col_counts):
        if c > 0:
            if start is None:
                start = x
        else:
            if start is not None:
                # Filter out tiny 1-2px dust specks (total pixels < 15)
                mass = sum(col_counts[start:x])
                if mass >= 15:
                    islands.append([start, x])
                start = None
    if start is not None:
        mass = sum(col_counts[start:w])
        if mass >= 15:
            islands.append([start, w])

    if not islands:
        step = w // expected_frames
        return [(i * step, (i + 1) * step) for i in range(expected_frames)]

    # 2. If more islands than expected_frames (e.g. detached wind streaks or floating blade tips),
    #    greedily merge the adjacent pair with the smallest horizontal gap between them.
    while len(islands) > expected_frames:
        best_idx = min(
            range(len(islands) - 1),
            key=lambda i: islands[i + 1][0] - islands[i][1],
        )
        islands[best_idx] = [islands[best_idx][0], islands[best_idx + 1][1]]
        islands.pop(best_idx + 1)

    # 3. If fewer islands than expected_frames (two adjacent frames touched slightly),
    #    split the widest island at its lowest-density internal valley.
    while len(islands) < expected_frames:
        widest_idx = max(range(len(islands)), key=lambda i: islands[i][1] - islands[i][0])
        a, b = islands[widest_idx]
        margin = max(10, (b - a) // 5)
        split_x = min(range(a + margin, b - margin), key=lambda x: col_counts[x])
        islands[widest_idx : widest_idx + 1] = [[a, split_x], [split_x, b]]

    return [(max(0, a - 2), min(w, b + 2)) for a, b in islands]


def extract_frames_2d(rgba: Image.Image, expected_frames: int) -> list[Image.Image]:
    """Extract N individual character frames cleanly using 2D connected components
    (so slight horizontal overlap between adjacent frames like toes/hands never bleeds),
    falling back to vertical valley split only if two characters physically touch."""
    w, h = rgba.size
    a_bytes = rgba.getchannel("A").tobytes()
    visited = bytearray(w * h)
    components = []  # (min_x, min_y, max_x, max_y, pixels_list)

    for y in range(h):
        row = y * w
        for x in range(w):
            idx = row + x
            if a_bytes[idx] == 0 or visited[idx]:
                continue
            q = deque([(x, y)])
            visited[idx] = 1
            min_x = max_x = x
            min_y = max_y = y
            pts = []
            while q:
                cx, cy = q.popleft()
                pts.append((cx, cy))
                if cx < min_x: min_x = cx
                if cx > max_x: max_x = cx
                if cy < min_y: min_y = cy
                if cy > max_y: max_y = cy
                for nx, ny in ((cx - 1, cy), (cx + 1, cy), (cx, cy - 1), (cx, cy + 1)):
                    if 0 <= nx < w and 0 <= ny < h:
                        nidx = ny * w + nx
                        if a_bytes[nidx] > 0 and not visited[nidx]:
                            visited[nidx] = 1
                            q.append((nx, ny))
            if len(pts) >= 15:
                components.append([min_x, min_y, max_x, max_y, pts])

    # Sort components left-to-right by horizontal center
    components.sort(key=lambda c: (c[0] + c[2]) * 0.5)

    # Identify main body components (largest N components if there are >= N)
    if len(components) >= expected_frames:
        # Pick the top `expected_frames` largest components by pixel area as cluster seeds
        top_indices = sorted(
            range(len(components)),
            key=lambda i: len(components[i][4]),
            reverse=True,
        )[:expected_frames]
        top_indices.sort()  # left-to-right order

        clusters = [[components[i]] for i in top_indices]
        seed_set = set(top_indices)
        # Assign every remaining small component (e.g. wind streaks, floating sword/vial pieces)
        # to the nearest main cluster by horizontal bounding-box distance
        for i, comp in enumerate(components):
            if i in seed_set:
                continue
            cx = (comp[0] + comp[2]) * 0.5
            best_c = min(
                range(len(clusters)),
                key=lambda ci: min(
                    0 if s[0] <= cx <= s[2] else min(abs(cx - s[0]), abs(cx - s[2]))
                    for s in clusters[ci]
                ),
            )
            clusters[best_c].append(comp)

        src_px = rgba.load()
        frames = []
        for cl in clusters:
            min_x = min(c[0] for c in cl)
            min_y = min(c[1] for c in cl)
            max_x = max(c[2] for c in cl)
            max_y = max(c[3] for c in cl)
            fw = max_x - min_x + 1
            fh = max_y - min_y + 1
            fimg = Image.new("RGBA", (fw, fh), (0, 0, 0, 0))
            fpx = fimg.load()
            for c in cl:
                for px_x, px_y in c[4]:
                    fpx[px_x - min_x, px_y - min_y] = src_px[px_x, px_y]
            frames.append(fimg)
        return frames

    # Fallback: if two adjacent frames physically touched in 2D, use 1D island/valley cut
    cuts = find_frame_cuts(rgba, expected_frames)
    return [trim_frame(rgba.crop((x0, 0, x1, rgba.height))) for x0, x1 in cuts]


def trim_frame(crop: Image.Image) -> Image.Image:
    bbox = crop.getbbox()
    if bbox is None:
        return crop
    return crop.crop(bbox)


def round_up_4(n: int) -> int:
    return ((n + 3) // 4) * 4


def process_animation(
    src_rel: str,
    group: str,
    action: str,
    expected_frames: int,
    fps: int,
    loop: bool,
    scale_mode: str,
    target_ref_px: int,
):
    src_path = ASSETS_DIR / src_rel
    if not src_path.exists():
        return None

    img = Image.open(src_path)
    rgba = remove_gray_background(img)
    raw_frames = extract_frames_2d(rgba, expected_frames)

    # Normalize scale across all animations using nearest-neighbor so character height stays 100% consistent in Unity
    raw_ref = max(f.height for f in raw_frames) if scale_mode == "height" else max(f.width for f in raw_frames)
    scale_factor = target_ref_px / max(1, raw_ref)
    frames = [
        f.resize(
            (max(1, int(round(f.width * scale_factor))), max(1, int(round(f.height * scale_factor)))),
            Image.NEAREST,
        )
        for f in raw_frames
    ]

    pad = 16
    cell_w = max(MASTER_CELL_W, round_up_4(max(f.width for f in frames) + pad * 2))
    cell_h = max(MASTER_CELL_H, round_up_4(max(f.height for f in frames) + pad * 2))

    # Build uniform horizontal sprite sheet (bottom-aligned, horizontally centered)
    sheet = Image.new("RGBA", (cell_w * len(frames), cell_h), (0, 0, 0, 0))
    prefix = "player_nosword" if group == "NoSword" else "player_sword"

    sheet_dir = OUT_DIR / "Sprites" / "Player" / group
    sheet_dir.mkdir(parents=True, exist_ok=True)

    for idx, f in enumerate(frames):
        cell = Image.new("RGBA", (cell_w, cell_h), (0, 0, 0, 0))
        ox = (cell_w - f.width) // 2
        oy = cell_h - pad - f.height  # Rock-solid bottom foot baseline
        cell.paste(f, (ox, oy), f)
        sheet.paste(cell, (idx * cell_w, 0), cell)

    sheet_filename = f"{prefix}_{action}_sheet.png"
    sheet_path = sheet_dir / sheet_filename
    sheet.save(sheet_path, "PNG")

    rel_unity_path = f"Sprites/Player/{group}/{sheet_filename}"
    print(f"[OK] {rel_unity_path:58s} | {len(frames)} frames | cell={cell_w}x{cell_h} | {fps}fps")
    return {
        "group": group,
        "action": action,
        "sheetPath": rel_unity_path,
        "frames": len(frames),
        "cellWidth": cell_w,
        "cellHeight": cell_h,
        "fps": fps,
        "loop": loop,
    }


def export_static_assets():
    # Maps -> PNG
    maps_out = OUT_DIR / "Maps"
    maps_out.mkdir(parents=True, exist_ok=True)
    for map_file in sorted((ASSETS_DIR / "maps").glob("*.jpg")):
        out_png = maps_out / (map_file.stem + ".png")
        Image.open(map_file).save(out_png, "PNG")
        print(f"[OK] Maps/{out_png.name}")

    # Standalone Weapon & Props -> Transparent cropped PNG
    weapons_out = OUT_DIR / "Weapons"
    weapons_out.mkdir(parents=True, exist_ok=True)
    sword_src = ASSETS_DIR / "weapons" / "weapon_sword_blood_veined.jpg"
    if sword_src.exists():
        rgba = remove_gray_background(Image.open(sword_src))
        trimmed = trim_frame(rgba)
        pad = 16
        canvas = Image.new("RGBA", (trimmed.width + pad * 2, trimmed.height + pad * 2), (0, 0, 0, 0))
        canvas.paste(trimmed, (pad, pad), trimmed)
        out_png = weapons_out / "weapon_sword_blood_veined.png"
        canvas.save(out_png, "PNG")
        print(f"[OK] Weapons/{out_png.name} ({canvas.width}x{canvas.height})")

    props_out = OUT_DIR / "Props"
    props_out.mkdir(parents=True, exist_ok=True)
    corpse_src = ASSETS_DIR / "items" / "prop_corpse_with_sword.jpg"
    if corpse_src.exists():
        rgba = remove_gray_background(Image.open(corpse_src))
        trimmed = trim_frame(rgba)
        pad = 16
        canvas = Image.new("RGBA", (trimmed.width + pad * 2, trimmed.height + pad * 2), (0, 0, 0, 0))
        canvas.paste(trimmed, (pad, pad), trimmed)
        out_png = props_out / "prop_corpse_with_sword.png"
        canvas.save(out_png, "PNG")
        print(f"[OK] Props/{out_png.name} ({canvas.width}x{canvas.height})")


def main():
    OUT_DIR.mkdir(parents=True, exist_ok=True)
    export_static_assets()

    manifest = {"pixelsPerUnit": 256, "animations": []}
    for spec in ANIMATIONS:
        info = process_animation(*spec)
        if info is not None:
            manifest["animations"].append(info)

    manifest_path = OUT_DIR / "sprite_manifest.json"
    manifest_path.write_text(json.dumps(manifest, indent=2), encoding="utf-8")
    print(f"\nSaved manifest: {manifest_path} ({len(manifest['animations'])} animations exported)")


if __name__ == "__main__":
    main()
