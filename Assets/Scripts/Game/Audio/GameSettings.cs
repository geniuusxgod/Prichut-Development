using UnityEngine;

namespace Prichut.Resort.Game
{
    // Nastavenia zariadenia (nie su sucastou postupu hry): hudba a zvuky zap/vyp.
    public static class GameSettings
    {
        private const string MusicKey = "settings.music";
        private const string SoundKey = "settings.sound";

        public static event System.Action Changed;

        public static bool Music
        {
            get => PlayerPrefs.GetInt(MusicKey, 1) == 1;
            set { PlayerPrefs.SetInt(MusicKey, value ? 1 : 0); PlayerPrefs.Save(); Changed?.Invoke(); }
        }

        public static bool Sound
        {
            get => PlayerPrefs.GetInt(SoundKey, 1) == 1;
            set { PlayerPrefs.SetInt(SoundKey, value ? 1 : 0); PlayerPrefs.Save(); Changed?.Invoke(); }
        }
    }
}
