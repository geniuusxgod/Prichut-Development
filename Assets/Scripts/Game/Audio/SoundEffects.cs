using System.Collections.Generic;
using UnityEngine;

namespace Prichut.Resort.Game
{
    // Zvukove efekty k hernym udalostiam (PRIH-48). Jemne, kratke, nikdy alarm: warning je
    // tlmeny nizky ton, nie sirena. Rovnake udalosti tesne po sebe sa nehraju dookola.
    public sealed class SoundEffects : GameView
    {
        private const float MinGap = 0.12f;
        private readonly Dictionary<string, AudioClip> clips = new Dictionary<string, AudioClip>();
        private readonly Dictionary<string, float> lastPlayed = new Dictionary<string, float>();
        private AudioSource source;

        protected override void Build()
        {
            source = gameObject.AddComponent<AudioSource>();
            clips["start"] = Synth.Tone("start", 0.9f, 0.5f, 523.3f, 659.3f, 784.0f);
            clips["served"] = Synth.Tone("served", 0.18f, 0.18f, 880f);
            clips["warning"] = Synth.Tone("warning", 0.6f, 0.35f, 392.0f, 349.2f);
            clips["recover"] = Synth.Tone("recover", 0.5f, 0.4f, 523.3f, 784.0f);
            clips["move"] = Synth.Tone("move", 0.2f, 0.35f, 587.3f);
            clips["coins"] = Synth.Tone("coins", 0.7f, 0.45f, 987.8f, 1174.7f, 1318.5f);
            clips["build"] = Synth.Tone("build", 1.1f, 0.5f, 392.0f, 523.3f, 659.3f, 784.0f);
            clips["boost"] = Synth.Tone("boost", 0.45f, 0.35f, 440f, 659.3f);
            clips["complete"] = Synth.Tone("complete", 1.2f, 0.5f, 659.3f, 784.0f, 1046.5f);
        }

        protected override void OnResortEvent(ResortEvent e)
        {
            switch (e.type)
            {
                case ResortEventType.WaveStarted: Play("start"); break;
                case ResortEventType.UnitsServed: Play("served", 0.6f); break;
                case ResortEventType.BottleneckStarted: Play("warning"); break;
                case ResortEventType.Recovering: Play("recover"); break;
                case ResortEventType.WorkerMoved: Play("move"); break;
                case ResortEventType.RewardsClaimed: Play("coins"); break;
                case ResortEventType.BuildingUpgraded:
                case ResortEventType.AreaUnlocked: Play("build"); break;
                case ResortEventType.BoostStarted: Play("boost"); break;
                case ResortEventType.WaveResolved: Play("complete"); break;
            }
        }

        public void Play(string name, float volume = 1f)
        {
            if (!GameSettings.Sound || source == null || !clips.TryGetValue(name, out AudioClip clip)) return;
            float now = Time.unscaledTime;
            if (lastPlayed.TryGetValue(name, out float last) && now - last < MinGap) return;
            lastPlayed[name] = now;
            source.PlayOneShot(clip, volume);
        }
    }
}
