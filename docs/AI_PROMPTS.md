# Working with Claude (or another AI) on this demo

## Set up (once)
1. Clone the repository and open it in Unity 6 (see README). Build the scene: **Tools → Gra → Utwórz scenę walki**.
2. Open the **project folder** in Claude Code (terminal, desktop or web) or another AI coding tool. It reads `CLAUDE.md` automatically.
3. Keep Unity open. After the AI edits files, click the Unity window, wait for compilation, then paste the **Console** errors and the **Test Runner** result back.

## Starter prompts
**Get to know the game**
> Read CLAUDE.md and explain in simple words how catching a monster works, and which files control the chance.

**Add a monster**
> Add a new wild monster "[name]" with [HP, attack, catch rate]. Show me where its data lives, make the scene builder create it, and add it to the shop drops if it makes sense.

**Change the catch rules**
> Make the Strong ball [2.5×] instead of 2×. Update the tests first, then the code, and the Polish/English/Japanese texts if any change.

**Add a feature**
> Add [a potion that heals the summoned monster, used with a key]. Write a short spec in docs/superpowers/specs, then tests, then the code. Keep game rules in pure C#.

**Add a language**
> Add [German]: extend `GameText`, `GameTextTable` and the statue window table `RuntimeTextTable`, keep the placeholders, and add a test.

**Use my own art**
> I drew [a monster / the backpack screen]. Replace the capsule / IMGUI with my sprite step by step, keeping the logic classes untouched.

**Something broke**
> Unity shows this error: [paste Console text]. Find the cause first, explain it simply, then fix it with the smallest change.

## Tips
- One change at a time; run the tests after each.
- Commit before big changes.
- The gacha add-on has its own guide: https://github.com/jagth8/gatcha-jagth
