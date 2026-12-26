using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;
using TheShade.CameraSystem;
using TheShade.Input;
using TheShade.Player;
using TheShade.World;
using TheShade.Puzzle;
using TheShade.Performance;

namespace TheShade.Runtime
{
    public sealed class DrownedObservatoryRuntimeBuilder : MonoBehaviour
    {
        private const int ShadowCasterLayer = 8;
        private static readonly Dictionary<int, Material> ConvertedMaterialCache = new Dictionary<int, Material>();

        [SerializeField] private bool buildOnStart = true;
        [SerializeField] private GameObject[] importedAltarRuinsPrefabs;
        [SerializeField] private VrmHeroRuntimeLoader.HeroCharacterAsset selectedHero = VrmHeroRuntimeLoader.HeroCharacterAsset.Alloy;
        [SerializeField] private RuntimeAnimatorController heroAnimatorController;

        private Transform worldRoot;
        private ThirdPersonMotor playerMotor;
        private VrmHeroRuntimeLoader heroLoader;
        private Transform playerRoot;
        private Transform lightConsole;
        private Transform astronomicalRing;
        private Transform lightNeedle;
        private Light puzzleSun;
        private ShadowPuzzleReceiver receiver;
        private ShadowPuzzleSequence puzzleSequence;
        private MobileGameHUD hud;
        private GameObject gateBarrier;
        private Transform exitCore;
        private RegionExitTrigger exitTrigger;
        private AudioSource gameplaySfx;
        private readonly List<VrmNpcRuntimeLoader> storyNpcLoaders = new List<VrmNpcRuntimeLoader>();
        private bool regionCompleted;
        private bool gateOpening;
        private bool built;

        public bool IsBuilt => built;

        private static readonly Vector3[] RubblePositions =
        {
            new Vector3(-15f, 0.25f, -10f),
            new Vector3(-13f, 0.18f, -2f),
            new Vector3(-16f, 0.22f, 7f),
            new Vector3(15f, 0.2f, -10f),
            new Vector3(14f, 0.24f, 3f),
            new Vector3(16f, 0.3f, 11f),
            new Vector3(-8f, 0.18f, 12f),
            new Vector3(8f, 0.22f, 12f),
            new Vector3(-10f, 0.16f, -16f),
            new Vector3(10f, 0.16f, -16f)
        };

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureRuntimeBootstrap()
        {
            if (FindObjectOfType<DrownedObservatoryRuntimeBuilder>() != null)
                return;

            GameObject bootstrap = new GameObject("THE_SHADE_RuntimeBootstrap");
            DontDestroyOnLoad(bootstrap);
            bootstrap.AddComponent<DrownedObservatoryRuntimeBuilder>();
        }

        private void Start()
        {
            if (buildOnStart)
                BuildPlayableRegion();
        }

        public void BuildPlayableRegion()
        {
            if (built || transform.Find("Generated_Drowned_Observatory") != null)
                return;

            built = true;
            worldRoot = new GameObject("Generated_Drowned_Observatory").transform;
            worldRoot.SetParent(transform, false);

            ConfigureAtmosphere();
            if (GetComponent<PerformanceDiagnosticsOverlay>() == null)
                gameObject.AddComponent<PerformanceDiagnosticsOverlay>();
            BuildEnvironment();
            BuildAtmosphericSetDressing();
            BuildPuzzleLight();
            BuildShadowReceiver();
            BuildPlayer();
            BuildPuzzleSequence();
            BuildConsole();
            BuildGate();
            BuildExitRelic();
            BuildInputAndHud();
            BuildStoryNpcs();

            if (playerMotor != null)
            {
                playerMotor.InteractPressed += HandlePlayerInteract;
                playerMotor.LightRotationRequested += RotatePuzzleLight;
            }

            if (puzzleSequence != null)
                puzzleSequence.PuzzleSolved += HandlePuzzleSolved;
            if (exitTrigger != null)
                exitTrigger.PlayerEntered += HandleRegionExit;

            SetStatus("OBJECTIVE: Restore the First Seal. Reach the bronze console, press USE, then turn the light until the obelisk shadow covers the seal.");
        }

        private void ConfigureAtmosphere()
        {
            GraphicsProfileController graphics = GetComponent<GraphicsProfileController>();
            if (graphics == null)
                graphics = gameObject.AddComponent<GraphicsProfileController>();
            graphics.ApplyRecommendedForCurrentDevice();

            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.19f, 0.22f, 0.25f);
            RenderSettings.fog = true;
            RenderSettings.fogColor = new Color(0.105f, 0.13f, 0.16f);
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogDensity = 0.0065f;
            QualitySettings.shadowDistance = 55f;
            QualitySettings.shadowResolution = ShadowResolution.High;
            ConfigurePostProcessing();
        }

        private void ConfigurePostProcessing()
        {
            GameObject volumeObject = new GameObject("THE_SHADE_Global_Post_Processing");
            volumeObject.transform.SetParent(worldRoot, false);

            Volume volume = volumeObject.AddComponent<Volume>();
            volume.isGlobal = true;
            volume.priority = 10f;
            bool constrainedDevice = (SystemInfo.systemMemorySize > 0 && SystemInfo.systemMemorySize < 4000)
                || (SystemInfo.processorCount > 0 && SystemInfo.processorCount <= 4);
            volume.weight = constrainedDevice ? 0.68f : 1f;

            VolumeProfile profile = ScriptableObject.CreateInstance<VolumeProfile>();
            profile.name = "THE_SHADE_Drowned_Observatory_Profile";

            Bloom bloom = profile.Add<Bloom>(true);
            bloom.threshold.value = 1.25f;
            bloom.intensity.value = constrainedDevice ? 0.13f : 0.26f;
            bloom.scatter.value = 0.58f;
            bloom.tint.value = new Color(0.72f, 0.86f, 1f, 1f);

            Vignette vignette = profile.Add<Vignette>(true);
            vignette.color.value = new Color(0.018f, 0.025f, 0.038f, 1f);
            vignette.intensity.value = 0.16f;
            vignette.smoothness.value = 0.68f;
            vignette.rounded.value = false;

            ColorAdjustments color = profile.Add<ColorAdjustments>(true);
            color.postExposure.value = -0.12f;
            color.contrast.value = 12f;
            color.saturation.value = -8f;
            color.colorFilter.value = new Color(0.88f, 0.92f, 1f, 1f);

            Tonemapping tone = profile.Add<Tonemapping>(true);
            tone.mode.value = TonemappingMode.ACES;

            volume.profile = profile;
        }

        private void BuildEnvironment()
        {
            Material ground = ProceduralStoneSurfaceFactory.CreateStone(
                "THE_SHADE_Ancient_Flagstone", new Color(0.72f, 0.78f, 0.78f), 8f, 0.22f);
            Material darkStone = ProceduralStoneSurfaceFactory.CreateStone(
                "THE_SHADE_Dark_Basalt", new Color(0.48f, 0.56f, 0.60f), 3.2f, 0.24f);
            Material weatheredStone = ProceduralStoneSurfaceFactory.CreateStone(
                "THE_SHADE_Weathered_Limestone", new Color(0.82f, 0.79f, 0.70f), 3.6f, 0.27f);
            Material paleStone = ProceduralStoneSurfaceFactory.CreateStone(
                "THE_SHADE_Pale_Carved_Stone", new Color(0.96f, 0.90f, 0.76f), 2.8f, 0.30f);
            Material bronze = CreateMaterial(new Color(0.36f, 0.23f, 0.12f), 0.72f, 0.56f);
            Material crystal = CreateMaterial(new Color(0.16f, 0.40f, 0.44f), 0.28f, 0.72f, new Color(0.05f, 0.28f, 0.34f));
            darkMaterial = darkStone;

            CreateBox("Courtyard Foundation", new Vector3(0f, -0.48f, 0f), new Vector3(40f, 0.96f, 44f), ground, true);
            CreateBox("Entry Causeway", new Vector3(0f, -0.10f, -18f), new Vector3(12f, 0.55f, 8f), weatheredStone, true);
            CreateBox("Causeway Left Slab", new Vector3(-7.4f, -0.12f, -17.5f), new Vector3(2.6f, 0.42f, 6.4f), darkStone, true);
            CreateBox("Causeway Right Slab", new Vector3(7.2f, -0.12f, -18.5f), new Vector3(2.4f, 0.42f, 5.8f), darkStone, true);

            BuildArch("Broken Entry Arch", new Vector3(0f, 0f, -15.6f), 7.4f, 4.8f, 0.9f, paleStone, bronze);
            BuildArch("Sealed Observatory Arch", new Vector3(0f, 0f, 18.0f), 8.6f, 6.0f, 1.15f, paleStone, bronze);

            BuildPerimeter(darkStone, weatheredStone);
            BuildCloister(weatheredStone, paleStone);
            BuildCentralLandmark(weatheredStone, paleStone, bronze);
            BuildBrokenPillars(weatheredStone, darkStone);
            BuildRubble(weatheredStone, darkStone);
            BuildReceiverScreen(weatheredStone, paleStone, crystal);

            CreateBox("Observatory Approach", new Vector3(0f, 0.04f, 7.8f), new Vector3(9f, 0.12f, 7.2f), darkStone, true);
            CreateBox("Central Courtyard Inlay", new Vector3(0f, 0.025f, -1.2f), new Vector3(17f, 0.08f, 14f), weatheredStone, false);
            CreateBox("Central Inlay Inner", new Vector3(0f, 0.08f, -1.2f), new Vector3(10f, 0.05f, 8f), darkStone, false);
        }

        private void BuildAtmosphericSetDressing()
        {
            Material darkIron = CreateMaterial(new Color(0.14f, 0.17f, 0.19f), 0.68f, 0.46f);
            Material emberGlass = CreateMaterial(
                new Color(0.85f, 0.31f, 0.11f),
                0.05f,
                0.22f,
                new Color(1f, 0.18f, 0.035f));

            CreateTorch("West Entrance Brazier", new Vector3(-15.6f, 2.15f, -7f), darkIron, emberGlass, 0.12f);
            CreateTorch("East Entrance Brazier", new Vector3(15.6f, 2.15f, -7f), darkIron, emberGlass, 0.39f);
            CreateTorch("West Cloister Brazier", new Vector3(15.2f, 2.05f, 7.8f), darkIron, emberGlass, 0.64f);
            CreateTorch("East Cloister Brazier", new Vector3(-15.2f, 2.05f, 7.8f), darkIron, emberGlass, 0.88f);

            BuildDustField();
        }

        private void CreateTorch(string objectName, Vector3 position, Material iron, Material ember, float phase)
        {
            CreateBox(
                objectName + " Wall Bracket",
                position + new Vector3(0f, -0.25f, 0.18f),
                new Vector3(0.22f, 0.36f, 0.62f),
                iron,
                true);

            CreateCylinder(
                objectName + " Bowl",
                position + new Vector3(0f, 0.22f, 0f),
                new Vector3(0.48f, 0.16f, 0.48f),
                iron,
                false);

            CreateSphere(
                objectName + " Ember Core",
                position + new Vector3(0f, 0.62f, 0f),
                0.24f,
                ember,
                false);

            GameObject lightObject = new GameObject(objectName + " Flickering Light");
            lightObject.transform.SetParent(worldRoot, false);
            lightObject.transform.position = position + new Vector3(0f, 0.70f, 0f);

            Light pointLight = lightObject.AddComponent<Light>();
            pointLight.type = LightType.Point;
            pointLight.color = new Color(1f, 0.48f, 0.27f);
            pointLight.intensity = 1.15f;
            pointLight.range = 7.5f;
            pointLight.shadows = LightShadows.None;
            pointLight.renderMode = LightRenderMode.Auto;

            LightFlicker flicker = lightObject.AddComponent<LightFlicker>();
            flicker.Configure(pointLight, 1.15f, 0.10f, 2.4f, phase);
        }

        private void BuildDustField()
        {
            GameObject dustObject = new GameObject("Observatory Floating Dust");
            dustObject.transform.SetParent(worldRoot, false);
            dustObject.transform.position = new Vector3(0f, 2.8f, 0f);

            ParticleSystem particles = dustObject.AddComponent<ParticleSystem>();
            ParticleSystem.MainModule main = particles.main;
            main.loop = true;
            main.playOnAwake = false;
            main.duration = 12f;
            main.maxParticles = 90;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.startLifetime = new ParticleSystem.MinMaxCurve(6f, 10f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(0.015f, 0.055f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.018f, 0.045f);
            main.startColor = new Color(0.72f, 0.82f, 0.82f, 0.30f);

            ParticleSystem.EmissionModule emission = particles.emission;
            emission.rateOverTime = 11f;

            ParticleSystem.ShapeModule shape = particles.shape;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = new Vector3(30f, 4.4f, 34f);

            ParticleSystem.NoiseModule noise = particles.noise;
            noise.enabled = true;
            noise.strength = 0.12f;
            noise.frequency = 0.22f;
            noise.scrollSpeed = new ParticleSystem.MinMaxCurve(0.08f);

            ParticleSystem.ColorOverLifetimeModule colorOverLifetime = particles.colorOverLifetime;
            colorOverLifetime.enabled = true;
            Gradient gradient = new Gradient();
            gradient.SetKeys(
                new[]
                {
                    new GradientColorKey(new Color(0.55f, 0.74f, 0.78f), 0f),
                    new GradientColorKey(new Color(0.82f, 0.86f, 0.78f), 0.55f),
                    new GradientColorKey(new Color(0.48f, 0.66f, 0.72f), 1f)
                },
                new[]
                {
                    new GradientAlphaKey(0f, 0f),
                    new GradientAlphaKey(0.28f, 0.20f),
                    new GradientAlphaKey(0.18f, 0.72f),
                    new GradientAlphaKey(0f, 1f)
                });
            colorOverLifetime.color = new ParticleSystem.MinMaxGradient(gradient);

            ParticleSystemRenderer renderer = particles.GetComponent<ParticleSystemRenderer>();
            renderer.renderMode = ParticleSystemRenderMode.Billboard;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;

            Shader particleShader = Shader.Find("Universal Render Pipeline/Particles/Unlit");
            if (particleShader == null)
                particleShader = Shader.Find("Particles/Standard Unlit");
            if (particleShader != null)
            {
                Material particleMaterial = new Material(particleShader)
                {
                    name = "THE_SHADE_Dust_Particle_Material"
                };
                renderer.sharedMaterial = particleMaterial;
            }

            particles.Play();
        }

        private void BuildPerimeter(Material darkStone, Material weatheredStone)
        {
            BuildColumn("Northwest Watch Column", new Vector3(-17f, 0f, 13f), 4.2f, 0.72f, weatheredStone);
            BuildColumn("Northeast Watch Column", new Vector3(17f, 0f, 13f), 3.2f, 0.72f, weatheredStone);
            BuildColumn("Southwest Broken Column", new Vector3(-17f, 0f, -10f), 2.3f, 0.68f, darkStone);
            BuildColumn("Southeast Broken Column", new Vector3(17f, 0f, -10f), 3.4f, 0.68f, darkStone);

            BuildWallSegment("West Ruined Wall A", new Vector3(-19f, 1.3f, -1f), new Vector3(1.4f, 2.6f, 12f), darkStone);
            BuildWallSegment("West Ruined Wall B", new Vector3(-19f, 0.8f, 11f), new Vector3(1.4f, 1.6f, 6f), weatheredStone);
            BuildWallSegment("East Ruined Wall A", new Vector3(19f, 1.1f, 1f), new Vector3(1.4f, 2.2f, 10f), darkStone);
            BuildWallSegment("East Ruined Wall B", new Vector3(19f, 0.65f, 12f), new Vector3(1.4f, 1.3f, 5f), weatheredStone);
        }

        private void BuildCloister(Material stone, Material trim)
        {
            for (int i = 0; i < 5; i++)
            {
                float z = -7f + i * 5.2f;
                BuildColumn("Cloister Column " + i, new Vector3(13.4f, 0f, z), 3.8f - (i % 2) * 0.5f, 0.48f, stone);
                if (i < 4)
                    BuildWallSegment("Cloister Wall Segment " + i, new Vector3(16.3f, 1.05f, z + 2.6f), new Vector3(0.55f, 2.1f, 4.6f), stone);
            }

            CreateBox("Cloister Lintel", new Vector3(13.4f, 4.0f, 3.5f), new Vector3(6.2f, 0.55f, 1.1f), trim, true);
            CreateBox("Cloister Floor", new Vector3(14.7f, 0.03f, 2.0f), new Vector3(7.6f, 0.08f, 21f), stone, true);
        }

        private void BuildCentralLandmark(Material stone, Material trim, Material bronze)
        {
            CreateCylinder("Astronomical Instrument Base", new Vector3(0f, 0.28f, 1.2f), new Vector3(5.2f, 0.56f, 5.2f), stone, true);
            GameObject movingRing = CreateCylinder("Astronomical Instrument Ring", new Vector3(0f, 0.64f, 1.2f), new Vector3(4.6f, 0.18f, 4.6f), bronze, true);
            astronomicalRing = movingRing.transform;
            CreateCylinder("Instrument Inner Disk", new Vector3(0f, 0.77f, 1.2f), new Vector3(3.7f, 0.14f, 3.7f), trim, true);
            CreateBox("Central Gnomon Shaft", new Vector3(0f, 2.15f, 1.2f), new Vector3(0.48f, 2.8f, 0.48f), bronze, true);
            CreateBox("Central Gnomon Blade", new Vector3(0f, 3.20f, 1.2f), new Vector3(0.22f, 1.6f, 1.8f), trim, true);
            CreateSphere("Gnomon Crystal", new Vector3(0f, 4.05f, 1.2f), 0.42f, bronze, false);
            BuildColumn("Instrument West Support", new Vector3(-3.1f, 0f, 1.2f), 2.2f, 0.38f, stone);
            BuildColumn("Instrument East Support", new Vector3(3.1f, 0f, 1.2f), 2.2f, 0.38f, stone);
        }

        private void BuildBrokenPillars(Material stone, Material darkStone)
        {
            BuildColumn("Pillar Ruin 01", new Vector3(-10.8f, 0f, 6f), 2.1f, 0.63f, stone);
            BuildColumn("Pillar Ruin 02", new Vector3(-9.2f, 0f, 9.5f), 3.6f, 0.57f, darkStone);
            BuildColumn("Pillar Ruin 03", new Vector3(10.5f, 0f, 7.2f), 2.8f, 0.62f, stone);
            BuildColumn("Pillar Ruin 04", new Vector3(9.2f, 0f, 10.8f), 1.8f, 0.56f, darkStone);
            BuildColumn("Pillar Ruin 05", new Vector3(-12.5f, 0f, -8f), 3.0f, 0.52f, darkStone);
            BuildColumn("Pillar Ruin 06", new Vector3(11.8f, 0f, -10f), 2.4f, 0.55f, stone);
        }

        private void BuildRubble(Material stone, Material darkStone)
        {
            for (int i = 0; i < RubblePositions.Length; i++)
            {
                Vector3 p = RubblePositions[i];
                Vector3 size = new Vector3(0.8f + (i % 3) * 0.35f, 0.35f + (i % 2) * 0.18f, 0.6f + (i % 4) * 0.18f);
                if (i % 2 == 0 && TrySpawnImportedPrefab("stone", "Scattered Masonry " + i, p - Vector3.up * (size.y * 0.5f), Mathf.Max(size.x, size.z), size.y))
                    continue;

                GameObject rubble = CreateBox(
                    "Scattered Masonry " + i,
                    p,
                    size,
                    i % 2 == 0 ? stone : darkStone,
                    true);
                rubble.transform.rotation = Quaternion.Euler(0f, i * 27f, i % 3 == 0 ? 8f : 0f);
            }
        }

        private void BuildReceiverScreen(Material stone, Material trim, Material crystal)
        {
            CreateBox("Receiver Screen Backing", new Vector3(0f, 3.05f, 12.55f), new Vector3(6.2f, 4.1f, 0.55f), stone, true);
            CreateBox("Receiver Frame Left", new Vector3(-3.15f, 3.05f, 12.0f), new Vector3(0.34f, 4.25f, 0.42f), trim, true);
            CreateBox("Receiver Frame Right", new Vector3(3.15f, 3.05f, 12.0f), new Vector3(0.34f, 4.25f, 0.42f), trim, true);
            CreateBox("Receiver Frame Top", new Vector3(0f, 5.12f, 12.0f), new Vector3(6.6f, 0.34f, 0.42f), trim, true);
            CreateBox("Receiver Frame Bottom", new Vector3(0f, 0.98f, 12.0f), new Vector3(6.6f, 0.34f, 0.42f), trim, true);
            GameObject receiverInlay = CreateBox("Receiver Inner Inlay", new Vector3(0f, 3.05f, 12.16f), new Vector3(4.9f, 3.65f, 0.08f), crystal, false);

            GameObject receiverSurface = new GameObject("Shadow Receiver Surface");
            receiverSurface.transform.SetParent(worldRoot, false);
            receiverSurface.transform.position = new Vector3(0f, 3.05f, 11.96f);
            receiverSurface.transform.rotation = Quaternion.Euler(-90f, 0f, 0f);
            BoxCollider region = receiverSurface.AddComponent<BoxCollider>();
            region.size = new Vector3(5.15f, 0.12f, 3.55f);
            receiver = receiverSurface.AddComponent<ShadowPuzzleReceiver>();

            GameObject receiverGlowObject = new GameObject("Receiver Accent Glow");
            receiverGlowObject.transform.SetParent(worldRoot, false);
            receiverGlowObject.transform.position = new Vector3(0f, 3.05f, 11.35f);
            Light receiverGlow = receiverGlowObject.AddComponent<Light>();
            receiverGlow.type = LightType.Point;
            receiverGlow.color = new Color(0.08f, 0.42f, 0.55f);
            receiverGlow.intensity = 0.14f;
            receiverGlow.range = 6.5f;
            receiverGlow.shadows = LightShadows.None;

            ShadowReceiverVisualFeedback feedback = receiverSurface.AddComponent<ShadowReceiverVisualFeedback>();
            feedback.Configure(receiver, receiverInlay.GetComponent<Renderer>(), receiverGlow);
        }

        private void BuildPuzzleLight()
        {
            GameObject sunObject = new GameObject("Puzzle Sun — Movable Directional Light");
            sunObject.transform.SetParent(worldRoot, false);
            sunObject.transform.rotation = Quaternion.Euler(18f, 50f, 0f);

            puzzleSun = sunObject.AddComponent<Light>();
            puzzleSun.type = LightType.Directional;
            puzzleSun.color = new Color(1f, 0.82f, 0.61f);
            puzzleSun.intensity = 1.25f;
            puzzleSun.shadows = LightShadows.Soft;
            puzzleSun.shadowStrength = 1f;
            puzzleSun.shadowBias = 0.045f;
            puzzleSun.shadowNormalBias = 0.35f;
            puzzleSun.renderMode = LightRenderMode.ForcePixel;
            RenderSettings.sun = puzzleSun;

            gameplaySfx = GetComponent<AudioSource>();
            if (gameplaySfx == null)
                gameplaySfx = gameObject.AddComponent<AudioSource>();
            gameplaySfx.playOnAwake = false;
            gameplaySfx.loop = false;
            gameplaySfx.spatialBlend = 0.25f;
            gameplaySfx.volume = 0.72f;
            gameplaySfx.dopplerLevel = 0f;
        }

        private void BuildShadowReceiver()
        {
            if (receiver == null || puzzleSun == null)
                return;

            LayerMask casterMask = 1 << ShadowCasterLayer;
            receiver.Configure(puzzleSun, receiver.GetComponent<BoxCollider>(), casterMask, 7, 0.28f, 0.12f);

            GameObject shadowCaster = CreateBox(
                "Alignment Obelisk — Shadow Caster",
                new Vector3(0f, 2.55f, 9.15f),
                new Vector3(2.85f, 5.0f, 0.72f),
                CreateMaterial(new Color(0.24f, 0.27f, 0.29f), 0.12f, 0.35f),
                true);
            shadowCaster.layer = ShadowCasterLayer;

            GameObject casterCap = CreateBox(
                "Obelisk Crown",
                new Vector3(0f, 5.18f, 9.15f),
                new Vector3(3.35f, 0.38f, 1.0f),
                CreateMaterial(new Color(0.53f, 0.39f, 0.22f), 0.72f, 0.48f),
                true);
            casterCap.layer = ShadowCasterLayer;
        }

        private void BuildPlayer()
        {
            playerRoot = new GameObject("THE_SHADE_Player");
            playerRoot.transform.SetParent(worldRoot, false);
            playerRoot.transform.position = new Vector3(0f, 0f, -12.3f);

            CharacterController capsule = playerRoot.AddComponent<CharacterController>();
            capsule.height = 1.8f;
            capsule.radius = 0.32f;
            capsule.center = new Vector3(0f, 0.9f, 0f);
            capsule.skinWidth = 0.035f;
            capsule.stepOffset = 0.28f;
            capsule.slopeLimit = 48f;
            capsule.minMoveDistance = 0f;

            PlayerInputRouter input = playerRoot.AddComponent<PlayerInputRouter>();
            playerMotor = playerRoot.AddComponent<ThirdPersonMotor>();
            FootstepAudio footsteps = playerRoot.AddComponent<FootstepAudio>();
            playerMotor.ConfigureFootstepAudio(footsteps);

            Material cloth = CreateMaterial(new Color(0.10f, 0.13f, 0.16f), 0.05f, 0.32f);
            Material armor = CreateMaterial(new Color(0.31f, 0.34f, 0.35f), 0.48f, 0.50f);
            Material skin = CreateMaterial(new Color(0.48f, 0.37f, 0.30f), 0.02f, 0.42f);

            GameObject visual = new GameObject("Temporary Hero Visual — Replace with selected VRM");
            visual.transform.SetParent(playerRoot.transform, false);
            GameObject torso = CreatePrimitiveVisual(PrimitiveType.Capsule, "Cloaked Body", new Vector3(0f, 0.93f, 0f), new Vector3(0.66f, 0.92f, 0.48f), cloth, visual.transform);
            GameObject chest = CreatePrimitiveVisual(PrimitiveType.Cube, "Chest Armor", new Vector3(0f, 1.18f, 0.19f), new Vector3(0.62f, 0.55f, 0.22f), armor, visual.transform);
            GameObject head = CreatePrimitiveVisual(PrimitiveType.Sphere, "Head", new Vector3(0f, 1.78f, 0.03f), new Vector3(0.34f, 0.38f, 0.34f), skin, visual.transform);
            CreatePrimitiveVisual(PrimitiveType.Cube, "Shoulder Guard Left", new Vector3(-0.39f, 1.37f, 0.02f), new Vector3(0.26f, 0.25f, 0.42f), armor, visual.transform);
            CreatePrimitiveVisual(PrimitiveType.Cube, "Shoulder Guard Right", new Vector3(0.39f, 1.37f, 0.02f), new Vector3(0.26f, 0.25f, 0.42f), armor, visual.transform);
            CreatePrimitiveVisual(PrimitiveType.Cube, "Back Mantle", new Vector3(0f, 0.95f, -0.30f), new Vector3(0.70f, 1.12f, 0.12f), cloth, visual.transform);

            heroLoader = playerRoot.AddComponent<VrmHeroRuntimeLoader>();
            heroLoader.SetSelectedCharacter(selectedHero);
            heroLoader.SetAnimatorController(heroAnimatorController);
            heroLoader.SetAllowMissingAssetFallback(true);
            heroLoader.CharacterLoaded += _ => visual.SetActive(false);
            heroLoader.LoadCharacterNow();

            torso.layer = 0;
            chest.layer = 0;
            head.layer = 0;

            GameObject cameraObject = new GameObject("THE_SHADE_MainCamera");
            cameraObject.tag = "MainCamera";
            cameraObject.transform.position = new Vector3(0f, 3.2f, -17.5f);
            Camera camera = cameraObject.AddComponent<Camera>();
            camera.fieldOfView = 58f;
            camera.nearClipPlane = 0.08f;
            camera.farClipPlane = 160f;
            camera.backgroundColor = new Color(0.08f, 0.11f, 0.14f);
            camera.clearFlags = CameraClearFlags.SolidColor;
            cameraObject.AddComponent<AudioListener>();

            UniversalAdditionalCameraData cameraData = cameraObject.AddComponent<UniversalAdditionalCameraData>();
            cameraData.renderPostProcessing = true;
            bool constrainedCamera = (SystemInfo.systemMemorySize > 0 && SystemInfo.systemMemorySize < 4000)
                || (SystemInfo.processorCount > 0 && SystemInfo.processorCount <= 4);
            cameraData.antialiasing = constrainedCamera
                ? AntialiasingMode.None
                : AntialiasingMode.FastApproximateAntialiasing;
            cameraData.renderShadows = true;

            OrbitCameraRig cameraRig = cameraObject.AddComponent<OrbitCameraRig>();
            cameraRig.Configure(playerRoot.transform, camera);
            playerMotor.ConfigureCameraRig(cameraRig);
        }

        private void BuildPuzzleSequence()
        {
            puzzleSequence = gameObject.AddComponent<ShadowPuzzleSequence>();
            puzzleSequence.ConfigureReceivers(new[] { receiver });
        }

        private void BuildConsole()
        {
            Material bronze = CreateMaterial(new Color(0.45f, 0.27f, 0.13f), 0.78f, 0.62f);
            Material crystal = CreateMaterial(new Color(0.15f, 0.52f, 0.58f), 0.24f, 0.68f, new Color(0.08f, 0.38f, 0.48f));

            GameObject console = new GameObject("Light Alignment Console");
            console.transform.SetParent(worldRoot, false);
            console.transform.position = new Vector3(5.0f, 0f, -5.4f);
            lightConsole = console.transform;

            CreateBox("Console Pedestal", console.transform.position + new Vector3(0f, 0.64f, 0f), new Vector3(1.15f, 1.28f, 1.15f), bronze, true);
            CreateCylinder("Console Top Plate", console.transform.position + new Vector3(0f, 1.34f, 0f), new Vector3(1.45f, 0.18f, 1.45f), bronze, true);
            CreateSphere("Console Light Crystal", console.transform.position + new Vector3(0f, 1.82f, 0f), 0.36f, crystal, false);

            GameObject consoleGlowObject = new GameObject("Console Crystal Glow");
            consoleGlowObject.transform.SetParent(console.transform, false);
            consoleGlowObject.transform.localPosition = new Vector3(0f, 1.78f, 0f);
            Light consoleGlow = consoleGlowObject.AddComponent<Light>();
            consoleGlow.type = LightType.Point;
            consoleGlow.color = new Color(0.28f, 0.78f, 0.85f);
            consoleGlow.intensity = 2.1f;
            consoleGlow.range = 8f;
            consoleGlow.shadows = LightShadows.None;

            GameObject bearingNeedle = CreateBox(
                "Console Bearing Needle",
                console.transform.position + new Vector3(0f, 1.47f, 0f),
                new Vector3(0.12f, 0.055f, 0.92f),
                bronze,
                false);
            bearingNeedle.transform.SetParent(console.transform, true);
            lightNeedle = bearingNeedle.transform;

            float initialLightYaw = puzzleSun != null
                ? Mathf.DeltaAngle(0f, puzzleSun.transform.eulerAngles.y)
                : 0f;
            lightNeedle.localRotation = Quaternion.Euler(0f, initialLightYaw, 0f);
            if (astronomicalRing != null)
                astronomicalRing.localRotation = Quaternion.Euler(0f, initialLightYaw * 0.35f, 0f);

            CreateBox("Console Step", console.transform.position + new Vector3(0f, 0.10f, -0.95f), new Vector3(2.2f, 0.2f, 0.72f), darkMaterial, true);
        }

        private Material darkMaterial;

        private void BuildGate()
        {
            Material gateMetal = CreateMaterial(new Color(0.19f, 0.22f, 0.23f), 0.7f, 0.52f);
            gateBarrier = CreateBox(
                "Sealed Observatory Gate — Raises After Puzzle",
                new Vector3(0f, 2.15f, 17.0f),
                new Vector3(4.9f, 4.3f, 0.48f),
                gateMetal,
                true);
            gateBarrier.transform.SetParent(worldRoot, true);
            for (int i = 0; i < 7; i++)
            {
                float x = -2.0f + i * 0.66f;
                GameObject bar = CreateBox("Gate Vertical Bar " + i, new Vector3(x, 2.15f, 16.72f), new Vector3(0.10f, 4.15f, 0.12f), darkMaterial, false);
                bar.transform.SetParent(gateBarrier.transform, true);
            }
        }

        private void BuildExitRelic()
        {
            Material relicGold = CreateMaterial(
                new Color(0.78f, 0.48f, 0.16f),
                0.82f,
                0.72f,
                new Color(0.46f, 0.19f, 0.035f));

            Vector3 center = new Vector3(0f, 0f, 20.0f);
            BuildColumn("Dawn Reliquary Left", center + new Vector3(-2.55f, 0f, 0f), 3.7f, 0.34f, relicGold);
            BuildColumn("Dawn Reliquary Right", center + new Vector3(2.55f, 0f, 0f), 3.7f, 0.34f, relicGold);
            CreateBox("Dawn Reliquary Crown", center + new Vector3(0f, 3.7f, 0f), new Vector3(5.7f, 0.42f, 0.62f), relicGold, true);

            GameObject relic = CreateSphere(
                "First Sun-Seal — Recoverable Core",
                center + new Vector3(0f, 2.15f, 0f),
                0.82f,
                relicGold,
                false);
            exitCore = relic.transform;

            GameObject halo = CreateCylinder(
                "Sun-Seal Floating Halo",
                center + new Vector3(0f, 2.15f, 0f),
                new Vector3(1.5f, 0.055f, 1.5f),
                relicGold,
                false);
            halo.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
            halo.transform.SetParent(exitCore, true);

            GameObject glowObject = new GameObject("Sun-Seal Warm Glow");
            glowObject.transform.SetParent(worldRoot, false);
            glowObject.transform.position = center + new Vector3(0f, 2.15f, -0.35f);
            Light glow = glowObject.AddComponent<Light>();
            glow.type = LightType.Point;
            glow.color = new Color(1f, 0.58f, 0.23f);
            glow.intensity = 3.2f;
            glow.range = 12f;
            glow.shadows = LightShadows.None;

            GameObject exitVolume = new GameObject("First Seal Recovery Trigger");
            exitVolume.transform.SetParent(worldRoot, false);
            exitVolume.transform.position = center + new Vector3(0f, 1.5f, 0.1f);
            BoxCollider volume = exitVolume.AddComponent<BoxCollider>();
            volume.isTrigger = true;
            volume.size = new Vector3(4.5f, 3.2f, 3.2f);

            Rigidbody triggerBody = exitVolume.AddComponent<Rigidbody>();
            triggerBody.isKinematic = true;
            triggerBody.useGravity = false;
            triggerBody.interpolation = RigidbodyInterpolation.None;
            triggerBody.collisionDetectionMode = CollisionDetectionMode.Discrete;

            exitTrigger = exitVolume.AddComponent<RegionExitTrigger>();
        }

        private void BuildStoryNpcs()
        {
            CreateStoryNpc(
                "NPC_Digital_Archivist",
                "Characters/Digital.vrm",
                "THE ARCHIVIST",
                "The seal needs a measured shadow. Use the bronze console and turn the light ten degrees at a time.",
                new Vector3(-7.8f, 0f, -4.6f),
                38f);

            CreateStoryNpc(
                "NPC_Altered_Cartographer",
                "Characters/Altered.vrm",
                "THE CARTOGRAPHER",
                "The obelisk casts the shape. The pale plate beyond it is where the shadow must land.",
                new Vector3(11.2f, 0f, 5.8f),
                -90f);

            CreateStoryNpc(
                "NPC_Xzander_Sentinel",
                "Characters/Xzander.vrm",
                "THE SENTINEL",
                "The First Seal guards the route to the Ashen Citadel. Restore it, then cross the raised gate.",
                new Vector3(-11.4f, 0f, 7.4f),
                135f);

            CreateStoryNpc(
                "NPC_Surya_Stargazer",
                "Characters/Optional/Surya.vrm",
                "THE STARGAZER",
                "The eclipse has hidden the constellations, not erased them. Align the bronze needle and the first star-mark will answer.",
                new Vector3(-14.2f, 0f, 2.2f),
                65f);

            if (storyNpcLoaders.Count > 0)
                StartCoroutine(LoadStoryNpcAssetsSequentially());
        }

        private void CreateStoryNpc(
            string objectName,
            string streamingAssetsPath,
            string characterName,
            string dialogue,
            Vector3 position,
            float yaw)
        {
            GameObject npc = new GameObject(objectName);
            npc.transform.SetParent(worldRoot, false);
            npc.transform.position = position;
            npc.transform.rotation = Quaternion.Euler(0f, yaw, 0f);

            CapsuleCollider bodyCollider = npc.AddComponent<CapsuleCollider>();
            bodyCollider.height = 1.8f;
            bodyCollider.radius = 0.32f;
            bodyCollider.center = new Vector3(0f, 0.9f, 0f);
            bodyCollider.direction = 1;
            bodyCollider.enabled = false;

            VrmNpcRuntimeLoader loader = npc.AddComponent<VrmNpcRuntimeLoader>();
            // The NPC root already owns its initial yaw and look-at behavior; avoid applying yaw twice to the VRM child.
            loader.Configure(streamingAssetsPath, 1.8f, 0f);
            storyNpcLoaders.Add(loader);

            StoryNpcInteraction interaction = npc.AddComponent<StoryNpcInteraction>();
            interaction.ConfigureDialogue(characterName, dialogue);
            interaction.enabled = false;

            loader.NpcLoaded += _ =>
            {
                bodyCollider.enabled = true;
                interaction.enabled = true;
                interaction.Configure(playerMotor, hud);
            };
        }

        private System.Collections.IEnumerator LoadStoryNpcAssetsSequentially()
        {
            // Let the hero loader start first, then avoid overlapping large VRM conversions on Android.
            yield return null;
            while (heroLoader != null && heroLoader.IsLoading)
                yield return null;

            for (int i = 0; i < storyNpcLoaders.Count; i++)
            {
                VrmNpcRuntimeLoader loader = storyNpcLoaders[i];
                if (loader == null || loader.IsLoaded)
                    continue;

                loader.LoadNpcNow();
                while (loader != null && loader.IsLoading)
                    yield return null;

                // Give Unity one frame to release transient import data before the next model starts.
                yield return null;
            }
        }

        private void BuildInputAndHud()
        {
            EventSystem eventSystem = FindObjectOfType<EventSystem>();
            if (eventSystem == null)
            {
                GameObject eventSystemObject = new GameObject("EventSystem");
                eventSystem = eventSystemObject.AddComponent<EventSystem>();
            }

            if (eventSystem.GetComponent<InputSystemUIInputModule>() == null)
            {
                InputSystemUIInputModule module = eventSystem.gameObject.AddComponent<InputSystemUIInputModule>();
                module.AssignDefaultActions();
            }

            Canvas canvas = FindObjectOfType<Canvas>();
            if (canvas == null)
            {
                GameObject canvasObject = new GameObject("THE_SHADE_UI", typeof(Canvas), typeof(CanvasScaler));
                canvas = canvasObject.GetComponent<Canvas>();
                canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            }

            if (canvas.GetComponent<GraphicRaycaster>() == null)
                canvas.gameObject.AddComponent<GraphicRaycaster>();

            CanvasScaler scaler = canvas.GetComponent<CanvasScaler>();
            if (scaler == null)
                scaler = canvas.gameObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;

            hud = gameObject.AddComponent<MobileGameHUD>();
            hud.Configure(Camera.main != null ? Camera.main.GetComponent<OrbitCameraRig>() : FindObjectOfType<OrbitCameraRig>());
        }

        private bool IsPlayerAtLightConsole()
        {
            return lightConsole != null
                && playerRoot != null
                && Vector3.Distance(playerRoot.position, lightConsole.position) <= 4.2f;
        }

        private void HandlePlayerInteract()
        {
            if (gateOpening || puzzleSequence == null || puzzleSequence.IsSolved)
                return;

            if (!IsPlayerAtLightConsole())
            {
                SetStatus("Move to the bronze console beside the central astronomical instrument.");
                return;
            }

            SetStatus("LIGHT CONSOLE ACTIVE. Use Q / E or the −10° / +10° touch controls to align the obelisk shadow.");
        }

        private void RotatePuzzleLight(int steps)
        {
            if (gateOpening || puzzleSequence == null || puzzleSequence.IsSolved || puzzleSun == null)
                return;

            if (!IsPlayerAtLightConsole())
            {
                SetStatus("Reach the bronze light console and press USE before rotating the light.");
                return;
            }

            float currentYaw = Mathf.DeltaAngle(0f, puzzleSun.transform.eulerAngles.y);
            float nextYaw = Mathf.Repeat(currentYaw + Mathf.Clamp(steps, -4, 4) * 10f, 360f);
            Vector3 angles = puzzleSun.transform.eulerAngles;
            angles.y = nextYaw;
            puzzleSun.transform.rotation = Quaternion.Euler(angles);

            if (lightNeedle != null)
                lightNeedle.localRotation = Quaternion.Euler(0f, nextYaw, 0f);
            if (astronomicalRing != null)
                astronomicalRing.localRotation = Quaternion.Euler(0f, nextYaw * 0.35f, 0f);

            PlayGameplaySfx(ProceduralSoundLibrary.LightClick);
            SetStatus("LIGHT " + Mathf.RoundToInt(nextYaw) + "°  •  Align the obelisk shadow with the first seal.");
        }

        private void HandlePuzzleSolved()
        {
            PlayGameplaySfx(ProceduralSoundLibrary.SealChime);
            SetStatus("FIRST SEAL RESTORED. The observatory gate is opening.");
        }

        private void Update()
        {
            if (!built)
                return;

            if (exitCore != null && !regionCompleted)
                exitCore.Rotate(Vector3.up, 22f * Time.deltaTime, Space.World);

            if (hud != null && receiver != null)
                hud.SetShadowProgress(receiver.ShadowCoverage, receiver.RequiredShadowCoverage, receiver.IsActive);

            if (gateOpening || puzzleSequence == null || !puzzleSequence.IsSolved)
                return;

            gateOpening = true;
            StartCoroutine(OpenGate());
        }

        private void HandleRegionExit(ThirdPersonMotor motor)
        {
            if (regionCompleted || puzzleSequence == null || !puzzleSequence.IsSolved)
                return;

            regionCompleted = true;
            motor.SetMovementEnabled(false);
            SetStatus("FIRST SEAL RECOVERED. The route to the Ashen Citadel is now open.");
        }

        private System.Collections.IEnumerator OpenGate()
        {
            PlayGameplaySfx(ProceduralSoundLibrary.GateRumble);
            SetStatus("Puzzle solved. The observatory gate is opening.");
            Vector3 start = gateBarrier.transform.position;
            Vector3 end = start + Vector3.up * 5.2f;
            float elapsed = 0f;
            const float duration = 2.4f;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(elapsed / duration));
                gateBarrier.transform.position = Vector3.Lerp(start, end, t);
                yield return null;
            }

            gateBarrier.transform.position = end;
            SetStatus("The route into the observatory is open. Continue exploring.");
        }

        private void BuildArch(string objectName, Vector3 position, float width, float height, float depth, Material stone, Material trim)
        {
            if (TrySpawnImportedPrefab("arch", objectName, position, width, height))
                return;

            float radius = width * 0.5f - 0.85f;
            BuildColumn(objectName + " Left Pier", position + new Vector3(-radius, 0f, 0f), height * 0.68f, 0.62f, stone);
            BuildColumn(objectName + " Right Pier", position + new Vector3(radius, 0f, 0f), height * 0.68f, 0.62f, stone);
            CreateBox(objectName + " Lintel", position + new Vector3(0f, height * 0.69f, 0f), new Vector3(width, 0.55f, depth), trim, true);

            for (int i = 0; i <= 10; i++)
            {
                float angle = Mathf.Lerp(180f, 0f, i / 10f) * Mathf.Deg2Rad;
                float x = Mathf.Cos(angle) * radius;
                float y = height * 0.55f + Mathf.Sin(angle) * radius * 0.74f;
                GameObject voussoir = CreateBox(
                    objectName + " Arch Stone " + i,
                    position + new Vector3(x, y, 0f),
                    new Vector3(0.82f, 0.72f, depth),
                    i % 2 == 0 ? stone : trim,
                    true);
                voussoir.transform.rotation = Quaternion.Euler(0f, 0f, 90f - angle * Mathf.Rad2Deg);
            }
        }

        private void BuildWallSegment(string objectName, Vector3 center, Vector3 size, Material fallbackMaterial)
        {
            Vector3 basePosition = center - Vector3.up * (size.y * 0.5f);
            if (TrySpawnImportedPrefab("wall", objectName, basePosition, Mathf.Max(size.x, size.z), size.y))
                return;

            CreateBox(objectName, center, size, fallbackMaterial, true);
        }

        private void BuildColumn(string objectName, Vector3 position, float height, float radius, Material material)
        {
            if (TrySpawnImportedPrefab("column", objectName, position, radius * 2f, height))
                return;

            CreateCylinder(objectName + " Shaft", position + Vector3.up * (height * 0.5f), new Vector3(radius * 2f, height * 0.5f, radius * 2f), material, true);
            CreateCylinder(objectName + " Base", position + Vector3.up * 0.18f, new Vector3(radius * 2.5f, 0.18f, radius * 2.5f), material, true);
            CreateBox(objectName + " Capital", position + Vector3.up * (height + 0.12f), new Vector3(radius * 2.4f, 0.24f, radius * 2.4f), material, true);
        }

        private bool TrySpawnImportedPrefab(string keyword, string objectName, Vector3 position, float targetWidth, float targetHeight)
        {
            if (importedAltarRuinsPrefabs == null || importedAltarRuinsPrefabs.Length == 0)
                return false;

            GameObject prefab = null;
            for (int i = 0; i < importedAltarRuinsPrefabs.Length; i++)
            {
                GameObject candidate = importedAltarRuinsPrefabs[i];
                if (candidate != null && candidate.name.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    prefab = candidate;
                    break;
                }
            }

            if (prefab == null)
                return false;

            GameObject instance = Instantiate(prefab, worldRoot);
            instance.name = objectName + " — Altar Ruins Asset";
            instance.transform.position = position;
            ConvertImportedMaterials(instance);

            if (TryGetBounds(instance.transform, out Bounds bounds))
            {
                float horizontalSize = Mathf.Max(bounds.size.x, bounds.size.z);
                float scaleByWidth = horizontalSize > 0.05f ? targetWidth / horizontalSize : 1f;
                float scaleByHeight = bounds.size.y > 0.05f ? targetHeight / bounds.size.y : scaleByWidth;
                float factor = Mathf.Clamp(Mathf.Min(scaleByWidth, scaleByHeight), 0.15f, 4f);
                instance.transform.localScale *= factor;

                if (TryGetBounds(instance.transform, out Bounds scaled))
                    instance.transform.position += new Vector3(position.x - scaled.center.x, position.y - scaled.min.y, position.z - scaled.center.z);
            }

            return true;
        }


        private static void ConvertImportedMaterials(GameObject root)
        {
            Shader urpShader = Shader.Find("Universal Render Pipeline/Lit");
            if (urpShader == null)
                return;

            Renderer[] renderers = root.GetComponentsInChildren<Renderer>(true);
            for (int rendererIndex = 0; rendererIndex < renderers.Length; rendererIndex++)
            {
                Renderer renderer = renderers[rendererIndex];
                if (renderer == null)
                    continue;

                Material[] sourceMaterials = renderer.sharedMaterials;
                Material[] convertedMaterials = new Material[sourceMaterials.Length];
                bool changed = false;

                for (int materialIndex = 0; materialIndex < sourceMaterials.Length; materialIndex++)
                {
                    Material source = sourceMaterials[materialIndex];
                    if (source == null)
                        continue;

                    string shaderName = source.shader != null ? source.shader.name : string.Empty;
                    if (shaderName.StartsWith("Universal Render Pipeline/", StringComparison.Ordinal)
                        || shaderName.IndexOf("Universal Render Pipeline", StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        convertedMaterials[materialIndex] = source;
                        continue;
                    }

                    bool isBuiltInStandard = shaderName == "Standard"
                        || shaderName.StartsWith("Legacy Shaders/", StringComparison.Ordinal);
                    if (!isBuiltInStandard)
                    {
                        convertedMaterials[materialIndex] = source;
                        continue;
                    }

                    int sourceId = source.GetInstanceID();
                    if (ConvertedMaterialCache.TryGetValue(sourceId, out Material cached) && cached != null)
                    {
                        convertedMaterials[materialIndex] = cached;
                        changed = true;
                        continue;
                    }

                    bool usesSpecularWorkflow = source.IsKeywordEnabled("_SPECGLOSSMAP")
                        || (source.HasProperty("_SpecGlossMap") && source.GetTexture("_SpecGlossMap") != null);
                    Shader targetShader = usesSpecularWorkflow
                        ? Shader.Find("Universal Render Pipeline/Simple Lit")
                        : urpShader;
                    if (targetShader == null)
                        targetShader = urpShader;

                    Material converted = new Material(targetShader)
                    {
                        name = source.name + " (URP Runtime)"
                    };

                    if (source.HasProperty("_Color") && converted.HasProperty("_BaseColor"))
                        converted.SetColor("_BaseColor", source.GetColor("_Color"));
                    if (source.HasProperty("_MainTex") && converted.HasProperty("_BaseMap"))
                    {
                        converted.SetTexture("_BaseMap", source.GetTexture("_MainTex"));
                        converted.SetTextureScale("_BaseMap", source.GetTextureScale("_MainTex"));
                        converted.SetTextureOffset("_BaseMap", source.GetTextureOffset("_MainTex"));
                    }
                    if (source.HasProperty("_BumpMap") && converted.HasProperty("_BumpMap"))
                    {
                        converted.SetTexture("_BumpMap", source.GetTexture("_BumpMap"));
                        converted.EnableKeyword("_NORMALMAP");
                    }
                    if (source.HasProperty("_BumpScale") && converted.HasProperty("_BumpScale"))
                        converted.SetFloat("_BumpScale", source.GetFloat("_BumpScale"));
                    if (usesSpecularWorkflow)
                    {
                        if (source.HasProperty("_SpecGlossMap") && converted.HasProperty("_SpecGlossMap"))
                        {
                            converted.SetTexture("_SpecGlossMap", source.GetTexture("_SpecGlossMap"));
                            converted.EnableKeyword("_SPECGLOSSMAP");
                        }
                        if (source.HasProperty("_SpecColor") && converted.HasProperty("_SpecColor"))
                            converted.SetColor("_SpecColor", source.GetColor("_SpecColor"));
                    }
                    else
                    {
                        if (source.HasProperty("_Metallic") && converted.HasProperty("_Metallic"))
                            converted.SetFloat("_Metallic", source.GetFloat("_Metallic"));
                        if (source.HasProperty("_MetallicGlossMap") && converted.HasProperty("_MetallicGlossMap"))
                            converted.SetTexture("_MetallicGlossMap", source.GetTexture("_MetallicGlossMap"));
                    }
                    if (source.HasProperty("_Glossiness") && converted.HasProperty("_Smoothness"))
                        converted.SetFloat("_Smoothness", source.GetFloat("_Glossiness"));
                    if (source.HasProperty("_Cutoff") && converted.HasProperty("_Cutoff"))
                        converted.SetFloat("_Cutoff", source.GetFloat("_Cutoff"));
                    if (source.IsKeywordEnabled("_ALPHATEST_ON") && converted.HasProperty("_AlphaClip"))
                    {
                        converted.SetFloat("_AlphaClip", 1f);
                        converted.EnableKeyword("_ALPHATEST_ON");
                    }
                    if ((source.IsKeywordEnabled("_ALPHABLEND_ON") || source.IsKeywordEnabled("_ALPHAPREMULTIPLY_ON"))
                        && converted.HasProperty("_Surface"))
                    {
                        converted.SetFloat("_Surface", 1f);
                        converted.renderQueue = source.renderQueue;
                    }
                    if (source.HasProperty("_OcclusionMap") && converted.HasProperty("_OcclusionMap"))
                        converted.SetTexture("_OcclusionMap", source.GetTexture("_OcclusionMap"));
                    if (source.HasProperty("_OcclusionStrength") && converted.HasProperty("_OcclusionStrength"))
                        converted.SetFloat("_OcclusionStrength", source.GetFloat("_OcclusionStrength"));
                    if (source.HasProperty("_EmissionColor") && converted.HasProperty("_EmissionColor"))
                    {
                        converted.SetColor("_EmissionColor", source.GetColor("_EmissionColor"));
                        if (source.IsKeywordEnabled("_EMISSION"))
                            converted.EnableKeyword("_EMISSION");
                    }

                    converted.renderQueue = source.renderQueue;
                    ConvertedMaterialCache[sourceId] = converted;
                    convertedMaterials[materialIndex] = converted;
                    changed = true;
                }

                if (changed)
                    renderer.sharedMaterials = convertedMaterials;
            }
        }

        private GameObject CreateBox(string objectName, Vector3 position, Vector3 scale, Material material, bool withCollider)
        {
            GameObject box = GameObject.CreatePrimitive(PrimitiveType.Cube);
            box.name = objectName;
            box.transform.SetParent(worldRoot, true);
            box.transform.position = position;
            box.transform.localScale = scale;
            Renderer renderer = box.GetComponent<Renderer>();
            if (renderer != null)
                renderer.sharedMaterial = material;
            if (!withCollider)
            {
                Collider collider = box.GetComponent<Collider>();
                if (collider != null)
                    Destroy(collider);
            }
            return box;
        }

        private GameObject CreateCylinder(string objectName, Vector3 position, Vector3 scale, Material material, bool withCollider)
        {
            GameObject cylinder = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            cylinder.name = objectName;
            cylinder.transform.SetParent(worldRoot, true);
            cylinder.transform.position = position;
            cylinder.transform.localScale = scale;
            Renderer renderer = cylinder.GetComponent<Renderer>();
            if (renderer != null)
                renderer.sharedMaterial = material;
            if (!withCollider)
            {
                Collider collider = cylinder.GetComponent<Collider>();
                if (collider != null)
                    Destroy(collider);
            }
            return cylinder;
        }

        private GameObject CreateSphere(string objectName, Vector3 position, float diameter, Material material, bool withCollider)
        {
            return CreatePrimitiveVisual(PrimitiveType.Sphere, objectName, position, Vector3.one * diameter, material, worldRoot, withCollider);
        }

        private static GameObject CreatePrimitiveVisual(
            PrimitiveType type,
            string objectName,
            Vector3 localPosition,
            Vector3 localScale,
            Material material,
            Transform parent,
            bool withCollider = false)
        {
            GameObject visual = GameObject.CreatePrimitive(type);
            visual.name = objectName;
            visual.transform.SetParent(parent, false);
            visual.transform.localPosition = localPosition;
            visual.transform.localScale = localScale;
            Renderer renderer = visual.GetComponent<Renderer>();
            if (renderer != null)
                renderer.sharedMaterial = material;

            if (!withCollider)
            {
                Collider collider = visual.GetComponent<Collider>();
                if (collider != null)
                    Destroy(collider);
            }

            return visual;
        }

        private static Material CreateMaterial(Color color, float metallic, float smoothness, Color? emission = null)
        {
            bool usingUrp = GraphicsSettings.currentRenderPipeline is UniversalRenderPipelineAsset;
            Shader shader = Shader.Find(usingUrp ? "Universal Render Pipeline/Lit" : "Standard");
            if (shader == null)
                shader = Shader.Find("Standard");

            Material material = new Material(shader);
            material.name = "THE_SHADE_Runtime_" + ColorUtility.ToHtmlStringRGB(color);
            if (material.HasProperty("_BaseColor"))
                material.SetColor("_BaseColor", color);
            if (material.HasProperty("_Color"))
                material.SetColor("_Color", color);
            if (material.HasProperty("_Metallic"))
                material.SetFloat("_Metallic", metallic);
            if (material.HasProperty("_Smoothness"))
                material.SetFloat("_Smoothness", smoothness);

            if (emission.HasValue)
            {
                material.EnableKeyword("_EMISSION");
                if (material.HasProperty("_EmissionColor"))
                    material.SetColor("_EmissionColor", emission.Value);
            }

            return material;
        }

        private static bool TryGetBounds(Transform root, out Bounds bounds)
        {
            Renderer[] renderers = root.GetComponentsInChildren<Renderer>(true);
            bool hasBounds = false;
            bounds = new Bounds(root.position, Vector3.zero);

            for (int i = 0; i < renderers.Length; i++)
            {
                if (renderers[i] == null || !renderers[i].enabled)
                    continue;

                if (!hasBounds)
                {
                    bounds = renderers[i].bounds;
                    hasBounds = true;
                }
                else
                {
                    bounds.Encapsulate(renderers[i].bounds);
                }
            }

            return hasBounds;
        }

        private void PlayGameplaySfx(AudioClip clip)
        {
            if (gameplaySfx == null || clip == null)
                return;
            gameplaySfx.PlayOneShot(clip);
        }

        private void SetStatus(string message)
        {
            if (hud != null)
                hud.SetStatus(message);
        }
    }

}