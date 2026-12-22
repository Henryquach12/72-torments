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

### Post-Generation
- [ ] Run `tools/build_unity_assets.py` (no `Previews/` or `Frames/`, `864×896` master cells, `512px` boy height) and update `unity_ready_assets/sprite_manifest.json`.
