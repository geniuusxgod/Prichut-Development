using UnityEngine;

namespace Prichut.Resort.Game
{
    // Tiche hudobne pozadie; da sa vypnut v nastaveniach.
    public sealed class MusicPlayer : MonoBehaviour
    {
        private AudioSource source;

        private void Awake()
        {
            source = gameObject.AddComponent<AudioSource>();
            source.clip = Synth.Pad(16f);
            source.loop = true;
            source.volume = 0.35f;
            GameSettings.Changed += Apply;
            Apply();
        }

        private void OnDestroy()
        {
            GameSettings.Changed -= Apply;
        }

        private void Apply()
        {
            if (GameSettings.Music && !source.isPlaying) source.Play();
            if (!GameSettings.Music && source.isPlaying) source.Stop();
        }
    }
}
