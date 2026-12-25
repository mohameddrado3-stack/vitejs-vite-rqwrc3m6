using System.IO;
using System.Text.RegularExpressions;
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
            PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.Android, false);
            PlayerSettings.SetGraphicsAPIs(
                BuildTarget.Android,
                new[] { GraphicsDeviceType.Vulkan, GraphicsDeviceType.OpenGLES3 });

            EditorUserBuildSettings.androidBuildSubtarget = MobileTextureSubtarget.ASTC;
            PlayerSettings.stripEngineCode = true;

            bool inputBackendUpdated = EnableNewInputSystemBackend();
            AssetDatabase.SaveAssets();

            string message =
                "Android defaults applied: ARM64, IL2CPP, Vulkan with OpenGL ES fallback, ASTC, Linear colour and landscape orientation.";

            if (!inputBackendUpdated)
            {
                message += "\nThe Input System backend setting could not be changed automatically. Open Project Settings > Player > Active Input Handling and choose Input System Package (New), then restart Unity.";
            }
            else
            {
                message += "\nThe Input System backend was set to New. Restart Unity if the Editor requests it.";
            }

            EditorUtility.DisplayDialog("THE SHADE — Android Setup", message, "OK");
        }

        private static bool EnableNewInputSystemBackend()
        {
            string projectRoot = Directory.GetParent(Application.dataPath).FullName;
            string settingsPath = Path.Combine(projectRoot, "ProjectSettings", "ProjectSettings.asset");

            if (!File.Exists(settingsPath))
                return false;

            string settings = File.ReadAllText(settingsPath);
            Regex settingLine = new Regex(@"(?m)^(\s*activeInputHandler:\s*)\d+\s*$");

            if (settingLine.IsMatch(settings))
            {
                settings = settingLine.Replace(settings, "${1}1", 1);
            }
            else
            {
                Regex playerSettingsHeader = new Regex(@"(?m)^PlayerSettings:\s*$");
                if (!playerSettingsHeader.IsMatch(settings))
                    return false;

                settings = playerSettingsHeader.Replace(
                    settings,
                    "PlayerSettings:\n  activeInputHandler: 1",
                    1);
            }

            File.WriteAllText(settingsPath, settings);
            AssetDatabase.Refresh(ImportAssetOptions.ForceUpdate);
            return true;
        }
    }
}
