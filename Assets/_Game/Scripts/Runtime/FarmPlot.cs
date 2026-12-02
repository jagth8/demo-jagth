using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Gra
{
    // Pole uprawne: R przy polu sadzi sadzonkę (kosztuje 2 sztuki materiału). Uprawa rośnie, a gdy dojrzeje,
    // to skała albo drzewo, które rozbija wypuszczony potwór i daje więcej materiału, niż kosztowała sadzonka.
    public class FarmPlot : MonoBehaviour
    {
        private const float Range = 2.6f;

        [SerializeField] private bool tree = true;
        [SerializeField] private float growSeconds = 30f;
        [SerializeField, Min(1)] private int cost = 2;
        [SerializeField, Min(1)] private int yieldMin = 3;
        [SerializeField, Min(1)] private int yieldMax = 6;

        private FarmPlotLogic logic;
        private GameObject crop;
        private System.Random random = new System.Random();
        private GUIStyle prompt;

        private string ItemId { get { return tree ? "drewno" : "kamien"; } }
        private string ItemName { get { return tree ? "Drewno" : "Kamień"; } }

        public static FarmPlot Create(Vector3 position, bool isTree)
        {
            var root = new GameObject(isTree ? "Pole uprawne (drewno)" : "Pole uprawne (kamień)");
            root.transform.position = position;

            GameObject soil = GameObject.CreatePrimitive(PrimitiveType.Cube);
            soil.name = "Ziemia";
            soil.transform.SetParent(root.transform, false);
            soil.transform.localPosition = new Vector3(0f, 0.05f, 0f);
            soil.transform.localScale = new Vector3(3f, 0.1f, 3f);
            Destroy(soil.GetComponent<Collider>());
            Tint(soil, new Color(0.38f, 0.24f, 0.13f));

            FarmPlot plot = root.AddComponent<FarmPlot>();
            plot.tree = isTree;
            return plot;
        }

        // Dla starych scen bez pól: dwa pola (drewno i kamień) obok wioski.
        public static void EnsureDefaultPlots()
        {
            if (FindAnyObjectByType<FarmPlot>() != null)
                return;

            Create(new Vector3(8f, 0f, -3f), true);
            Create(new Vector3(12f, 0f, -3f), false);
        }

        private void Awake()
        {
            logic = new FarmPlotLogic(growSeconds);
        }

        private void Update()
        {
            if (Time.timeScale == 0f)
                return;

            if (logic.State == PlotState.Growing)
            {
                if (logic.Update(Time.time))
                    BecomeReady();
                else if (crop != null)
                    crop.transform.localScale = FullScale * Mathf.Lerp(0.25f, 1f, logic.Progress(Time.time));
            }

            Keyboard keyboard = Keyboard.current;
            if (logic.State == PlotState.Empty && keyboard != null && keyboard[Key.R].wasPressedThisFrame && PlayerInRange())
                TryPlant();
        }

        private Vector3 FullScale { get { return tree ? Vector3.one : new Vector3(1.5f, 1.1f, 1.3f); } }

        private bool PlayerInRange()
        {
            PlayerController player = FindAnyObjectByType<PlayerController>();
            if (player == null)
                return false;

            Vector3 offset = player.transform.position - transform.position;
            offset.y = 0f;
            return offset.magnitude <= Range;
        }

        private void TryPlant()
        {
            InventoryHolder inventory = InventoryHolder.Current;
            if (inventory == null)
                return;

            if (!inventory.TrySpend(ItemId, cost))
            {
                inventory.Notify(GameText.F("Za mało materiału na sadzonkę: potrzeba {0} x {1}.", cost, GameText.T(ItemName)));
                return;
            }

            logic.Plant(Time.time);
            BuildCrop();
            inventory.Notify(GameText.T("Zasadzono. Poczekaj, aż dojrzeje."));
            if (logic.State == PlotState.Ready)
                BecomeReady();
        }

        private void BuildCrop()
        {
            if (tree)
            {
                crop = new GameObject("Uprawa (drzewo)");
                GameObject trunk = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                trunk.transform.SetParent(crop.transform, false);
                trunk.transform.localPosition = new Vector3(0f, 1f, 0f);
                trunk.transform.localScale = new Vector3(0.5f, 1f, 0.5f);
                Tint(trunk, new Color(0.45f, 0.3f, 0.15f));
                GameObject crown = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                crown.transform.SetParent(crop.transform, false);
                crown.transform.localPosition = new Vector3(0f, 2.6f, 0f);
                crown.transform.localScale = new Vector3(2f, 2f, 2f);
                Tint(crown, new Color(0.2f, 0.55f, 0.2f));
            }
            else
            {
                crop = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                crop.name = "Uprawa (skała)";
                Tint(crop, new Color(0.55f, 0.55f, 0.58f));
            }

            foreach (Collider colliderComponent in crop.GetComponentsInChildren<Collider>())
                Destroy(colliderComponent);

            crop.transform.SetParent(transform, false);
            crop.transform.localPosition = new Vector3(0f, tree ? 0f : 0.55f, 0f);
            crop.transform.localScale = FullScale * 0.25f;
        }

        private void BecomeReady()
        {
            if (crop == null)
                return;

            crop.transform.localScale = FullScale;
            if (tree)
            {
                var capsule = crop.AddComponent<CapsuleCollider>();
                capsule.center = new Vector3(0f, 1.5f, 0f);
                capsule.height = 3f;
                capsule.radius = 0.7f;
            }
            else
            {
                crop.AddComponent<SphereCollider>();
            }

            var drops = new List<DropEntry>
            {
                new DropEntry { itemId = ItemId, itemName = ItemName, minAmount = yieldMin, maxAmount = System.Math.Max(yieldMin, yieldMax), chancePercent = 100f }
            };
            Breakable breakable = crop.AddComponent<Breakable>();
            breakable.Configure(drops, false);
            breakable.Smashed += OnSmashed;
        }

        private void OnSmashed()
        {
            if (crop != null)
                Destroy(crop);
            crop = null;
            logic.Clear();
        }

        private void OnGUI()
        {
            if (logic == null || !PlayerInRange() || Time.timeScale == 0f)
                return;

            string text;
            switch (logic.State)
            {
                case PlotState.Empty:
                    text = GameText.F("R: zasadź ({0} x {1})", cost, GameText.T(ItemName));
                    break;
                case PlotState.Growing:
                    text = GameText.F("Rośnie… {0} s", Mathf.CeilToInt(logic.SecondsLeft(Time.time)));
                    break;
                default:
                    text = GameText.T("Dojrzałe! Rozbij to wypuszczonym potworem (Enter).");
                    break;
            }

            if (prompt == null)
                prompt = new GUIStyle(GUI.skin.label) { fontSize = 22, alignment = TextAnchor.MiddleCenter, normal = { textColor = Color.white } };
            GUI.Label(new Rect(0, Screen.height * 0.68f, Screen.width, 36f), text, prompt);
        }

        private static void Tint(GameObject target, Color color)
        {
            target.AddComponent<ColorTint>().Apply(color);
        }
    }
}
