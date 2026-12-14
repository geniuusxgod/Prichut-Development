using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Prichut.Resort.Game
{
    // S4 Wave Complete (PRIH-35): moment uzavretia vlny. Zobrazuje rating, obsluzenie, satisfaction
    // (tu prvykrat ako cislo), odmeny, prirastok Resort Value a vysvetlenie vysledku.
    public sealed class WaveCompleteScreen : ModalView
    {
        private Text title;
        private readonly List<Image> stars = new List<Image>();
        private Image perfect;
        private Text ratingLabel;
        private Text served;
        private Text satisfaction;
        private Text coins;
        private Text energy;
        private Text resortValue;
        private Text wentWell;
        private Text improve;
        private Button claim;
        private Text leaving;
        private int shownValue;
        private int targetValue;
        private int valueGain;
        private float countTime;

        protected override void Build()
        {
            BuildModal(new Vector2(860f, 540f), new Vector2(0.5f, 0.5f), new Vector2(0f, -10f), false);
            Transform card = Card.transform;

            title = UiKit.Label(card, "Wave Complete", 34, UiKit.Ink, TextAnchor.MiddleCenter);
            UiKit.Place(title.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -16f), new Vector2(700f, 44f));

            RectTransform starRow = UiKit.Rect("Stars", card);
            UiKit.Place(starRow, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -64f), new Vector2(360f, 64f));
            var layout = starRow.gameObject.AddComponent<HorizontalLayoutGroup>();
            layout.spacing = 6f;
            layout.childAlignment = TextAnchor.MiddleCenter;
            layout.childControlWidth = false;
            layout.childControlHeight = false;
            for (int i = 0; i < 5; i++) stars.Add(UiKit.Icon(starRow, "star_empty", 62f));
            perfect = UiKit.Icon(card, "badge_perfect", 72f);
            UiKit.Place(perfect.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -128f), new Vector2(200f, 66f));
            Text perfectText = UiKit.Label(perfect.transform, "Perfect!", 24, UiKit.White, TextAnchor.MiddleCenter);
            UiKit.Outline(perfectText, new Color32(150, 40, 70, 220), 1.6f);
            UiKit.Stretch(perfectText.rectTransform);
            ratingLabel = UiKit.Label(card, "", 22, UiKit.Muted, TextAnchor.MiddleCenter);
            UiKit.Place(ratingLabel.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -134f), new Vector2(400f, 30f));

            served = Stat(card, new Vector2(-200f, -184f));
            satisfaction = Stat(card, new Vector2(200f, -184f));

            Image rewards = UiKit.Panel(card, "Rewards", "ui_dark", 3f);
            rewards.raycastTarget = false;
            UiKit.Place(rewards.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -232f), new Vector2(760f, 60f));
            coins = Reward(rewards.transform, "coin", new Vector2(-250f, 0f));
            energy = Reward(rewards.transform, "icon_energy", new Vector2(-40f, 0f));
            resortValue = Reward(rewards.transform, "star_full", new Vector2(200f, 0f));
            resortValue.rectTransform.sizeDelta = new Vector2(260f, 40f);

            wentWell = Column(card, "What went well", UiKit.Positive, new Vector2(-195f, -310f));
            improve = Column(card, "Needs improvement", UiKit.Warning, new Vector2(195f, -310f));

            leaving = UiKit.Label(card, "", 17, UiKit.Muted, TextAnchor.MiddleCenter, FontStyle.Normal);
            UiKit.Place(leaving.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 96f), new Vector2(700f, 26f));

            claim = UiKit.Button(card, "Claim", "Claim Rewards", "ui_green", null, OnClaim, 28);
            UiKit.Place((RectTransform)claim.transform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 20f), new Vector2(320f, 70f));
        }

        private static Text Stat(Transform parent, Vector2 position)
        {
            Text label = UiKit.Label(parent, "", 22, UiKit.Ink, TextAnchor.MiddleCenter);
            label.supportRichText = true;
            UiKit.Place(label.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), position, new Vector2(380f, 34f));
            return label;
        }

        private static Text Reward(Transform parent, string icon, Vector2 position)
        {
            Image image = UiKit.Icon(parent, icon, 38f);
            UiKit.Place(image.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), position - new Vector2(70f, 0f), new Vector2(38f, 38f));
            Text label = UiKit.Label(parent, "", 24, UiKit.White, TextAnchor.MiddleLeft);
            UiKit.Place(label.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, 0.5f), position - new Vector2(44f, 0f), new Vector2(170f, 40f));
            return label;
        }

        private static Text Column(Transform parent, string heading, Color color, Vector2 position)
        {
            Text head = UiKit.Label(parent, heading, 20, color, TextAnchor.UpperLeft);
            UiKit.Place(head.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), position, new Vector2(370f, 26f));
            Text body = UiKit.Label(parent, "", 17, UiKit.Ink, TextAnchor.UpperLeft, FontStyle.Normal);
            UiKit.Place(body.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), position + new Vector2(0f, -28f), new Vector2(370f, 96f));
            return body;
        }

        // Vsetko cita jednu vysledkovu strukturu (WaveResult), UI nic nevyplaca.
        protected override void OnSessionChanged()
        {
            if (Card == null) return;
            bool show = Session.Phase == WavePhase.WaveComplete && Session.LastResult != null;
            if (show && !IsOpen) Fill(Session.LastResult);
            SetOpen(show);
        }

        private void Fill(WaveResult result)
        {
            title.text = result.isFinale ? "Final wave complete!" : "Wave " + result.waveNumber + " Complete";
            int count = RatingRules.Stars(result.rating);
            for (int i = 0; i < stars.Count; i++) stars[i].sprite = UiKit.Sprite(i < count ? "star_full" : "star_empty");
            bool isPerfect = RatingRules.IsPerfect(result.rating);
            perfect.gameObject.SetActive(isPerfect);
            ratingLabel.gameObject.SetActive(!isPerfect);
            ratingLabel.text = RatingRules.Label(result.rating);

            served.text = "Guests served  <b>" + result.guests + "/" + result.guests + "</b>";
            satisfaction.text = "Wave Satisfaction  <b>" + Mathf.RoundToInt(result.satisfaction * 100f) + "%</b>";
            coins.text = "+" + UiKit.Number(result.coins);
            energy.text = "+" + result.energy;
            // Prirastok Resort Value sa napocita od stareho stavu k novemu, aby bolo vidiet rast.
            valueGain = result.resortValueGain;
            shownValue = result.resortValueBefore;
            targetValue = result.ResortValueAfter;
            countTime = 0f;
            resortValue.text = "+" + UiKit.Number(valueGain) + " (now " + UiKit.Number(shownValue) + ")";
            wentWell.text = Bullets(result.wentWell);
            leaving.text = result.leavingGuests == 0 ? "Every guest leaves happy."
                : result.leavingGuests + " guests left a little unhappy. Next wave starts fresh.";
            improve.text = result.needsImprovement.Count > 0 ? Bullets(result.needsImprovement) : "Nothing. A perfect stay!";
        }

        private void Update()
        {
            if (!IsOpen || shownValue >= targetValue) return;
            countTime += Time.unscaledDeltaTime;
            int start = targetValue - valueGain;
            shownValue = Mathf.Min(targetValue, start + Mathf.RoundToInt(valueGain * Mathf.Clamp01((countTime - 0.4f) / 1.2f)));
            resortValue.text = "+" + UiKit.Number(valueGain) + " (now " + UiKit.Number(shownValue) + ")";
        }

        private static string Bullets(List<string> lines)
        {
            var text = new System.Text.StringBuilder();
            foreach (string line in lines) text.Append(line).Append('\n');
            return text.ToString().TrimEnd();
        }

        // Claim Rewards vedie na S5 Upgrade/Later, nie priamo na dalsiu vlnu. Opakovany klik nic neprida.
        private void OnClaim()
        {
            if (Session.ClaimRewards()) SetOpen(false);
        }
    }
}
