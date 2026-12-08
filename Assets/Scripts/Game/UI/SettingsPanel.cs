using UnityEngine;
using UnityEngine.UI;

namespace Prichut.Resort.Game
{
    // Nastavenia (PRIH-47): hudba a zvuky. Otvara sa ozubenym kolieskom v pripravnom stave.
    public sealed class SettingsPanel : ModalView
    {
        private Button gear;
        private Button music;
        private Button sound;
        private Button reset;
        private bool confirming;
        private RectTransform rows;

        public RectTransform Rows => rows;

        protected override void Build()
        {
            BuildModal(new Vector2(520f, 380f), new Vector2(0.5f, 0.5f), Vector2.zero, true);
            Text title = UiKit.Label(Card.transform, "Settings", 32, UiKit.Ink, TextAnchor.UpperCenter);
            UiKit.Place(title.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -20f), new Vector2(460f, 40f));

            rows = UiKit.Rect("Rows", Card.transform);
            UiKit.Place(rows, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -76f), new Vector2(420f, 280f));
            var layout = rows.gameObject.AddComponent<VerticalLayoutGroup>();
            layout.spacing = 12f;
            layout.childAlignment = TextAnchor.UpperCenter;
            layout.childControlWidth = false;
            layout.childControlHeight = false;
            layout.childForceExpandHeight = false;

            music = Toggle("Music", () => GameSettings.Music = !GameSettings.Music);
            sound = Toggle("Sounds", () => GameSettings.Sound = !GameSettings.Sound);
            reset = UiKit.Button(rows, "Reset", "Start a new resort", "ui_red", null, OnReset, 22);
            ((RectTransform)reset.transform).sizeDelta = new Vector2(320f, 60f);

            Image icon = UiKit.Icon(Game.GameLayer, "icon_settings", 28f);
            Image bg = UiKit.Panel(Game.GameLayer, "SettingsButton", "ui_dark", 2.6f);
            UiKit.Place(bg.rectTransform, new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(20f, 20f), new Vector2(56f, 54f));
            icon.transform.SetParent(bg.transform, false);
            UiKit.Place(icon.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(30f, 30f));
            gear = bg.gameObject.AddComponent<Button>();
            gear.onClick.AddListener(Open);
            GameSettings.Changed += Refresh;
        }

        protected override void OnDestroy()
        {
            GameSettings.Changed -= Refresh;
            base.OnDestroy();
        }

        private Button Toggle(string label, System.Action onClick)
        {
            Button button = UiKit.Button(rows, label, label, "ui_green", null, onClick, 24);
            ((RectTransform)button.transform).sizeDelta = new Vector2(320f, 64f);
            return button;
        }

        // Reset je dvojkrokovy: prve tuknutie sa opyta, druhe potvrdi. Omylom sa postup nestrati.
        private void OnReset()
        {
            if (!confirming)
            {
                confirming = true;
                Refresh();
                return;
            }

            confirming = false;
            if (Session.ResetProgress())
            {
                Game.SaveNow();
                // Scena sa nacita nanovo, aby ostrov, staveniska aj stitky zacinali z cisteho stavu.
                UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex);
            }
        }

        private void Open()
        {
            confirming = false;
            SetOpen(true);
            Refresh();
        }

        private void Refresh()
        {
            Set(music, "Music", GameSettings.Music);
            Set(sound, "Sounds", GameSettings.Sound);
            reset.GetComponentInChildren<Text>().text = confirming ? "Tap again: erase all progress" : "Start a new resort";
        }

        private static void Set(Button button, string label, bool on)
        {
            button.GetComponentInChildren<Text>().text = label + (on ? ": on" : ": off");
            button.GetComponent<Image>().sprite = UiKit.Sprite(on ? "ui_green" : "ui_grey");
        }

        protected override void OnSessionChanged()
        {
            if (gear == null) return;
            gear.gameObject.SetActive(Session.Phase == WavePhase.AwaitingWave);
            if (IsOpen && Session.Phase != WavePhase.AwaitingWave) Close();
        }
    }
}
