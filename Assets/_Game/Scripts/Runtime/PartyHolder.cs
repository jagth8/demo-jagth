using System;
using System.IO;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Gra
{
    // Drużyna gracza w scenie: wczytuje i zapisuje listę złapanych potworów i obsługuje łapanie.
    // F9 czyści drużynę (do testów).
    public class PartyHolder : MonoBehaviour
    {
        public static PartyHolder Current { get; private set; }

        [SerializeField, Min(1)] private int capacity = 6;
        [Tooltip("Rodzaje potworów, które mogą trafić do drużyny. Po ID z tej listy wypuszczany jest właściwy potwór.")]
        [SerializeField] private MonsterDefinition[] catalog = new MonsterDefinition[0];
        [SerializeField, Min(0f)] private float downedCooldown = 5f;
        [Tooltip("Zapisuje drużynę do pliku (Application.persistentDataPath), więc przetrwa wyłączenie gry.")]
        [SerializeField] private bool saveToFile = true;

        private readonly System.Random random = new System.Random();

        private Ally ally;
        private float summonBlockedUntil;
        private int summonedIndex = -1;
        private int selectedBall;

        public Party Party { get; private set; }
        public Ally ActiveAlly { get { return ally; } }
        public string LastMessage { get; private set; } = string.Empty;
        public float LastMessageTime { get; private set; } = -100f;

        private string FilePath
        {
            get { return Path.Combine(Application.persistentDataPath, "gra_druzyna.json"); }
        }

        private void Awake()
        {
            Current = this;
            Party = Load();

            // Stare sceny mogą nie mieć ekwipunku i plecaka, więc dodajemy je same, żeby łup zawsze działał.
            if (FindAnyObjectByType<InventoryHolder>() == null)
                gameObject.AddComponent<InventoryHolder>();
            if (FindAnyObjectByType<BackpackWindow>() == null)
                gameObject.AddComponent<BackpackWindow>();
            if (FindAnyObjectByType<StatueBridge>() == null)
                gameObject.AddComponent<StatueBridge>();
            if (FindAnyObjectByType<OgnikHolder>() == null)
                OgnikHolder.Create(new Vector3(3f, 1.2f, -3f));
            FarmPlot.EnsureDefaultPlots();
            BreedingFarm.EnsureDefault();
            ShopKeeper.EnsureDefault();
        }

        private void Start()
        {
            // Na start demo: jeśli nie masz żadnej kuli, dostajesz 5 podstawowych, żeby dało się łapać.
            InventoryHolder inventory = InventoryHolder.Current;
            if (inventory == null)
                return;

            foreach (CatchBall ball in CatchBalls.All)
            {
                if (inventory.Inventory.Count(ball.ItemId) > 0)
                    return;
            }

            inventory.GiveStarterItem(CatchBalls.Basic.ItemId, CatchBalls.Basic.Name, 5);
        }

        private void OnDestroy()
        {
            if (Current == this)
                Current = null;
        }

        private void Update()
        {
            Keyboard keyboard = Keyboard.current;
            UpdateAlly(keyboard);

            Gamepad ballPad = Gamepad.current;
            if (Time.timeScale != 0f && ((keyboard != null && keyboard[Key.V].wasPressedThisFrame)
                                         || (ballPad != null && ballPad.rightShoulder.wasPressedThisFrame)))
                CycleBall();

            if (keyboard != null && keyboard[Key.F8].wasPressedThisFrame)
            {
                GameText.Cycle();
                Say(GameText.F("Język: {0}", GameText.LanguageName));
            }

            if (keyboard != null && keyboard[Key.F9].wasPressedThisFrame)
            {
                Recall();
                Party.Clear();
                Save();
                Say(GameText.T("Drużyna wyczyszczona."));
            }
        }

        private void UpdateAlly(Keyboard keyboard)
        {
            if (Time.timeScale == 0f)
                return;

            if (ally != null && ally.IsDefeated)
            {
                Recall();
                summonBlockedUntil = Time.time + downedCooldown;
                Say(GameText.T("Potwór stracił przytomność. Wróci za chwilę."));
                return;
            }

            if (keyboard != null)
            {
                for (int i = 0; i < Party.Capacity && i < 6; i++)
                {
                    if (keyboard[(Key)((int)Key.Digit1 + i)].wasPressedThisFrame)
                        ToggleAlly(i);
                }
            }

            Gamepad pad = Gamepad.current;
            if (pad != null && pad.dpad.up.wasPressedThisFrame)
                ToggleAlly(0);
        }

        // Wypuszcza potwora z miejsca index drużyny. Ten sam klawisz (albo inny, gdy już ktoś jest na polu) go chowa.
        private void ToggleAlly(int index)
        {
            if (ally != null)
            {
                bool same = index == summonedIndex;
                Recall();
                if (same)
                    return;
            }

            if (index >= Party.Count)
            {
                Say(GameText.T("Nie masz potwora na tym miejscu drużyny."));
                return;
            }

            if (Time.time < summonBlockedUntil)
            {
                Say(GameText.T("Potwór jeszcze odpoczywa."));
                return;
            }

            PlayerController player = FindAnyObjectByType<PlayerController>();
            ThirdPersonCamera rig = FindAnyObjectByType<ThirdPersonCamera>();
            if (player == null)
                return;

            PartyMember member = Party.Members[index];
            Vector3 position = player.transform.position + player.transform.forward * 1.8f;
            ally = Ally.Spawn(FindDefinition(member.monsterId), position, player.transform.eulerAngles.y, rig);
            summonedIndex = index;
            player.InputEnabled = false;
            if (rig != null)
                rig.SetTarget(ally.transform);
            Say(GameText.F("Wypuszczono: {0}. Klawisz {1} go chowa.", member.name, index + 1));
        }

        private void Recall()
        {
            if (ally != null)
                Destroy(ally.gameObject);
            ally = null;
            summonedIndex = -1;

            PlayerController player = FindAnyObjectByType<PlayerController>();
            ThirdPersonCamera rig = FindAnyObjectByType<ThirdPersonCamera>();
            if (player != null)
            {
                player.InputEnabled = true;
                if (rig != null)
                    rig.SetTarget(player.transform);
            }
        }

        private MonsterDefinition FindDefinition(string id)
        {
            if (catalog != null)
            {
                foreach (MonsterDefinition candidate in catalog)
                {
                    if (candidate != null && candidate.Id == id)
                        return candidate;
                }
            }
            return null;
        }

        public CatchBall SelectedBall { get { return CatchBalls.All[selectedBall]; } }

        public int BallCount(CatchBall ball)
        {
            InventoryHolder holder = InventoryHolder.Current;
            return holder != null && ball != null ? holder.Inventory.Count(ball.ItemId) : 0;
        }

        public float ChanceFor(Monster monster)
        {
            if (monster == null || monster.Health == null)
                return 0f;
            return CatchBalls.ChancePercent(monster.Health.Hp, monster.Health.MaxHp, monster.CatchRate, SelectedBall);
        }

        public void CycleBall()
        {
            selectedBall = (selectedBall + 1) % CatchBalls.All.Length;
            Say(GameText.F("Wybrana kula: {0} (masz {1}).", GameText.T(SelectedBall.Name), BallCount(SelectedBall)));
        }

        // Rzuca wybraną kulę w potwora (w walce i poza nią). Kula znika niezależnie od wyniku.
        public CaptureOutcome TryThrowBall(Monster monster)
        {
            InventoryHolder inventory = InventoryHolder.Current;
            if (monster == null || monster.IsHidden || inventory == null)
                return CaptureOutcome.Failed;

            CatchBall ball = SelectedBall;
            if (Party.IsFull)
            {
                Say(GameText.T("Drużyna jest pełna (F9 ją czyści)."));
                return CaptureOutcome.PartyFull;
            }

            if (BallCount(ball) <= 0)
            {
                Say(GameText.F("Nie masz kuli: {0}. V zmienia kulę, sklep (T) je sprzedaje.", GameText.T(ball.Name)));
                return CaptureOutcome.Failed;
            }

            float chance = ChanceFor(monster);
            inventory.TrySpend(ball.ItemId, 1);
            CaptureOutcome outcome = CatchBalls.Throw(Party, monster.Id, monster.DisplayName,
                monster.Health.Hp, monster.Health.MaxHp, monster.CatchRate, ball, max => random.Next(max));

            if (outcome == CaptureOutcome.Captured)
            {
                monster.OnCaptured();
                Save();
                Say(GameText.F("Złapano: {0}! ({1})", monster.DisplayName, GameText.T(ball.Name)));
            }
            else
            {
                Say(GameText.F("{0} wyrwał się z kuli (szansa była {1}%).", monster.DisplayName, Mathf.RoundToInt(chance)));
            }
            return outcome;
        }

        // Dodaje wyklutego potwora do drużyny. Fałsz, gdy drużyna jest pełna.
        public bool TryAddMember(PartyMember member)
        {
            if (member == null || !Party.Add(member))
                return false;

            Save();
            Say(GameText.F("Wykluł się: {0}!", member.name));
            return true;
        }

        private void Say(string message)
        {
            LastMessage = message;
            LastMessageTime = Time.time;
        }

        private Party Load()
        {
            if (saveToFile)
            {
                try
                {
                    if (File.Exists(FilePath))
                        return Party.FromSave(JsonUtility.FromJson<PartySave>(File.ReadAllText(FilePath)), capacity);
                }
                catch (Exception exception)
                {
                    Debug.LogWarning("Gra: nie udało się wczytać drużyny: " + exception.Message);
                }
            }
            return new Party(capacity);
        }

        private void Save()
        {
            if (!saveToFile)
                return;

            try
            {
                File.WriteAllText(FilePath, JsonUtility.ToJson(Party.ToSave()));
            }
            catch (Exception exception)
            {
                Debug.LogWarning("Gra: nie udało się zapisać drużyny: " + exception.Message);
            }
        }
    }
}
