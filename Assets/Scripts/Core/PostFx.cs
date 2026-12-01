using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace FishingVoyage.Core
{
    /// <summary>Global post-processing: bloom, filmic tonemapping, colour grading and a soft vignette.</summary>
    public static class PostFx
    {
        public static Volume Create()
        {
            var go = new GameObject("PostFx");
            var volume = go.AddComponent<Volume>();
            volume.isGlobal = true;
            var profile = ScriptableObject.CreateInstance<VolumeProfile>();
            var bloom = profile.Add<Bloom>(true);
            bloom.intensity.Override(0.65f);
            bloom.threshold.Override(1.35f);
            bloom.scatter.Override(0.55f);
            var tone = profile.Add<Tonemapping>(true);
            tone.mode.Override(TonemappingMode.ACES);
            var color = profile.Add<ColorAdjustments>(true);
            color.postExposure.Override(0.35f);
            color.contrast.Override(12f);
            color.saturation.Override(14f);
            var wb = profile.Add<WhiteBalance>(true);
            wb.temperature.Override(6f);
            var vignette = profile.Add<Vignette>(true);
            vignette.intensity.Override(0.22f);
            vignette.smoothness.Override(0.5f);
            volume.profile = profile;
            return volume;
        }
    }
}
