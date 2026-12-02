using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Gra
{
    // Plecak z materiałami (IMGUI, tymczasowy do czasu rysunku GUI). I otwiera i zamyka, Esc też zamyka.
    // Gdy plecak jest otwarty, gra jest zatrzymana.
    public class BackpackWindow : MonoBehaviour
    {
        private const int Columns = 5;
        private const float SlotWidth = 110f;
        private const float SlotHeight = 84f;
        private const float Gap = 10f;

        private bool open;
        private Vector2 scroll;
        private Pocket currentPocket = Pocket.Common;
        private string selectedId;
        private PocketAssignments pockets;
        private GUIStyle title;
        private GUIStyle slotName;
        private GUIStyle slotAmount;
        private GUIStyle empty;

        public bool IsOpen => open;

        private static string FilePath
        {
            get { return Path.Combine(Application.persistentDataPath, "gra_kieszenie.json"); }
        }

        private void Awake()
        {
            pockets = LoadPockets();
        }

        private void Update()
        {
            Keyboard keyboard = Keyboard.current;
            Gamepad pad = Gamepad.current;

            bool toggle = (keyboard != null && keyboard[Key.I].wasPressedThisFrame)
                          || (pad != null && pad.selectButton.wasPressedThisFrame);
            bool close = open && keyboard != null && keyboard[Key.Escape].wasPressedThisFrame;

            if (close || (toggle && open))
                SetOpen(false);
            else if (toggle && Time.timeScale != 0f)
                SetOpen(true);
        }

        private void OnDisable()
        {
            if (open)
                SetOpen(false);
        }

        private void SetOpen(bool value)
        {
            open = value;
            selectedId = null;
            Time.timeScale = value ? 0f : 1f;
        }

        private PocketAssignments LoadPockets()
        {
            try
            {
                if (File.Exists(FilePath))
                    return PocketAssignments.FromSave(JsonUtility.FromJson<PocketSave>(File.ReadAllText(FilePath)));
            }
            catch (System.Exception exception)
            {
                Debug.LogWarning("Gra: nie udało się wczytać kieszeni plecaka: " + exception.Message);
            }
            return new PocketAssignments();
        }

        private void SavePockets()
        {
            try
            {
                File.WriteAllText(FilePath, JsonUtility.ToJson(pockets.ToSave()));
            }
            catch (System.Exception exception)
            {
                Debug.LogWarning("Gra: nie udało się zapisać kieszeni plecaka: " + exception.Message);
            }
        }

        private void EnsureStyles()
        {
            if (title != null)
                return;

            title = new GUIStyle(GUI.skin.label) { fontSize = 24, alignment = TextAnchor.MiddleCenter, normal = { textColor = Color.white } };
            slotName = new GUIStyle(GUI.skin.label) { fontSize = 14, alignment = TextAnchor.MiddleCenter, wordWrap = true, normal = { textColor = Color.white } };
            slotAmount = new GUIStyle(GUI.skin.label) { fontSize = 20, alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold, normal = { textColor = Color.white } };
            empty = new GUIStyle(GUI.skin.label) { fontSize = 16, alignment = TextAnchor.MiddleCenter, wordWrap = true, normal = { textColor = new Color(1f, 1f, 1f, 0.7f) } };
        }

        private void OnGUI()
        {
            if (!open)
                return;

            EnsureStyles();
            if (pockets == null)
                pockets = new PocketAssignments();

            List<ItemStack> all = CollectStacks(InventoryHolder.Current);
            var shown = new List<ItemStack>();
            var counts = new int[PocketAssignments.Count];
            foreach (ItemStack stack in all)
            {
                Pocket pocket = pockets.Get(stack.itemId);
                counts[(int)pocket]++;
                if (pocket == currentPocket)
                    shown.Add(stack);
            }

            float width = Columns * SlotWidth + (Columns + 1) * Gap + 20f;
            float height = 560f;
            var panel = new Rect((Screen.width - width) / 2f, (Screen.height - height) / 2f, width, height);

            Color previous = GUI.color;
            GUI.color = new Color(0f, 0f, 0f, 0.85f);
            GUI.DrawTexture(panel, Texture2D.whiteTexture);
            GUI.color = previous;

            GUI.Label(new Rect(panel.x, panel.y + 8f, panel.width, 36f), GameText.T("Plecak"), title);

            // Zakładki kieszeni (2 rzędy po 3).
            float tabWidth = (panel.width - 20f - 2f * 6f) / 3f;
            for (int i = 0; i < PocketAssignments.Count; i++)
            {
                var tab = new Rect(panel.x + 10f + (i % 3) * (tabWidth + 6f), panel.y + 48f + (i / 3) * 32f, tabWidth, 28f);
                string label = GameText.T(PocketAssignments.NameOf((Pocket)i)) + " (" + counts[i] + ")";
                bool active = (Pocket)i == currentPocket;
                GUI.color = active ? new Color(1f, 0.85f, 0.4f) : Color.white;
                if (GUI.Button(tab, label) && !active)
                {
                    currentPocket = (Pocket)i;
                    selectedId = null;
                    scroll = Vector2.zero;
                }
                GUI.color = previous;
            }

            var view = new Rect(panel.x + 10f, panel.y + 118f, panel.width - 20f, panel.height - 118f - 110f);
            if (shown.Count == 0)
            {
                GUI.Label(view, GameText.T("Ta kieszeń jest pusta. Wybierz przedmiot w innej kieszeni i przenieś go tutaj."), empty);
            }
            else
            {
                int rows = (shown.Count + Columns - 1) / Columns;
                var content = new Rect(0f, 0f, view.width - 20f, rows * (SlotHeight + Gap) + Gap);

                scroll = GUI.BeginScrollView(view, scroll, content);
                for (int i = 0; i < shown.Count; i++)
                {
                    int column = i % Columns;
                    int row = i / Columns;
                    var slot = new Rect(Gap + column * (SlotWidth + Gap), Gap + row * (SlotHeight + Gap), SlotWidth, SlotHeight);

                    bool selected = shown[i].itemId == selectedId;
                    if (selected)
                    {
                        GUI.color = Color.white;
                        GUI.DrawTexture(new Rect(slot.x - 3f, slot.y - 3f, slot.width + 6f, slot.height + 6f), Texture2D.whiteTexture);
                    }

                    GUI.color = ColorFor(shown[i].itemId);
                    GUI.DrawTexture(slot, Texture2D.whiteTexture);
                    GUI.color = previous;

                    GUI.Label(new Rect(slot.x, slot.y + 4f, slot.width, 40f), GameText.Item(shown[i].itemName), slotName);
                    GUI.Label(new Rect(slot.x, slot.y + 44f, slot.width, 32f), "x" + shown[i].amount, slotAmount);

                    if (GUI.Button(slot, GUIContent.none, GUIStyle.none))
                        selectedId = selected ? null : shown[i].itemId;
                }
                GUI.EndScrollView();
            }

            // Przenoszenie wybranego przedmiotu do innej kieszeni.
            float footerY = panel.yMax - 104f;
            if (string.IsNullOrEmpty(selectedId))
            {
                GUI.Label(new Rect(panel.x + 10f, footerY, panel.width - 20f, 40f), GameText.T("Kliknij przedmiot, a potem wybierz kieszeń, do której ma trafić."), empty);
            }
            else
            {
                GUI.Label(new Rect(panel.x + 10f, footerY, panel.width - 20f, 22f), GameText.T("Przenieś wybrany przedmiot do:"), empty);
                float buttonWidth = (panel.width - 20f - 2f * 6f) / 3f;
                int slotIndex = 0;
                for (int i = 0; i < PocketAssignments.Count; i++)
                {
                    if ((Pocket)i == currentPocket)
                        continue;
                    var button = new Rect(panel.x + 10f + (slotIndex % 3) * (buttonWidth + 6f), footerY + 24f + (slotIndex / 3) * 30f, buttonWidth, 26f);
                    slotIndex++;
                    if (GUI.Button(button, GameText.T(PocketAssignments.NameOf((Pocket)i))))
                    {
                        if (pockets.Set(selectedId, (Pocket)i))
                            SavePockets();
                        selectedId = null;
                    }
                }
            }

            GUI.Label(new Rect(panel.x, panel.yMax - 24f, panel.width, 22f), GameText.T("I albo Esc: zamknij"), empty);
        }

        // Materiały z gry + nagrody i materiały ze Statuy Nagród w jednej siatce.
        private static List<ItemStack> CollectStacks(InventoryHolder holder)
        {
            var list = new List<ItemStack>();
            if (holder != null)
                list.AddRange(holder.Inventory.Stacks);

            StatuaNagrod.Gameplay.PlayerStateHolder statue = StatuaNagrod.Gameplay.PlayerStateHolder.Current;
            if (statue == null)
                return list;

            StatuaNagrod.Gameplay.RewardLookup lookup = StatuaNagrod.Gameplay.RewardLookup.Current;
            foreach (StatuaNagrod.InventoryEntry entry in statue.State.inventory)
            {
                if (entry.amount <= 0)
                    continue;
                string name = lookup != null ? lookup.NameOf(entry.rewardId) : entry.rewardId;
                list.Add(new ItemStack { itemId = "nagroda_" + entry.rewardId, itemName = name, amount = entry.amount });
            }
            foreach (StatuaNagrod.MaterialEntry entry in statue.State.materials)
            {
                if (entry.amount <= 0)
                    continue;
                list.Add(new ItemStack { itemId = "statua_" + entry.materialId, itemName = GameText.F("{0} (statua)", entry.materialId), amount = entry.amount });
            }
            return list;
        }

        // Tymczasowy kolor kafelka zależny od ID, żeby materiały dało się odróżnić, zanim będą ikony.
        private static Color ColorFor(string itemId)
        {
            int hash = 17;
            if (!string.IsNullOrEmpty(itemId))
            {
                foreach (char c in itemId)
                    hash = hash * 31 + c;
            }
            float hue = Mathf.Abs(hash % 360) / 360f;
            return Color.HSVToRGB(hue, 0.45f, 0.55f);
        }
    }
}
