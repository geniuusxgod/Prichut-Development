using UnityEngine;
using UnityEngine.UI;

namespace Prichut.Resort.Game
{
    // Mini-event Sudden rush (PRIH-24): vyzva zije v S2, vlnu nepauzuje.
    // Move Worker here je primarna cesta; Energy je bonus; Ignore len zavrie vyzvu.
    public sealed class RushPrompt : GameView
    {
        private const float Lifetime = 14f;
        private Image card;
        private Text text;
        private Button energy;
        private BuildingId target;
        private float age;

        protected override void Build()
        {
            UiKit.Stretch((RectTransform)transform);
            card = UiKit.Panel(transform, "SuddenRush", "ui_panel");
            UiKit.Place(card.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(40f, 18f), new Vector2(640f, 120f));
            Image icon = UiKit.Icon(card.transform, "icon_warning", 44f);
            UiKit.Place(icon.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(16f, -10f), new Vector2(44f, 44f));
            text = UiKit.Label(card.transform, "", 24, UiKit.Ink, TextAnchor.MiddleLeft);
            UiKit.Place(text.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(70f, -10f), new Vector2(550f, 44f));

            Button move = UiKit.Button(card.transform, "Move", "Move Worker here", "ui_green", null, OnMove, 20);
            UiKit.Place((RectTransform)move.transform, new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(14f, 12f), new Vector2(240f, 52f));
            energy = UiKit.Button(card.transform, "Energy", "Serve faster", "ui_blue", "icon_energy", OnEnergy, 20);
            UiKit.Place((RectTransform)energy.transform, new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(264f, 12f), new Vector2(220f, 52f));
            Button ignore = UiKit.Button(card.transform, "Ignore", "Ignore", "ui_grey", null, Hide, 20);
            UiKit.Place((RectTransform)ignore.transform, new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(494f, 12f), new Vector2(130f, 52f));
            card.gameObject.SetActive(false);
        }

        protected override void OnResortEvent(ResortEvent e)
        {
            if (e.type != ResortEventType.RushStarted) return;
            target = e.building;
            text.text = RushText(target);
            age = 0f;
            card.gameObject.SetActive(true);
            Game.Select(null);
        }

        // Jeden typ eventu, varianty textu podla zasiahnutej budovy (PRIH-57).
        public static string RushText(BuildingId building)
        {
            return "Sudden rush at " + ResortCatalog.BuildingName(building) + "!";
        }

        protected override void OnSessionChanged()
        {
            if (card == null || !card.gameObject.activeSelf) return;
            if (!WavePhaseRules.IsWaveRunning(Session.Phase) && Session.Phase != WavePhase.WavePaused) Hide();
            energy.interactable = Session.CanBoost(target);
        }

        private void Update()
        {
            if (card == null || !card.gameObject.activeSelf || Session.Phase == WavePhase.WavePaused) return;
            age += Time.deltaTime;
            if (age >= Lifetime) Hide();
        }

        private void OnMove()
        {
            Hide();
            Game.RequestWorkerAllocation(target);
        }

        private void OnEnergy()
        {
            if (Session.Boost(target)) Hide();
        }

        private void Hide()
        {
            card.gameObject.SetActive(false);
        }
    }
}
