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
            RenderSettings.fogColor = new Color(0.7f, 0.82f, 0.9f);
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogStartDistance = 60f;
            RenderSettings.fogEndDistance = 380f;
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.65f, 0.75f, 0.9f);
            RenderSettings.ambientEquatorColor = new Color(0.5f, 0.6f, 0.65f);
            RenderSettings.ambientGroundColor = new Color(0.2f, 0.3f, 0.35f);

            if (FindAnyObjectByType<Light>() == null)
            {
                var sun = new GameObject("Sun").AddComponent<Light>();
                sun.type = LightType.Directional;
                sun.intensity = 1.1f;
                sun.transform.rotation = Quaternion.Euler(45, -30, 0);
            }

            var ocean = new GameObject("Ocean").AddComponent<Ocean>();
            var boat = new GameObject("Boat").AddComponent<BoatController>();
            boat.transform.position = new Vector3(-20, 0, 0);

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

            Hud.Instance.Toast($"Welcome aboard! Sail to the glowing spots to fish. {GameInput.MenuHint}.", 6f);
        }
    }
}
