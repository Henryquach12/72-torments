---
name: player-sprites
description: How to make or fix player sprites for the 72 Torments game so they match the existing character - new poses, attack or movement animations, sprite sheets, frame edits, effects, previews, and getting sheets ready for Unity. Use this skill whenever a task touches the player character's art or animation frames - "make an asset for X", "add a frame", "the arm/hand/wrist looks wrong", "it looks glued together", "join these sheets", "preview this move" - even if the word sprite is never used.
---

# Player sprites for 72 Torments

The existing sheets are the style. A new pose is good when nobody can tell which frame is new, so build it out of
pieces of the existing frames instead of drawing it with code. Read `AGENTS.md` first for the palette and the
character design.

## Workflow

1. **Look before cutting.** `python scripts/spritekit.py overview OUT.png` shows every sword frame, numbered. Find the
   frame whose hands already hold the sword the way the new pose needs.
2. **Keep the upper body uncut.** Hood, cape, arm, hand and belt come from that one frame as a single piece. Change only
   the sword angle, the legs, the flying cloak and the effects. Joints are where the eye notices a fake.
3. **Build it as a script** in a scratch folder, importing `scripts/spritekit.py`. `scripts/plunge.py` is a complete,
   approved example. `python scripts/plunge.py OUT_DIR` rebuilds it in about ten seconds.
4. **Check your own work** (next section) and fix what is wrong before showing anything.
5. **Review copy first.** Put the sheets and a preview GIF in `assets/characters/player/with_sword/` and stop for the
   user's approval. One move at a time.
6. **After approval only:** copy the sheets to `unity_ready_assets/Sprites/Player/WithSword/` and to the same folder
   under `Unity/Assets/`, and add an entry to both copies of `sprite_manifest.json` (copy the shape of a neighbouring
   entry). The user then runs `Tools > 72 Torments > Setup Sprites & Build Animations` in Unity once. Until that is
   done, playing the new state fails with "State could not be found".

## Check every frame before showing it

Enlarge the hands and joints of each frame with `zoom`, and put the new frame beside an original at the same scale with
`compare`. These are the mistakes that were actually made, so look for them one by one:

- **Arms:** exactly two. A pasted arm on a body that still has its own gives three.
- **Wrists:** each forearm runs straight into its own fist, and the palm faces the grip. Never paste a hand onto an arm
  that already has one.
- **Arm length:** shoulder to hand is about 78-135 px in an 896 px high cell. Measure it, longer looks wrong at once.
- **Pixels:** an art pixel is about 4 image pixels. Visible cuts follow that grid (`cut(..., grid=True)`), and anything
  rotated or scaled goes through `place(..., px=G)`.
- **Smoothness:** limbs painted as flat code shapes look glued on beside the real art. `patch()` is only for shadow
  behind other pieces.
- **Cloth colour:** the sheets differ slightly, so run `tint()` on every borrowed piece. Protect the sword and the vial
  with `keep`.
- **Leftovers:** no red or violet fringe from the old sword, no stray specks, no see-through holes.
- **Effects:** palette colours only, white only for highlights and speed lines. Plain grey is off-palette.
- **Motion:** the sword and the feet do not jump sideways between frames.

Then run `python scripts/spritekit.py check SHEET COLS FRAMES`.

## Good source frames

| Need | Frame (counted from 1) |
|---|---|
| Both hands on an upright planted sword | `pickup_corpse` 1 |
| Leaning back, sword lifted | `pickup_corpse` 2 |
| Arm reaching forward and down (smoothest arm) | `pickup_corpse` 5 |
| Flying cloak | `combo_2_attack` 6-8 |
| Putting the sword away | `combo_2_attack` 9-10 |
| Crouch | `double_jump` 1 |
| Legs in the air | `double_jump` 2 |
| Reference cloth colours | `idle` 1 and 3 |

## Sheet format

- Attack sheets use 1024x896 cells, at most 4 columns, rows as needed. The older movement sheets are one row of
  864x896 cells. No side may pass 4096 px, or Unity shrinks the sheet.
- The feet stand at y=880 and about x=598 in a 1024 px cell. Facing right.
- Pixels are fully solid or fully transparent, and nothing touches the left, right or top edge of a cell.
- 12 frames per second. A held phase such as falling is its own looping sheet, so its length can follow the height.

## Honest limit

This works for poses that existing frames can be combined into. If no frame has the hands or body in roughly the right
position, say so and ask the user for a rough reference picture before building. Guessing cost three correction rounds
on the plunge.
