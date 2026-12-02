# CLAUDE.md — Monster Catcher demo

Guide for Claude / AI coding tools. Read it before changing code.

## What this is
A Unity 6 (6000.6.8f1) monster-catching demo; the author is Jagth (native Polish speaker, Unity beginner): explain simply, give exact class, file and menu names.
Placeholder art (capsules, IMGUI panels). The gacha add-on in `Assets/StatuaNagrod/` is a copy of https://github.com/jagth8/gatcha-jagth; change it there too.

## Layout (`Assets/_Game/Scripts`)
- `Runtime/` (`Gra.Runtime`, namespace `Gra`): pure logic classes (`MonsterHealth`, `Party`, `CaptureRules`, `CatchBalls`, `Inventory`, `Pockets`, `FarmPlotLogic`, `Breeding`, `Shop` + `ShopRules`, `OgnikProgress`, `FragmentRanks`, `DropRoller`) and thin Unity objects (`Monster`, `Ally`, `PlayerController`, `PartyHolder`, `InventoryHolder`, `OgnikHolder`, `FarmPlot`, `BreedingFarm`, `ShopKeeper`, `BackpackWindow`, `GameHud`, `StatueBridge`).
- `Editor/` (`Gra.Editor`): `GameSceneBuilder` (menu *Tools → Gra → Utwórz scenę walki*) builds the scene and sample data. Farm plots, barn and stall are created at runtime by `PartyHolder.Awake`.
- `Tests/` (`Gra.Tests`): EditMode tests for the pure logic and the translation table.
- `docs/superpowers/specs|plans`: design documents (Polish). Update the spec when behavior changes.

## Rules
1. Game rules go into pure C# classes with an EditMode test first; Unity classes only call them.
2. New Input System, polled directly (`Keyboard.current`). UI is IMGUI (`OnGUI`); windows pause with `Time.timeScale = 0` and must not open while another one is open (`Time.timeScale != 0` check).
3. Saves live in `Application.persistentDataPath`. Do not rename save fields without migration.
4. Catch chance: `a = (3·maxHP − 2·HP)·catchRate·ballMultiplier / (3·maxHP)`, chance = a/255 (Master ball always catches).
5. Shop is material barter gated by Ognik level; Ognik points for level L: `10·L·(L+1)/2`.

## Languages (Polish / English / Japanese)
Every visible text goes through `GameText.T("polish text")` or `GameText.F("polish {0}", arg)`; the Polish text is the key. Add the row to `Runtime/GameTextTable.cs`
(`Add(t, "Polish", "English", "日本語")`, same `{0}` placeholders). Item names stored in the inventory are shown with `GameText.Item(name)`.
`F8` cycles the language (`GameText.Cycle`); `GameText` also drives the statue window (`RuntimeTexts.Current`). `GameTextTests` checks placeholders.

## Working with Unity
You usually cannot run Unity: ask the user to focus the Editor, then report the Console and Test Runner (Window → General → Test Runner → EditMode → Run All). Do not say "it works" before they confirm.
