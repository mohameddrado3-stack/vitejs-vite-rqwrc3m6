using UnityEditor;
using UnityEditor.Build;
using UnityEngine;
using UnityEngine.Rendering;

namespace TheShade.EditorTools
{
    public static class AndroidProjectConfigurator
    {
        private const string PackageIdentifier = "com.theshade.game";

        [MenuItem("THE SHADE/Setup/Apply Android Production Defaults")]
        public static void ApplyAndroidProductionDefaults()
        {
            PlayerSettings.productName = "THE SHADE";
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, PackageIdentifier);
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel26;
            PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevel36;
            PlayerSettings.colorSpace = ColorSpace.Linear;
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
            PlayerSettings.allowedAutorotateToPortrait = false;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
            PlayerSettings.allowedAutorotateToLandscapeLeft = true;
            PlayerSettings.allowedAutorotateToLandscapeRight = true;
            PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.Android, false);
            PlayerSettings.SetGraphicsAPIs(BuildTarget.Android,
                new[] { GraphicsDeviceType.Vulkan, GraphicsDeviceType.OpenGLES3 });

            EditorUserBuildSettings.androidBuildSubtarget = MobileTextureSubtarget.ASTC;
            PlayerSettings.stripEngineCode = true;
            AssetDatabase.SaveAssets();

            EditorUtility.DisplayDialog(
                "THE SHADE — Android Setup",
                "Android defaults applied: ARM64, IL2CPP, Vulkan with OpenGL ES fallback, ASTC, Linear colour and landscape-only orientation (portrait rotation disabled).\n\nOne manual step remains: open Edit > Project Settings > Player > Other Settings > Configuration, set Active Input Handling to Input System Package (New), then restart Unity. The Android build guard will block a build if the Input System backend is not active.",
                "OK");
        }
    }
}
