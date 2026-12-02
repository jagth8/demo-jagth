# Monster Catcher — playable demo (Unity 6)

A small monster-catching demo built together with Claude, and the test bed for the **Reward Statue** gacha add-on
([gatcha-jagth](https://github.com/jagth8/gatcha-jagth)). Everything is made of capsules and placeholder shapes; the real art comes later.

🇯🇵 [日本語の README](README.ja.md) · 🤖 [Work on it with Claude / AI](docs/AI_PROMPTS.md)

## What you can do in the demo
- Walk around, fight wild monsters, **weaken and catch** them with three kinds of catching balls (chance depends on the monster's remaining HP, like in Pokémon).
- Summon a caught monster (keys `1`–`6`) and control it: jump, roll, attack. Smash trees and rocks for materials.
- **Farm plots** (grow wood and stone), a **breeding farm** (10 egg slots, free, 45 s hatching), a **shop** that sells potions and balls for materials,
  a spirit **Ognik** that levels up when you give it monster fragments (and unlocks better goods and better odds).
- The **Reward Statue** gacha: put monster materials into the statue and draw rewards.
- A **backpack** with six pockets (Common, Healing, Catching, Key items, Farming, Crafting materials) where you move items by hand.
- Three languages: **Polish, English, Japanese** (`F8` switches; the choice is saved).

## Controls
| Key | Action |
|---|---|
| Arrows / WASD | move |
| Enter | attack (also smashes trees and rocks) |
| Space | roll |
| F / V | throw the selected ball / change ball |
| 1–6 | summon or recall a party monster (Z = jump) |
| Q / E, wheel | rotate / zoom the camera |
| I | backpack |
| E (near Ognik / statue) | talk to Ognik / use the statue |
| R / H / T | plant at a plot / breeding farm / shop |
| F8 | change language |
| F9 / F10 / F11 | clear party / clear inventory / reset Ognik (testing) |

## Run it
1. Install **Unity 6000.6.8f1** (any recent Unity 6 should work) and clone this repository.
2. Open the folder with Unity Hub (*Add → Add project from disk*) and wait for compilation.
3. Menu **Tools → Gra → Utwórz scenę walki** builds the playable scene (`Assets/_Game/Scenes/Walka.unity`). Press **Play**.
4. Optional: **Window → General → Test Runner → EditMode → Run All** runs the unit tests.

## Project layout
- `Assets/_Game/Scripts/` — the game (`Gra.Runtime`, `Gra.Editor`, `Gra.Tests`). Game logic is pure C# and unit-tested; Unity objects are thin.
- `Assets/StatuaNagrod/` — a copy of the gacha add-on (the source of truth is [gatcha-jagth](https://github.com/jagth8/gatcha-jagth)).
- `docs/superpowers/` — design specs and plans written during development (in Polish).

## Make it your own with Claude
Open the project folder in Claude Code; `CLAUDE.md` explains the architecture and rules, and [`docs/AI_PROMPTS.md`](docs/AI_PROMPTS.md) has ready prompts
(add a monster, change the catch chance, add a language, plug in your own art…).

## Known limits
- Placeholder graphics (capsules, IMGUI panels). The farm and breeding state is not saved yet; cross-breeding is not implemented.
- Japanese text needs a font with Japanese glyphs; on Windows Unity falls back to a system font, otherwise assign a CJK font.

## License
[MIT](LICENSE).
