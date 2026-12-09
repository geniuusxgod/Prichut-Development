using System;
using UnityEngine;

namespace Prichut.Resort.Game
{
    // Jediny MonoBehaviour, ktory vlastni ResortSession. Tika simulaciu, synchronizuje HUD
    // (GameState z PRIH-12) a sklada obrazovky S1-S5/S9.
    public sealed class ResortGameController : MonoBehaviour
    {
        public ResortSession Session { get; private set; }
        public ResortConfig Config { get; private set; }
        public RectTransform GameLayer { get; private set; }
        public RectTransform ModalLayer { get; private set; }
        public IslandView Island { get; private set; }
        public ToastView Toasts { get; private set; }
        public SettingsPanel Settings { get; private set; }

        private GameState hudState;
        private LoadOutcome loadOutcome;

        public SaveStore Store { get; private set; }

        public event Action<BuildingId?> SelectionChanged;
        public event Action<BuildingId> WorkerAllocationRequested;
        public event Action<BuildingId> UpgradeRequested;
        public event Action<BuildingId, bool> AreaUnlockRequested;
        public BuildingId? SelectedBuilding { get; private set; }

        private void Awake()
        {
            Config = ResortConfig.CreateDefault();
            Store = new SaveStore();
            ResortProgress saved = Store.Load(Config, out loadOutcome);
            Session = new ResortSession(Config, saved);
            Session.PauseAfterLoad();
            hudState = FindAnyObjectByType<GameState>();
        }

        private void Start()
        {
            GameLayer = UiKit.CreateCanvas("GameCanvas", 90);
            ModalLayer = UiKit.CreateCanvas("ModalCanvas", 120);
            HudStyler.Apply();
            Session.Changed += SyncHud;
            Session.EventRaised += OnResortEvent;
            SyncHud();
            CreateViews();
            if (loadOutcome == LoadOutcome.Corrupted && Toasts != null)
                Toasts.Show("Your save could not be read, so a new resort was started.", ToastKind.Info);
            if (loadOutcome == LoadOutcome.RestoredBackup && Toasts != null)
                Toasts.Show("Your last save was damaged. The previous one was restored.", ToastKind.Info);
        }

        // Appka ide na pozadie alebo sa zatvara: vlna sa pauzne (nic nebezi offline) a stav sa ulozi.
        private void OnApplicationPause(bool paused)
        {
            if (paused) PauseAndSave();
        }

        private void OnApplicationFocus(bool focused)
        {
            if (!focused && Application.isMobilePlatform) PauseAndSave();
        }

        private void OnApplicationQuit()
        {
            PauseAndSave();
        }

        public void PauseAndSave()
        {
            if (Session == null) return;
            Session.Pause();
            SaveNow();
        }

        public void SaveNow()
        {
            Store.Save(Session.State);
        }

        private void OnDestroy()
        {
            if (Session == null) return;
            Session.Changed -= SyncHud;
            Session.EventRaised -= OnResortEvent;
        }

        private void Update()
        {
            Session.Tick(Time.deltaTime);
        }

        public T AddView<T>(Transform parent = null) where T : GameView
        {
            var go = new GameObject(typeof(T).Name, typeof(RectTransform));
            go.transform.SetParent(parent != null ? parent : transform, false);
            var view = go.AddComponent<T>();
            view.Bind(this);
            return view;
        }

        private void CreateViews()
        {
            Island = AddView<IslandView>();
            AddView<GuestCrowdView>();
            AddView<ForecastPanel>(GameLayer);
            AddView<NeedsPanel>(GameLayer);
            AddView<StartWaveButton>(GameLayer);
            AddView<BuildingInfoWindow>(GameLayer);
            Toasts = AddView<ToastView>(GameLayer);
            AddView<RushPrompt>(GameLayer);
            AddView<HintView>(GameLayer);
            AddView<WorkerAllocationSheet>(ModalLayer);
            AddView<WaveCompleteScreen>(ModalLayer);
            AddView<UpgradeSheet>(ModalLayer);
            AddView<AreaUnlockScreen>(ModalLayer);
            AddView<CoinBurst>(ModalLayer);
            AddView<PauseControl>(ModalLayer);
            Settings = AddView<SettingsPanel>(ModalLayer);
            gameObject.AddComponent<MusicPlayer>();
            AddView<SoundEffects>();
        }

        // S3 sa otvara z S1 (priprava) aj z S2 (pocas vlny), jedna obrazovka, dva vstupy.
        public void RequestWorkerAllocation(BuildingId context)
        {
            if (!Session.CanMoveWorker) return;
            WorkerAllocationRequested?.Invoke(context);
        }

        // S5 zo S1: upgrade sa ponuka len medzi vlnami (pocas vlny tlacidlo vobec nie je).
        public void RequestUpgrade(BuildingId building)
        {
            if (!WavePhaseRules.CanUpgrade(Session.Phase)) return;
            UpgradeRequested?.Invoke(building);
        }

        // Tuk na dostupne stavenisko v AWAITING_WAVE otvori S9 znova.
        public void RequestAreaUnlock(BuildingId area)
        {
            if (Session.Phase != WavePhase.AwaitingWave) return;
            if (Session.AreaStateOf(area) == AreaState.Locked)
            {
                if (Toasts != null) Toasts.Show(ResortCatalog.BuildingName(area) + " opens after Wave " + Session.GateWave(area), ToastKind.Info);
                return;
            }
            AreaUnlockRequested?.Invoke(area, false);
        }

        // Po S5 sa pokracuje na S1 (AWAITING_WAVE).
        // S9 sa vklini medzi S5 a navrat na S1, ked je prave splneny gate (Pool po W3, Bungalows po W6).
        public void ContinueAfterUpgradeStep()
        {
            BuildingId? offer = Session.PendingAreaOffer;
            if (offer.HasValue && AreaUnlockRequested != null)
            {
                AreaUnlockRequested.Invoke(offer.Value, true);
                return;
            }
            Session.FinishUpgradeStep();
        }

        public void Select(BuildingId? building)
        {
            if (SelectedBuilding == building) return;
            SelectedBuilding = building;
            SelectionChanged?.Invoke(building);
        }

        // HUD cita hodnoty z jedneho GameState; zdrojom pravdy je ResortSession.
        // Po vlne sa kamera vrati na cely ostrov (vysledok patri celemu rezortu).
        private void OnResortEvent(ResortEvent e)
        {
            // Automaticke ulozenie po kazdom uzavretom kroku: vysledok vlny, odmena, nakup, navrat do pripravy.
            if (ShouldAutosave(e)) SaveNow();

            if (e.type == ResortEventType.PhaseChanged &&
                (Session.Phase == WavePhase.WaveComplete || Session.Phase == WavePhase.WavePaused))
                Select(null);
        }

        public static bool ShouldAutosave(ResortEvent e)
        {
            switch (e.type)
            {
                case ResortEventType.WaveResolved:
                case ResortEventType.RewardsClaimed:
                case ResortEventType.BuildingUpgraded:
                case ResortEventType.AreaUnlocked:
                case ResortEventType.PhaseChanged:
                    return true;
                default:
                    return false;
            }
        }

        private void SyncHud()
        {
            if (hudState == null) return;
            hudState.SetEnergyCapacity(0);
            hudState.SetCoins(Session.State.coins);
            hudState.SetEnergy(Session.State.energy);
            hudState.SetResortValue(Session.State.resortValue);
        }
    }
}
