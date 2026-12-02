using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Gra
{
    // Hodowla: H przy stodole otwiera okno. Wybierasz dwóch rodziców z drużyny (jajko nic nie kosztuje).
    // Jajko wykluwa się po czasie w potwora gatunku jednego z rodziców i trafia do drużyny (gdy jest miejsce).
    public class BreedingFarm : MonoBehaviour
    {
        private const float Range = 3.5f;
        private const int Slots = 10;
        private const float HatchSeconds = 45f;

        private class Egg
        {
            public FarmPlotLogic timer = new FarmPlotLogic(HatchSeconds);
            public PartyMember child;
        }

        private readonly Egg[] eggs = new Egg[Slots];
        private readonly List<int> selected = new List<int>();
        private readonly System.Random random = new System.Random();
        private bool open;
        private string status = string.Empty;
        private GUIStyle label;
        private GUIStyle title;

        public static void EnsureDefault()
        {
            if (FindAnyObjectByType<BreedingFarm>() != null)
                return;

            var root = new GameObject("Hodowla");
            root.transform.position = new Vector3(-8f, 0f, 2f);

            GameObject barn = GameObject.CreatePrimitive(PrimitiveType.Cube);
            barn.name = "Stodoła";
            barn.transform.SetParent(root.transform, false);
            barn.transform.localPosition = new Vector3(0f, 1f, 0f);
            barn.transform.localScale = new Vector3(3f, 2f, 2.5f);
            barn.AddComponent<ColorTint>().Apply(new Color(0.7f, 0.25f, 0.2f));

            GameObject egg = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            egg.name = "Jajko (ozdoba)";
            egg.transform.SetParent(root.transform, false);
            egg.transform.localPosition = new Vector3(0f, 2.4f, 0f);
            egg.transform.localScale = new Vector3(0.7f, 0.9f, 0.7f);
            Destroy(egg.GetComponent<Collider>());
            egg.AddComponent<ColorTint>().Apply(new Color(0.95f, 0.92f, 0.8f));

            root.AddComponent<BreedingFarm>();
        }

        private void Update()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard == null)
                return;

            if (open)
            {
                if (keyboard[Key.Escape].wasPressedThisFrame || keyboard[Key.H].wasPressedThisFrame)
                    SetOpen(false);
            }
            else if (keyboard[Key.H].wasPressedThisFrame && Time.timeScale != 0f && PlayerInRange())
            {
                SetOpen(true);
            }
        }

        private void OnDisable()
        {
            if (open)
                SetOpen(false);
        }

        private void SetOpen(bool value)
        {
            open = value;
            status = string.Empty;
            selected.Clear();
            Time.timeScale = value ? 0f : 1f;
        }

        private bool PlayerInRange()
        {
            PlayerController player = FindAnyObjectByType<PlayerController>();
            if (player == null)
                return false;

            Vector3 offset = player.transform.position - transform.position;
            offset.y = 0f;
            return offset.magnitude <= Range;
        }

        private int FreeSlot()
        {
            for (int i = 0; i < Slots; i++)
            {
                if (eggs[i] == null)
                    return i;
            }
            return -1;
        }

        private void LayEgg()
        {
            PartyHolder party = PartyHolder.Current;
            if (party == null)
                return;

            if (selected.Count != 2 || !Breeding.CanPair(party.Party.Count, selected[0], selected[1]))
            {
                status = GameText.T("Wybierz dwóch różnych rodziców.");
                return;
            }

            int slot = FreeSlot();
            if (slot < 0)
            {
                status = GameText.T("Wszystkie miejsca na jajka są zajęte.");
                return;
            }

            PartyMember child = Breeding.PickChild(party.Party.Members[selected[0]], party.Party.Members[selected[1]], max => random.Next(max));
            var egg = new Egg { child = child };
            egg.timer.Plant(Time.time);
            eggs[slot] = egg;
            selected.Clear();
            status = GameText.F("Jajko złożone. Wykluje się za {0} s.", (int)HatchSeconds);
        }

        private void Collect(int slot)
        {
            Egg egg = eggs[slot];
            PartyHolder party = PartyHolder.Current;
            if (egg == null || party == null)
                return;

            if (!party.TryAddMember(egg.child))
            {
                status = GameText.T("Drużyna jest pełna. Jajko poczeka na wolne miejsce.");
                return;
            }

            status = GameText.F("Wykluł się: {0}!", egg.child.name);
            eggs[slot] = null;
        }

        private void TickEggs()
        {
            foreach (Egg egg in eggs)
            {
                if (egg != null)
                    egg.timer.Update(Time.time);
            }
        }

        private void OnGUI()
        {
            TickEggs();

            if (label == null)
            {
                label = new GUIStyle(GUI.skin.label) { fontSize = 16, alignment = TextAnchor.MiddleLeft, normal = { textColor = Color.white } };
                title = new GUIStyle(GUI.skin.label) { fontSize = 24, alignment = TextAnchor.MiddleCenter, normal = { textColor = Color.white } };
            }

            if (!open)
            {
                if (Time.timeScale != 0f && PlayerInRange())
                {
                    int ready = 0;
                    foreach (Egg egg in eggs)
                    {
                        if (egg != null && egg.timer.State == PlotState.Ready)
                            ready++;
                    }
                    string text = ready > 0 ? GameText.T("H: hodowla (jajko gotowe do odbioru!)") : GameText.T("H: hodowla");
                    GUI.Label(new Rect(0, Screen.height * 0.68f, Screen.width, 36f),
                        text, new GUIStyle(title) { fontSize = 22 });
                }
                return;
            }

            DrawWindow();
        }

        private void DrawWindow()
        {
            PartyHolder party = PartyHolder.Current;
            const float width = 760f;
            const float height = 560f;
            var panel = new Rect((Screen.width - width) / 2f, (Screen.height - height) / 2f, width, height);

            Color previous = GUI.color;
            GUI.color = new Color(0f, 0f, 0f, 0.88f);
            GUI.DrawTexture(panel, Texture2D.whiteTexture);
            GUI.color = previous;

            GUI.Label(new Rect(panel.x, panel.y + 8f, panel.width, 36f), GameText.T("Hodowla"), title);
            GUI.Label(new Rect(panel.x + 16f, panel.y + 50f, panel.width - 32f, 24f), GameText.T("Rodzice (kliknij dwóch potworów z drużyny):"), label);

            int count = party != null ? party.Party.Count : 0;
            if (count == 0)
                GUI.Label(new Rect(panel.x + 16f, panel.y + 80f, panel.width - 32f, 24f), GameText.T("Drużyna jest pusta. Najpierw złap potwora."), label);

            for (int i = 0; i < count; i++)
            {
                var button = new Rect(panel.x + 16f + (i % 3) * 204f, panel.y + 80f + (i / 3) * 34f, 196f, 30f);
                bool isSelected = selected.Contains(i);
                GUI.color = isSelected ? new Color(1f, 0.85f, 0.4f) : Color.white;
                if (GUI.Button(button, (i + 1) + ". " + party.Party.Members[i].name))
                {
                    if (isSelected)
                        selected.Remove(i);
                    else
                    {
                        if (selected.Count == 2)
                            selected.RemoveAt(0);
                        selected.Add(i);
                    }
                }
                GUI.color = previous;
            }

            if (GUI.Button(new Rect(panel.x + 16f, panel.y + 154f, panel.width - 32f, 34f),
                    GameText.T("Złóż jajko")))
                LayEgg();

            GUI.Label(new Rect(panel.x + 16f, panel.y + 200f, panel.width - 32f, 24f), GameText.T("Jajka:"), label);
            const int Rows = 5;
            float columnWidth = (panel.width - 32f) / 2f;
            for (int i = 0; i < Slots; i++)
            {
                float x = panel.x + 16f + (i / Rows) * columnWidth;
                float y = panel.y + 228f + (i % Rows) * 44f;
                Egg egg = eggs[i];
                if (egg == null)
                {
                    GUI.Label(new Rect(x, y, columnWidth - 8f, 38f), GameText.F("{0}. puste", i + 1), label);
                }
                else if (egg.timer.State == PlotState.Ready)
                {
                    GUI.Label(new Rect(x, y, columnWidth - 130f, 38f), GameText.F("{0}. wykluło się: {1}", i + 1, egg.child.name), label);
                    if (GUI.Button(new Rect(x + columnWidth - 124f, y + 3f, 116f, 32f), GameText.T("Odbierz")))
                        Collect(i);
                }
                else
                {
                    GUI.Label(new Rect(x, y, columnWidth - 8f, 38f),
                        GameText.F("{0}. jajko, za {1} s", i + 1, Mathf.CeilToInt(egg.timer.SecondsLeft(Time.time))), label);
                }
            }

            GUI.Label(new Rect(panel.x + 16f, panel.yMax - 64f, panel.width - 32f, 28f), status, label);
            GUI.Label(new Rect(panel.x + 16f, panel.yMax - 32f, panel.width - 32f, 24f), GameText.T("H albo Esc: zamknij"), label);
        }
    }
}
