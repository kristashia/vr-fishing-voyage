using FishingVoyage.Fishing;
using FishingVoyage.Player;
using FishingVoyage.UI;
using FishingVoyage.World;
using UnityEngine;

namespace FishingVoyage.Core
{
    /// <summary>The only object in the scene: builds the world, boat, player rig and game systems at runtime.</summary>
    public sealed class GameBootstrap : MonoBehaviour
    {
        void Awake()
        {
            GameInput.Init();
            Application.targetFrameRate = 60;

            RenderSettings.fog = true;
            RenderSettings.fogColor = new Color(0.68f, 0.82f, 0.94f);
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogStartDistance = 80f;
            RenderSettings.fogEndDistance = 420f;
            RenderSettings.skybox = new Material(Shader.Find("FV/Sky"));
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.62f, 0.74f, 0.92f);
            RenderSettings.ambientEquatorColor = new Color(0.55f, 0.62f, 0.66f);
            RenderSettings.ambientGroundColor = new Color(0.22f, 0.28f, 0.3f);

            var sunLight = FindAnyObjectByType<Light>();
            if (sunLight == null) { sunLight = new GameObject("Sun").AddComponent<Light>(); sunLight.type = LightType.Directional; }
            sunLight.color = new Color(1f, 0.95f, 0.85f);
            sunLight.intensity = 1.35f;
            sunLight.shadows = LightShadows.Soft;
            sunLight.shadowStrength = 0.8f;
            sunLight.transform.rotation = Quaternion.Euler(32, -40, 0);
            RenderSettings.sun = sunLight;
            PostFx.Create();

            var ocean = new GameObject("Ocean").AddComponent<Ocean>();
            var boat = new GameObject("Boat").AddComponent<BoatController>();
            boat.transform.position = new Vector3(-20, 0, 0);

            Fx.Wake(boat.transform);
            Fx.Birds(null, 3);
            var rig = new GameObject("PlayerRig").AddComponent<PlayerRig>();
            rig.transform.SetParent(boat.Seat, false);
            rig.Build();
            ocean.Follow = boat.transform;

            var spots = new GameObject("FishingSpots").AddComponent<FishingSpotManager>();
            spots.Player = boat.transform;

            var hud = new GameObject("Hud").AddComponent<Hud>();
            hud.Head = rig.Head.transform;
            FishpediaPanel.Create(rig.Head.transform);

            var rod = new GameObject("FishingRod").AddComponent<FishingRod>();
            rod.transform.SetParent(rig.RightHand, false);
            rod.Init(rig.Head.transform);

            if (GameInput.IsPhone) PhoneControls.Create();
            SoundFx.StartAmbience(rig.Head.gameObject);

            Hud.Instance.Toast($"Welcome aboard! Sail to the glowing spots to fish. {GameInput.MenuHint}.", 6f);
        }
    }
}
