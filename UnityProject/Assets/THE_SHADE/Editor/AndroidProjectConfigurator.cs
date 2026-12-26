using System;
using System.Linq;
#if UNITY_6000_0_OR_NEWER
using System.Reflection;
using UnityEditor.Build.Profile;
#endif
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
            EnableInputSystemBackend();
            AssetDatabase.SaveAssets();

            EditorUtility.DisplayDialog(
                "THE SHADE — Android Setup",
                "Android defaults applied: ARM64, IL2CPP, Vulkan with OpenGL ES fallback, ASTC, Linear colour, landscape-only orientation, and the Input System backend. Restart the Editor if Unity requests it before testing touch input.",
                "OK");
        }

        public static bool EnableInputSystemBackend()
        {
            PlayerSettings settings = null;

#if UNITY_6000_0_OR_NEWER
            Type buildProfileType = typeof(BuildProfile);
            FieldInfo globalSettingsField = buildProfileType.GetField(
                "s_GlobalPlayerSettings",
                BindingFlags.Static | BindingFlags.NonPublic);

            if (globalSettingsField == null)
            {
                Debug.LogError("THE SHADE could not resolve Unity 6 global PlayerSettings. Update the Unity Editor or Input System package.");
                return false;
            }

            settings = globalSettingsField.GetValue(null) as PlayerSettings;
            BuildProfile activeProfile = BuildProfile.GetActiveBuildProfile();

            if (activeProfile != null)
            {
                FieldInfo profileSettingsField = buildProfileType.GetField(
                    "m_PlayerSettings",
                    BindingFlags.Instance | BindingFlags.NonPublic);

                if (profileSettingsField == null)
                {
                    Debug.LogError("THE SHADE could not resolve PlayerSettings overrides for the active Build Profile.");
                    return false;
                }

                PlayerSettings profileSettings = profileSettingsField.GetValue(activeProfile) as PlayerSettings;
                if (profileSettings != null)
                    settings = profileSettings;
            }
#else
            settings = Resources.FindObjectsOfTypeAll<PlayerSettings>().FirstOrDefault();
#endif

            if (settings == null)
            {
                Debug.LogError("THE SHADE could not locate the active serialized PlayerSettings object.");
                return false;
            }

            SerializedObject serialized = new SerializedObject(settings);
            SerializedProperty activeInputHandler = serialized.FindProperty("activeInputHandler");
            if (activeInputHandler == null)
            {
                Debug.LogError("THE SHADE could not find PlayerSettings.activeInputHandler.");
                return false;
            }

            activeInputHandler.intValue = 1;
            serialized.ApplyModifiedProperties();
            AssetDatabase.SaveAssets();
            return true;
        }
    }
}
