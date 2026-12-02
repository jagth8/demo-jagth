using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Gra
{
    // Sklep: T przy straganie otwiera okno. Za materiały kupujesz mikstury i kule chwytające.
    // Lepsze towary odblokowuje poziom Ognika. Okno zatrzymuje grę.
    public class ShopKeeper : MonoBehaviour
    {
        private const float Range = 3.5f;

        private readonly List<ShopOffer> offers = ShopCatalog.Create();
        private bool open;
        private Vector2 scroll;
        private string status = string.Empty;
        private GUIStyle label;
        private GUIStyle title;
        private GUIStyle prompt;

        public static void EnsureDefault()
        {
            if (FindAnyObjectByType<ShopKeeper>() != null)
                return;

            var root = new GameObject("Sklep");
            root.transform.position = new Vector3(0f, 0f, -9f);

            GameObject stall = GameObject.CreatePrimitive(PrimitiveType.Cube);
            stall.name = "Stragan";
            stall.transform.SetParent(root.transform, false);
            stall.transform.localPosition = new Vector3(0f, 0.6f, 0f);
            stall.transform.localScale = new Vector3(3f, 1.2f, 1.2f);
            stall.AddComponent<ColorTint>().Apply(new Color(0.3f, 0.45f, 0.75f));

            GameObject roof = GameObject.CreatePrimitive(PrimitiveType.Cube);
            roof.name = "Daszek";
            roof.transform.SetParent(root.transform, false);
            roof.transform.localPosition = new Vector3(0f, 2.3f, 0f);
            roof.transform.localScale = new Vector3(3.6f, 0.15f, 1.8f);
            Destroy(roof.GetComponent<Collider>());
            roof.AddComponent<ColorTint>().Apply(new Color(0.9f, 0.8f, 0.3f));

            root.AddComponent<ShopKeeper>();
        }

        private void Update()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard == null)
                return;

            if (open)
            {
                if (keyboard[Key.Escape].wasPressedThisFrame || keyboard[Key.T].wasPressedThisFrame)
                    SetOpen(false);
            }
            else if (keyboard[Key.T].wasPressedThisFrame && Time.timeScale != 0f && PlayerInRange())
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

        private static int OgnikLevel()
        {
            OgnikHolder ognik = OgnikHolder.Current;
            return ognik != null && ognik.Progress != null ? ognik.Progress.Level : 0;
        }

        private void Buy(ShopOffer offer)
        {
            InventoryHolder holder = InventoryHolder.Current;
            if (holder == null)
                return;

            switch (ShopRules.TryBuy(holder.Inventory, offer, OgnikLevel()))
            {
                case ShopResult.Bought:
                    holder.SaveNow();
                    status = GameText.F("Kupiono: {0}.", GameText.Item(offer.resultName));
                    break;
                case ShopResult.LevelTooLow:
                    status = GameText.F("Za niski poziom Ognika (potrzeba {0}).", offer.requiredOgnikLevel);
                    break;
                case ShopResult.MissingMaterials:
                    status = GameText.T("Brakuje materiałów.");
                    break;
                default:
                    status = "Ta oferta jest niepoprawna.";
                    break;
            }
        }

        private static string CostText(ShopOffer offer)
        {
            var parts = new List<string>();
            foreach (ShopCost cost in offer.costs)
                parts.Add(cost.amount + " x " + GameText.Item(cost.itemName));
            return string.Join(", ", parts);
        }

        private void OnGUI()
        {
            if (label == null)
            {
                label = new GUIStyle(GUI.skin.label) { fontSize = 16, alignment = TextAnchor.MiddleLeft, normal = { textColor = Color.white } };
                title = new GUIStyle(GUI.skin.label) { fontSize = 24, alignment = TextAnchor.MiddleCenter, normal = { textColor = Color.white } };
                prompt = new GUIStyle(GUI.skin.label) { fontSize = 22, alignment = TextAnchor.MiddleCenter, normal = { textColor = Color.white } };
            }

            if (!open)
            {
                if (Time.timeScale != 0f && PlayerInRange())
                    GUI.Label(new Rect(0, Screen.height * 0.68f, Screen.width, 36f), GameText.T("T: sklep"), prompt);
                return;
            }

            const float width = 700f;
            const float height = 480f;
            var panel = new Rect((Screen.width - width) / 2f, (Screen.height - height) / 2f, width, height);

            Color previous = GUI.color;
            GUI.color = new Color(0f, 0f, 0f, 0.88f);
            GUI.DrawTexture(panel, Texture2D.whiteTexture);
            GUI.color = previous;

            int level = OgnikLevel();
            GUI.Label(new Rect(panel.x, panel.y + 8f, panel.width, 36f), GameText.T("Sklep"), title);
            GUI.Label(new Rect(panel.x + 16f, panel.y + 46f, panel.width - 32f, 24f), GameText.F("Poziom Ognika: {0} (wyższy odblokowuje lepsze towary)", level), label);

            var view = new Rect(panel.x + 10f, panel.y + 78f, panel.width - 20f, panel.height - 78f - 76f);
            var content = new Rect(0f, 0f, view.width - 20f, offers.Count * 64f);
            scroll = GUI.BeginScrollView(view, scroll, content);
            for (int i = 0; i < offers.Count; i++)
            {
                ShopOffer offer = offers[i];
                float y = i * 64f;
                bool unlocked = level >= offer.requiredOgnikLevel;

                GUI.Label(new Rect(6f, y, content.width - 150f, 26f),
                    GameText.Item(offer.resultName) + (unlocked ? string.Empty : "  " + GameText.F("(poziom Ognika {0})", offer.requiredOgnikLevel)), label);
                GUI.Label(new Rect(6f, y + 26f, content.width - 150f, 26f), GameText.F("Koszt: {0}", CostText(offer)), label);

                GUI.enabled = unlocked;
                if (GUI.Button(new Rect(content.width - 130f, y + 10f, 120f, 36f), GameText.T("Kup")))
                    Buy(offer);
                GUI.enabled = true;
            }
            GUI.EndScrollView();

            GUI.Label(new Rect(panel.x + 16f, panel.yMax - 66f, panel.width - 32f, 28f), status, label);
            GUI.Label(new Rect(panel.x + 16f, panel.yMax - 34f, panel.width - 32f, 24f), GameText.T("T albo Esc: zamknij. Kupione rzeczy znajdziesz w plecaku (I)."), label);
        }
    }
}
