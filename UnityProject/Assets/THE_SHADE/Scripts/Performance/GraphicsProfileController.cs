using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace TheShade.Performance
{
    public sealed class GraphicsProfileController : MonoBehaviour
    {
        public enum GraphicsTier { Low, Balanced, High }

        [Serializable]
        public sealed class Profile
        {
            [Range(0.55f, 1.1f)] public float renderScale = 1f;
            [Min(8f)] public float shadowDistance = 28f;
            [Range(0.35f, 2f)] public float lodBias = 1f;
            [Range(1, 8)] public int msaaSamples = 2;
            [Range(24, 60)] public int targetFrameRate = 30;
        }

        [SerializeField] private UniversalRenderPipelineAsset activePipeline;
        [SerializeField] private Profile low = new Profile
        {
            renderScale = 0.72f,
            shadowDistance = 16f,
            lodBias = 0.65f,
            msaaSamples = 1,
            targetFrameRate = 30
        };
        [SerializeField] private Profile balanced = new Profile
        {
            renderScale = 0.88f,
            shadowDistance = 28f,
            lodBias = 1f,
            msaaSamples = 2,
            targetFrameRate = 60
        };
        [SerializeField] private Profile high = new Profile
        {
            renderScale = 1f,
            shadowDistance = 45f,
            lodBias = 1.35f,
            msaaSamples = 4,
            targetFrameRate = 60
        };

        private void Awake()
        {
            if (activePipeline == null)
                activePipeline = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
        }

        public void Apply(GraphicsTier tier)
        {
            Profile profile = tier switch
            {
                GraphicsTier.Low => low,
                GraphicsTier.High => high,
                _ => balanced
            };

            QualitySettings.vSyncCount = 0;
            QualitySettings.lodBias = profile.lodBias;
            Application.targetFrameRate = profile.targetFrameRate;

            if (activePipeline == null)
                activePipeline = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;

            if (activePipeline == null)
            {
                Debug.LogError("THE SHADE graphics profile cannot find the active URP asset.");
                return;
            }

            activePipeline.renderScale = profile.renderScale;
            activePipeline.shadowDistance = profile.shadowDistance;
            activePipeline.msaaSampleCount = profile.msaaSamples;
        }

        public GraphicsTier RecommendForCurrentDevice()
        {
            int memoryMb = SystemInfo.systemMemorySize;
            int graphicsMemoryMb = SystemInfo.graphicsMemorySize;
            int cpuCores = SystemInfo.processorCount;

            bool lowSystemMemory = memoryMb > 0 && memoryMb < 4000;
            bool lowCpuBudget = cpuCores > 0 && cpuCores <= 4;
            bool lowDedicatedGraphicsMemory = graphicsMemoryMb > 0 && graphicsMemoryMb < 768;

            // Some Android GPUs report zero dedicated graphics memory because they use shared system RAM.
            // Treat zero as unknown instead of incorrectly forcing every shared-memory device to Low.
            if (lowSystemMemory || lowCpuBudget || lowDedicatedGraphicsMemory)
                return GraphicsTier.Low;

            bool strongSystemMemory = memoryMb >= 8000;
            bool strongCpuBudget = cpuCores >= 8;
            bool strongGraphicsMemory = graphicsMemoryMb == 0 || graphicsMemoryMb >= 3000;

            if (strongSystemMemory && strongCpuBudget && strongGraphicsMemory)
                return GraphicsTier.High;

            return GraphicsTier.Balanced;
        }

        public void ApplyRecommendedForCurrentDevice()
        {
            Apply(RecommendForCurrentDevice());
        }
    }
}
