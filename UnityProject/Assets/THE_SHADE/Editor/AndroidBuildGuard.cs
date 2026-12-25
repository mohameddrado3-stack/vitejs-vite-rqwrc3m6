using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace TheShade.EditorTools
{
    public sealed class AndroidBuildGuard : IPreprocessBuildWithReport
    {
        public int callbackOrder => -1000;

        public void OnPreprocessBuild(BuildReport report)
        {
            if (report.summary.platform != BuildTarget.Android)
                return;

            List<string> errors = new List<string>();

#if !ENABLE_INPUT_SYSTEM
            errors.Add("The Input System backend is not enabled. Set Active Input Handling to Input System Package (New).");
#endif

            if (!(GraphicsSettings.currentRenderPipeline is UniversalRenderPipelineAsset))
                errors.Add("No active URP asset is assigned. Create a URP Asset and assign it in Project Settings > Graphics.");

            if (PlayerSettings.GetScriptingBackend(NamedBuildTarget.Android) != ScriptingImplementation.IL2CPP)
                errors.Add("Android scripting backend must be IL2CPP.");

            if ((PlayerSettings.Android.targetArchitectures & AndroidArchitecture.ARM64) == 0)
                errors.Add("ARM64 must be enabled for the Android target.");

            if (PlayerSettings.colorSpace != ColorSpace.Linear)
                errors.Add("Project colour space must be Linear.");

            if (PlayerSettings.defaultInterfaceOrientation != UIOrientation.LandscapeLeft
                && PlayerSettings.defaultInterfaceOrientation != UIOrientation.LandscapeRight)
                errors.Add("THE SHADE is a landscape-only game. Set Default Orientation to Landscape Left or Landscape Right.");

            if (PlayerSettings.allowedAutorotateToPortrait || PlayerSettings.allowedAutorotateToPortraitUpsideDown)
                errors.Add("Portrait autorotation must be disabled for THE SHADE.");

            if (!PlayerSettings.allowedAutorotateToLandscapeLeft && !PlayerSettings.allowedAutorotateToLandscapeRight)
                errors.Add("At least one landscape autorotation direction must remain enabled.");

            GraphicsDeviceType[] apis = PlayerSettings.GetGraphicsAPIs(BuildTarget.Android);
            bool hasVulkan = false;
            bool hasOpenGLES = false;

            for (int i = 0; i < apis.Length; i++)
            {
                hasVulkan |= apis[i] == GraphicsDeviceType.Vulkan;
                hasOpenGLES |= apis[i] == GraphicsDeviceType.OpenGLES3;
            }

            if (!hasVulkan || !hasOpenGLES)
                errors.Add("Configure Vulkan as the primary graphics API and OpenGL ES 3 as the fallback.");

            if (EditorUserBuildSettings.androidBuildSubtarget != MobileTextureSubtarget.ASTC)
                errors.Add("Android texture compression must be ASTC for the current production profile.");

            if (errors.Count == 0)
                return;

            string message = "THE SHADE Android build was stopped because production settings are incomplete:\n";
            for (int i = 0; i < errors.Count; i++)
                message += "\n• " + errors[i];

            throw new BuildFailedException(message);
        }
    }
}
