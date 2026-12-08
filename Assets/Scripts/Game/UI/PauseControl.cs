using UnityEngine;
using UnityEngine.UI;

namespace Prichut.Resort.Game
{
    // Tlacidlo Pause a obrazovka pauzy (PRIH-58). Pauza nic netresta: vsetko caka presne tam, kde bolo.
    public sealed class PauseControl : ModalView
    {
        private Button pauseButton;

        protected override void Build()
        {
            BuildModal(new Vector2(520f, 300f), new Vector2(0.5f, 0.5f), Vector2.zero, false);
            Text title = UiKit.Label(Card.transform, "Paused", 36, UiKit.Ink, TextAnchor.UpperCenter);
            UiKit.Place(title.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -24f), new Vector2(460f, 46f));
            Text body = UiKit.Label(Card.transform, "Your guests wait right where they are.\nNothing changes until you return.", 20,
                UiKit.Muted, TextAnchor.UpperCenter, FontStyle.Normal);
            UiKit.Place(body.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -84f), new Vector2(460f, 60f));
            Button resume = UiKit.Button(Card.transform, "Resume", "Resume", "ui_green", "icon_play", OnResume, 28);
            UiKit.Place((RectTransform)resume.transform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 26f), new Vector2(260f, 72f));

            // Male okruhle tlacidlo vedla stavu vlny, len pocas vlny.
            Image icon = UiKit.Icon(Game.GameLayer, "icon_pause", 30f);
            Image bg = UiKit.Panel(Game.GameLayer, "PauseButton", "ui_dark", 2.6f);
            UiKit.Place(bg.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, 1f), new Vector2(182f, -20f), new Vector2(52f, 50f));
            icon.transform.SetParent(bg.transform, false);
            UiKit.Place(icon.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(26f, 26f));
            pauseButton = bg.gameObject.AddComponent<Button>();
            pauseButton.onClick.AddListener(() => Session.Pause());
        }

        private void OnResume()
        {
            Session.Resume();
        }

        protected override void OnSessionChanged()
        {
            if (Card == null) return;
            pauseButton.gameObject.SetActive(WavePhaseRules.CanPause(Session.Phase));
            SetOpen(Session.Phase == WavePhase.WavePaused);
        }
    }
}
