using UnityEngine;
using UnityEngine.UI;

namespace Prichut.Resort.Game
{
    // Preskocitelne napovedy prvej vlny (PRIH-46). Jedna kratka veta naraz, vzdy pri tom, co prave
    // vidno; hrac ich moze kedykolvek vypnut. Ziadne nutene kroky ani blokovanie hry.
    public sealed class HintView : GameView
    {
        private static readonly string[] Hints =
        {
            "Plan first: tap a need to choose which building keeps its Worker.",
            "Ready? Tap the wave button to welcome your first guests.",
            "This panel is your dashboard. A warning means a queue is growing.",
            "Tap a need with a warning to move a Worker there. Moving is free.",
            "Upgrades add seats. A Worker makes a building fast. Use both."
        };

        private Image card;
        private Text text;

        protected override void Build()
        {
            UiKit.Stretch((RectTransform)transform);
            card = UiKit.Panel(transform, "Hint", "ui_panel");
            UiKit.Place(card.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(40f, 170f), new Vector2(560f, 92f));
            text = UiKit.Label(card.transform, "", 20, UiKit.Ink, TextAnchor.MiddleLeft, FontStyle.Normal);
            UiKit.Place(text.rectTransform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(20f, 0f), new Vector2(400f, 80f));
            Button next = UiKit.Button(card.transform, "Next", "OK", "ui_green", null, Advance, 20);
            UiKit.Place((RectTransform)next.transform, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-14f, 12f), new Vector2(110f, 44f));
            Button skip = UiKit.Button(card.transform, "Skip", "Skip tips", "ui_panel", null, Skip, 15);
            UiKit.Place((RectTransform)skip.transform, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-14f, -26f), new Vector2(110f, 30f));
        }

        // Ktora napoveda patri k aktualnemu stavu (rovnaky index ako Hints).
        public static int HintFor(ResortSession session)
        {
            int step = session.State.hintStep;
            if (step < 0 || step >= Hints.Length) return -1;
            WavePhase phase = session.Phase;
            if (step <= 1) return phase == WavePhase.AwaitingWave && session.NextWaveNumber == 1 ? step : -1;
            if (step <= 3) return phase == WavePhase.WaveActive ? step : -1;
            return phase == WavePhase.AwaitingWave && session.State.completedWaves >= 1 ? step : -1;
        }

        protected override void OnSessionChanged()
        {
            if (card == null) return;
            int hint = HintFor(Session);
            card.gameObject.SetActive(hint >= 0);
            if (hint >= 0) text.text = Hints[hint];
        }

        protected override void OnResortEvent(ResortEvent e)
        {
            // Napoveda o presune sa ukaze presne vtedy, ked vznikne prvy bottleneck.
            if (e.type == ResortEventType.BottleneckStarted && Session.State.hintStep == 2) Session.State.hintStep = 3;
            if (e.type == ResortEventType.WaveStarted && Session.State.hintStep < 2 && Session.State.hintStep >= 0) Session.State.hintStep = 2;
        }

        private void Advance()
        {
            Session.State.hintStep++;
            OnSessionChanged();
        }

        private void Skip()
        {
            Session.State.hintStep = -1;
            OnSessionChanged();
            Game.SaveNow();
        }
    }
}
