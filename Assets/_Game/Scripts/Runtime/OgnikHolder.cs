using System;
using System.IO;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Gra
{
    // Ognik w wiosce: świetlisty duch, któremu oddajesz fragmenty potworów. E blisko niego otwiera okno.
    // Im wyższy poziom, tym większa szansa na bonusowy fragment z potworów. F11 zeruje Ognika (do testów).
    public class OgnikHolder : MonoBehaviour
    {
        public static OgnikHolder Current { get; private set; }

        [SerializeField, Min(1f)] private float interactRange = 3.5f;
        [SerializeField] private bool saveToFile = true;
        [SerializeField] private Color glowColor = new Color(0.4f, 0.9f, 1f);

        public OgnikProgress Progress { get; private set; }

        private PlayerController player;
        private Vector3 basePosition;
        private bool open;
        private string message = string.Empty;
        private GUIStyle title;
        private GUIStyle text;
        private GUIStyle prompt;

        private string FilePath
        {
            get { return Path.Combine(Application.persistentDataPath, "gra_ognik.json"); }
        }

        // Tworzy Ognika (kula) w podanym miejscu.
        public static OgnikHolder Create(Vector3 position)
        {
            GameObject body = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            body.name = "Ognik";
            body.transform.position = position;
            body.transform.localScale = new Vector3(0.7f, 0.7f, 0.7f);
            Collider bodyCollider = body.GetComponent<Collider>();
            if (bodyCollider != null)
                UnityEngine.Object.DestroyImmediate(bodyCollider);
            return body.AddComponent<OgnikHolder>();
        }

        private void Awake()
        {
            Current = this;
            Progress = Load();
            basePosition = transform.position;

            Renderer rendererComponent = GetComponent<Renderer>();
            if (rendererComponent != null)
                rendererComponent.material.color = glowColor;
        }

        private void Start()
        {
            player = FindAnyObjectByType<PlayerController>();
        }

        private void OnDestroy()
        {
            if (Current == this)
                Current = null;
            if (open)
                Time.timeScale = 1f;
        }

        private bool IsPlayerNear
        {
            get
            {
                if (player == null)
                    return false;
                Vector3 delta = player.transform.position - basePosition;
                delta.y = 0f;
                return delta.sqrMagnitude <= interactRange * interactRange;
            }
        }

        private void Update()
        {
            if (!open)
                transform.position = basePosition + Vector3.up * (Mathf.Sin(Time.time * 2f) * 0.15f);

            Keyboard keyboard = Keyboard.current;
            if (keyboard == null)
                return;

            if (keyboard[Key.F11].wasPressedThisFrame)
            {
                Progress = new OgnikProgress();
                Save();
                message = GameText.T("Ognik wyzerowany.");
            }

            if (open && (keyboard[Key.E].wasPressedThisFrame || keyboard[Key.Escape].wasPressedThisFrame))
                SetOpen(false);
            else if (!open && Time.timeScale != 0f && IsPlayerNear && keyboard[Key.E].wasPressedThisFrame)
                SetOpen(true);
        }

        private void SetOpen(bool value)
        {
            open = value;
            Time.timeScale = value ? 0f : 1f;
            if (value)
                message = string.Empty;
        }

        private void EnsureStyles()
        {
            if (title != null)
                return;

            title = new GUIStyle(GUI.skin.label) { fontSize = 24, alignment = TextAnchor.MiddleCenter, normal = { textColor = Color.white } };
            text = new GUIStyle(GUI.skin.label) { fontSize = 16, wordWrap = true, normal = { textColor = Color.white } };
            prompt = new GUIStyle(GUI.skin.label) { fontSize = 22, alignment = TextAnchor.MiddleCenter, normal = { textColor = new Color(0.6f, 0.95f, 1f) } };
        }

        private void OnGUI()
        {
            EnsureStyles();

            if (!open)
            {
                if (IsPlayerNear && Time.timeScale != 0f)
                    GUI.Label(new Rect(0, Screen.height - 170, Screen.width, 40), GameText.T("Naciśnij [E]: Porozmawiaj z Ognikiem"), prompt);
                return;
            }

            var panel = new Rect((Screen.width - 520f) / 2f, (Screen.height - 420f) / 2f, 520f, 420f);
            Color previous = GUI.color;
            GUI.color = new Color(0f, 0f, 0f, 0.88f);
            GUI.DrawTexture(panel, Texture2D.whiteTexture);
            GUI.color = previous;

            int level = Progress.Level;
            GUI.Label(new Rect(panel.x, panel.y + 8f, panel.width, 36f), GameText.F("Ognik — poziom {0}", level) + (level >= OgnikProgress.MaxLevel ? GameText.T(" (maks.)") : ""), title);

            float x = panel.x + 20f;
            float width = panel.width - 40f;
            float y = panel.y + 56f;

            string progressText = level >= OgnikProgress.MaxLevel
                ? GameText.F("Punkty: {0}", Progress.Points)
                : GameText.F("Punkty: {0}   Do następnego poziomu: {1}", Progress.Points, Progress.PointsToNextLevel);
            GUI.Label(new Rect(x, y, width, 26f), progressText, text);
            y += 30f;

            GUI.Label(new Rect(x, y, width, 52f),
                GameText.F("Szansa na bonusowy fragment z potwora: {0}% (10% + 3% za każdy poziom).", Progress.BonusFragmentChancePercent), text);
            y += 56f;

            int fragments = 0;
            int points = 0;
            InventoryHolder holder = InventoryHolder.Current;
            if (holder != null)
            {
                foreach (ItemStack stack in holder.Inventory.Stacks)
                {
                    int rank;
                    if (FragmentRanks.TryGetRank(stack.itemId, out rank) && stack.amount > 0)
                    {
                        fragments += stack.amount;
                        points += stack.amount * OgnikProgress.PointsForFragment(rank);
                    }
                }
            }

            GUI.Label(new Rect(x, y, width, 52f),
                fragments > 0
                    ? GameText.F("W plecaku masz {0} fragmentów, warte {1} punktów (ranga r = r punktów).", fragments, points)
                    : GameText.T("W plecaku nie masz fragmentów potworów."), text);
            y += 60f;

            GUI.enabled = fragments > 0;
            if (GUI.Button(new Rect(x, y, width, 44f), GameText.T("Oddaj wszystkie fragmenty")))
                Feed();
            GUI.enabled = true;
            y += 54f;

            if (!string.IsNullOrEmpty(message))
                GUI.Label(new Rect(x, y, width, 52f), message, text);

            GUI.Label(new Rect(panel.x, panel.yMax - 30f, panel.width, 24f), GameText.T("E albo Esc: zamknij"), text);
        }

        private void Feed()
        {
            InventoryHolder holder = InventoryHolder.Current;
            if (holder == null)
                return;

            int levelBefore = Progress.Level;
            int fragments;
            int added = Progress.Feed(holder.Inventory, out fragments);
            holder.SaveNow();
            Save();

            message = GameText.F("Oddano {0} fragmentów: +{1} punktów.", fragments, added)
                      + (Progress.Level > levelBefore ? " " + GameText.F("Ognik awansował na poziom {0}!", Progress.Level) : string.Empty);
        }

        private OgnikProgress Load()
        {
            if (saveToFile)
            {
                try
                {
                    if (File.Exists(FilePath))
                        return OgnikProgress.FromSave(JsonUtility.FromJson<OgnikSave>(File.ReadAllText(FilePath)));
                }
                catch (Exception exception)
                {
                    Debug.LogWarning("Gra: nie udało się wczytać Ognika: " + exception.Message);
                }
            }
            return new OgnikProgress();
        }

        private void Save()
        {
            if (!saveToFile)
                return;

            try
            {
                File.WriteAllText(FilePath, JsonUtility.ToJson(Progress.ToSave()));
            }
            catch (Exception exception)
            {
                Debug.LogWarning("Gra: nie udało się zapisać Ognika: " + exception.Message);
            }
        }
    }
}
