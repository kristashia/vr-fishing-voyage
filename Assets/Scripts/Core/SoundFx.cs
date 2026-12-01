using UnityEngine;

namespace FishingVoyage.Core
{
    /// <summary>Procedurally synthesised sounds so the game needs no audio files.</summary>
    public static class SoundFx
    {
        const int Rate = 44100;
        static AudioClip splash, plink, tick, fanfare, cast, snap;
        static AudioSource oneShot;

        public static AudioClip Splash => splash ??= Make("Splash", 0.6f, (t, n) => n * Mathf.Exp(-t * 7f) * (0.6f + 0.4f * Mathf.Sin(t * 90f)));
        public static AudioClip Plink => plink ??= Make("Plink", 0.5f, (t, n) => (Mathf.Sin(t * 2 * Mathf.PI * 1320f) * 0.6f + Mathf.Sin(t * 2 * Mathf.PI * 1980f) * 0.25f) * Mathf.Exp(-t * 9f));
        public static AudioClip Tick => tick ??= Make("Tick", 0.03f, (t, n) => (n * 0.5f + Mathf.Sin(t * 2 * Mathf.PI * 2400f) * 0.5f) * Mathf.Exp(-t * 200f));
        public static AudioClip Cast => cast ??= Make("Cast", 0.45f, (t, n) => n * 0.5f * Mathf.Sin(Mathf.PI * t / 0.45f) * (0.5f + 0.5f * Mathf.Sin(t * 2 * Mathf.PI * (300f + t * 900f))));
        public static AudioClip Snap => snap ??= Make("Snap", 0.25f, (t, n) => n * Mathf.Exp(-t * 25f));
        public static AudioClip Fanfare => fanfare ??= Make("Fanfare", 1.3f, (t, n) =>
        {
            float[] notes = { 523.25f, 659.25f, 783.99f, 1046.5f };
            int i = Mathf.Min(3, (int)(t / 0.13f));
            float lt = t - i * 0.13f, f = notes[i];
            float env = Mathf.Exp(-lt * (i == 3 ? 2.5f : 9f));
            return (Mathf.Sin(t * 2 * Mathf.PI * f) * 0.5f + Mathf.Sin(t * 2 * Mathf.PI * f * 2) * 0.15f + Mathf.Sin(t * 2 * Mathf.PI * f * 3) * 0.05f) * env;
        });

        delegate float Synth(float t, float noise);

        static AudioClip Make(string name, float seconds, Synth f)
        {
            int n = (int)(seconds * Rate);
            var data = new float[n];
            var rng = new System.Random(name.GetHashCode());
            float lp = 0;
            for (int i = 0; i < n; i++)
            {
                lp = Mathf.Lerp(lp, (float)rng.NextDouble() * 2 - 1, 0.35f);
                data[i] = Mathf.Clamp(f(i / (float)Rate, lp), -1, 1) * 0.8f;
            }
            var clip = AudioClip.Create(name, n, 1, Rate, false);
            clip.SetData(data, 0);
            return clip;
        }

        public static void Play(AudioClip clip, float volume = 1f, float pitch = 1f)
        {
            if (oneShot == null)
            {
                var go = new GameObject("SoundFx");
                Object.DontDestroyOnLoad(go);
                oneShot = go.AddComponent<AudioSource>();
                oneShot.spatialBlend = 0;
            }
            oneShot.pitch = pitch;
            oneShot.PlayOneShot(clip, volume);
        }

        public static void Play(AudioClip clip, Vector3 pos, float volume = 1f) => Play(clip, volume, Random.Range(0.9f, 1.1f));

        /// <summary>Looping ocean ambience: low-passed noise with slow swells.</summary>
        public static void StartAmbience(GameObject host)
        {
            const float seconds = 8f;
            int n = (int)(seconds * Rate);
            var data = new float[n];
            var rng = new System.Random(3);
            float lp1 = 0, lp2 = 0;
            for (int i = 0; i < n; i++)
            {
                float t = i / (float)Rate;
                lp1 = Mathf.Lerp(lp1, (float)rng.NextDouble() * 2 - 1, 0.04f);
                lp2 = Mathf.Lerp(lp2, lp1, 0.2f);
                float swell = 0.55f + 0.45f * Mathf.Sin(t / seconds * Mathf.PI * 2 * 2) * Mathf.Sin(t / seconds * Mathf.PI * 2 * 3 + 1);
                data[i] = lp2 * 3.5f * swell;
            }
            // Crossfade the loop seam.
            int fade = Rate / 2;
            for (int i = 0; i < fade; i++) { float k = i / (float)fade; data[i] = data[i] * k + data[n - fade + i] * (1 - k); }
            var clip = AudioClip.Create("Ocean", n - fade, 1, Rate, false);
            var trimmed = new float[n - fade]; System.Array.Copy(data, trimmed, n - fade);
            clip.SetData(trimmed, 0);
            var src = host.AddComponent<AudioSource>();
            src.clip = clip; src.loop = true; src.volume = 0.35f; src.spatialBlend = 0; src.Play();
        }
    }
}
