# 72 Torments — Pending Asset TODOs

## Completed (Already in `assets/` & `unity_ready_assets/`)
- [x] `player_nosword_jump` (6 frames)
- [x] `player_nosword_double_jump` (4 frames)
- [x] `player_sword_jump` (6 frames)
- [x] `player_sword_double_jump` (4 frames)
- [x] `player_sword_pickup_corpse` (7 frames, fixed Frame 6 with `attack_sheathe` Frame 3)
- [x] `prop_corpse_with_sword` (static transparent PNG prop in `unity_ready_assets/Props/`)

---

## Remaining / Redesign TODOs (When Quota Resets)

### 1. Mid-Air Slash (`With-Sword`)
- [ ] `assets/characters/player/with_sword/player_sword_air_attack.jpg` (6 frames):
  - Jump + mid-air draw of floating greatsword + heavy diagonal circular slash with vivid `#c4181f` + `#ffffff` crescent trail.

### 2. Parry / Guard Redesign — Blasphemous Penitent One Style (`With-Sword`)
**Saved References** (always pass these to `image-generator`!):
- Blasphemous parry stance (mirror to face **RIGHT**): `assets/characters/player/refs/ref_parry_blasphemous.jpg`
  - Wide, low braced lunge stance: front leg extended firmly forward, back leg bent low anchoring weight, torso leaned forward low, colossal blood-veined greatsword held diagonally upward/forward across front of body to deflect strikes.
- Exact draw start pose: `assets/characters/player/refs/ref_parry_draw.jpg`
- Exact sheathe end pose: `assets/characters/player/refs/ref_parry_sheathe.png`

**Modular 4-Part Parry Sheets to Regenerate**:
- [ ] `player_sword_guard_start.jpg` (4 frames): Starts from `ref_parry_draw.jpg` (left hand grabbing floating sword hilt behind shoulder) → smoothly swings greatsword forward and drops into the exact wide, low **Blasphemous parry lunge stance** (facing RIGHT, NO sparks).
- [ ] `player_sword_guard_hold.jpg` (2 frames, Loop): Steady hold in the exact **Blasphemous parry lunge stance** (facing RIGHT, subtle breathing, NO sparks while unhit).
- [ ] `player_sword_guard_hit.jpg` (4 frames): Same **Blasphemous parry lunge stance** absorbing a demon strike with a **sharp directional spray of thin bright pure-white (`#ffffff`) metal-grinding sparks & streaks** (`vệt sáng như kim loại mài nhau`) scraping off the blade edge!
- [ ] `player_sword_guard_end.jpg` (4 frames): Releases from the **Blasphemous parry lunge stance** → smoothly transitions into `ref_parry_sheathe.png` (left hand guides greatsword back behind shoulder → lowers down to resting side as sword floats diagonally behind back in idle).

### Post-Generation
- [ ] Run `tools/build_unity_assets.py` (no `Previews/` or `Frames/`, `864×896` master cells, `512px` boy height) and update `unity_ready_assets/sprite_manifest.json`.
