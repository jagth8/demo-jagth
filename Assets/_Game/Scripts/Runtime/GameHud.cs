using UnityEngine;

namespace Gra
{
    // Prosty HUD (IMGUI): drużyna, podpowiedź „Złap”, pasek życia ostatnio trafionego potwora i komunikaty.
    public class GameHud : MonoBehaviour
    {
        private GUIStyle label;
        private GUIStyle prompt;
        private PlayerController player;

        private void Start()
        {
            player = FindAnyObjectByType<PlayerController>();
        }

        private void EnsureStyles()
        {
            if (label != null)
                return;

            label = new GUIStyle(GUI.skin.label) { fontSize = 16, normal = { textColor = Color.white } };
            prompt = new GUIStyle(GUI.skin.label) { fontSize = 22, alignment = TextAnchor.MiddleCenter, normal = { textColor = new Color(1f, 0.9f, 0.4f) } };
        }

        private void DrawAllyBar(Ally ally)
        {
            float width = 260f;
            float x = (Screen.width - width) / 2f;
            float y = Screen.height - 60f;
            GUI.Label(new Rect(x, y - 28f, width, 26), ally.DisplayName + "  " + ally.Health.Hp + "/" + ally.Health.MaxHp, label);
            Color previous = GUI.color;
            GUI.color = new Color(0f, 0f, 0f, 0.6f);
            GUI.DrawTexture(new Rect(x, y, width, 12), Texture2D.whiteTexture);
            GUI.color = new Color(0.3f, 0.7f, 1f);
            GUI.DrawTexture(new Rect(x, y, width * Mathf.Clamp01(ally.Health.Fraction), 12), Texture2D.whiteTexture);
            GUI.color = previous;
        }

        private void OnGUI()
        {
            EnsureStyles();
            PartyHolder holder = PartyHolder.Current;

            string controls = "Strzałki: ruch   Q/E: obrót kamery   Kółko: zoom   Enter: atak   Spacja: przewrotka   F: rzuć kulę   V: zmień kulę   1–6: wypuść potwora (Z: skok)   I: plecak   E: Ognik   F8: język   F9/F10: wyczyść drużynę/materiały";
            GUI.Label(new Rect(12, 8, Screen.width - 24, 26), GameText.T(controls), label);

            if (holder != null)
            {
                Party party = holder.Party;
                GUI.Label(new Rect(12, 36, 400, 26), GameText.F("Drużyna ({0}/{1})", party.Count, party.Capacity), label);
                for (int i = 0; i < party.Members.Count; i++)
                    GUI.Label(new Rect(24, 62 + i * 24, 400, 24), (i + 1) + ". " + party.Members[i].name, label);

                if (Time.time - holder.LastMessageTime < 3f)
                    GUI.Label(new Rect(0, Screen.height * 0.25f, Screen.width, 40), holder.LastMessage, prompt);
            }

            InventoryHolder bag = InventoryHolder.Current;
            if (bag != null)
            {
                if (Time.time - bag.LastMessageTime < 3f)
                    GUI.Label(new Rect(0, Screen.height * 0.25f + 40f, Screen.width, 40), bag.LastMessage, prompt);
            }

            if (player == null)
                return;

            if (player.NearestCapturable != null)
            {
                PartyHolder ballHolder = PartyHolder.Current;
                string ballText = "";
                if (ballHolder != null)
                    ballText = " — " + GameText.F("{0} x{1}, szansa {2}% (V: zmień kulę)", GameText.T(ballHolder.SelectedBall.Name),
                        ballHolder.BallCount(ballHolder.SelectedBall), Mathf.RoundToInt(ballHolder.ChanceFor(player.NearestCapturable)));
                GUI.Label(new Rect(0, Screen.height - 120, Screen.width, 40),
                    GameText.F("[F]: rzuć kulę w {0}", player.NearestCapturable.DisplayName) + ballText, prompt);
            }

            if (holder != null && holder.ActiveAlly != null)
                DrawAllyBar(holder.ActiveAlly);

            Monster target = Monster.LastHit;
            if (target != null && !target.IsHidden && Time.time - Monster.LastHitTime < 4f)
            {
                float width = 260f;
                float x = (Screen.width - width) / 2f;
                GUI.Label(new Rect(x, 40, width, 26), target.DisplayName + "  " + target.Health.Hp + "/" + target.Health.MaxHp, label);
                Color previous = GUI.color;
                GUI.color = new Color(0f, 0f, 0f, 0.6f);
                GUI.DrawTexture(new Rect(x, 68, width, 12), Texture2D.whiteTexture);
                GUI.color = target.CanBeCaptured ? new Color(1f, 0.85f, 0.2f) : new Color(0.3f, 0.9f, 0.3f);
                GUI.DrawTexture(new Rect(x, 68, width * Mathf.Clamp01(target.Health.Fraction), 12), Texture2D.whiteTexture);
                GUI.color = previous;
            }
        }
    }
}
