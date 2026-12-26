using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.Build.Profile;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using TheShade.Runtime;

namespace TheShade.EditorTools
{
    public sealed class AndroidReleaseReadinessGate : IPreprocessBuildWithReport
    {
        private const string FirstRegionScene = "Assets/Scenes/DrownedObservatory.unity";
        private const string CharacterDirectory = "Assets/StreamingAssets/Characters";

        public int callbackOrder => 900;

        public void OnPreprocessBuild(BuildReport report)
        {
            if (report.summary.platform != BuildTarget.Android)
                return;

            bool developmentBuild = (report.summary.options & BuildOptions.Development) != 0;
            List<string> blockers = CollectBlockers();

            if (developmentBuild)
            {
                if (blockers.Count > 0)
                {
                    string separator = System.Environment.NewLine + "- ";
                    Debug.LogWarning("THE SHADE development build has release blockers:" + separator + string.Join(separator, blockers));
                }
                return;
            }

            if (blockers.Count > 0)
            {
                throw new BuildFailedException(
                    "THE SHADE Android Release blocked. Resolve these items before shipping:"
                    + System.Environment.NewLine + "- "
                    + string.Join(System.Environment.NewLine + "- ", blockers));
            }
        }

        [MenuItem("THE SHADE/Release/Validate Android Release Readiness")]
        public static void ValidateFromMenu()
        {
            List<string> blockers = CollectBlockers();
            if (blockers.Count == 0)
            {
                EditorUtility.DisplayDialog(
                    "THE SHADE — Release Readiness",
                    "No static release blockers were found. This does not replace Unity Play Mode or physical Android testing.",
                    "OK");
                return;
            }

            EditorUtility.DisplayDialog(
                "THE SHADE — Release Blockers",
                blockers.Count + " item(s) must be resolved before an Android Release build:"
                + System.Environment.NewLine + System.Environment.NewLine + "• "
                + string.Join(System.Environment.NewLine + "• ", blockers),
                "OK");
        }

        private static bool IsFirstRegionInActiveBuildSceneList()
        {
            BuildProfile profile = BuildProfile.GetActiveBuildProfile();
            EditorBuildSettingsScene[] scenes = profile != null
                ? profile.GetScenesForBuild()
                : EditorBuildSettings.scenes;

            return scenes != null && scenes.Any(scene =>
                scene.enabled && scene.path == FirstRegionScene);
        }

        private static bool HasAssignedHeroAnimatorController()
        {
            Scene scene = SceneManager.GetSceneByPath(FirstRegionScene);
            bool openedForValidation = false;

            try
            {
                if (!scene.IsValid() || !scene.isLoaded)
                {
                    scene = EditorSceneManager.OpenScene(FirstRegionScene, OpenSceneMode.Additive);
                    openedForValidation = true;
                }

                GameObject[] roots = scene.GetRootGameObjects();
                for (int i = 0; i < roots.Length; i++)
                {
                    DrownedObservatoryRuntimeBuilder[] builders =
                        roots[i].GetComponentsInChildren<DrownedObservatoryRuntimeBuilder>(true);

                    for (int j = 0; j < builders.Length; j++)
                    {
                        SerializedObject serialized = new SerializedObject(builders[j]);
                        SerializedProperty controller = serialized.FindProperty("heroAnimatorController");
                        if (controller != null && controller.objectReferenceValue is RuntimeAnimatorController)
                            return true;
                    }
                }

                return false;
            }
            catch (System.Exception exception)
            {
                Debug.LogError("THE SHADE could not inspect the generated hero Animator assignment: " + exception.Message);
                return false;
            }
            finally
            {
                if (openedForValidation && scene.IsValid() && scene.isLoaded)
                    EditorSceneManager.CloseScene(scene, true);
            }
        }

        private static List<string> CollectBlockers()
        {
            List<string> errors = new List<string>();

            if (!File.Exists(FirstRegionScene))
                errors.Add("The Drowned Observatory scene is missing. Run THE SHADE → Environment → Create or Repair Playable Drowned Observatory.");

            if (!IsFirstRegionInActiveBuildSceneList())
                errors.Add("The Drowned Observatory scene is not enabled in the active Build Profile/global build scene list.");

            if (File.Exists(FirstRegionScene) && !HasAssignedHeroAnimatorController())
                errors.Add("The generated Drowned Observatory scene has no Hero Animator Controller assigned. Import Humanoid clips, build the controller, then save the scene.");

            if (!(GraphicsSettings.defaultRenderPipeline is UniversalRenderPipelineAsset))
                errors.Add("A Universal Render Pipeline asset is not assigned in Project Settings → Graphics.");

            if (PlayerSettings.defaultInterfaceOrientation != UIOrientation.LandscapeLeft)
                errors.Add("Default orientation must be Landscape Left.");
            if (PlayerSettings.allowedAutorotateToPortrait || PlayerSettings.allowedAutorotateToPortraitUpsideDown)
                errors.Add("Portrait auto-rotation must be disabled.");

            if ((PlayerSettings.Android.targetArchitectures & AndroidArchitecture.ARM64) != AndroidArchitecture.ARM64)
                errors.Add("Android ARM64 architecture is not enabled.");

            if (PlayerSettings.GetScriptingBackend(NamedBuildTarget.Android) != ScriptingImplementation.IL2CPP)
                errors.Add("Android scripting backend must be IL2CPP.");

            if (PlayerSettings.colorSpace != ColorSpace.Linear)
                errors.Add("Color Space must be Linear.");

            string packageId = PlayerSettings.GetApplicationIdentifier(NamedBuildTarget.Android);
            if (string.IsNullOrWhiteSpace(packageId)
                || packageId.Contains("com.DefaultCompany")
                || packageId.EndsWith(".ProductName"))
                errors.Add("Set a final unique Android Application Identifier before release.");

            string[] requiredCharacters = { "Alloy.vrm", "Digital.vrm", "Altered.vrm", "Xzander.vrm" };
            List<string> characterIssues = CharacterPackInstaller.ValidateInstalledFiles();
            if (characterIssues.Count > 0)
                errors.Add("Required VRM files (" + string.Join(", ", requiredCharacters) + ") failed pack validation.");
            for (int i = 0; i < characterIssues.Count; i++)
                errors.Add("Character pack: " + characterIssues[i]);

            string[] animatorGuids = AssetDatabase.FindAssets("t:AnimatorController");
            if (animatorGuids.Length == 0)
                errors.Add("No Humanoid Animator Controller exists. Import movement clips and run THE SHADE → Character → Build Runtime VRM Animator Controller.");

            string[] prefabGuids = AssetDatabase.FindAssets("t:Prefab");
            string[] modelGuids = AssetDatabase.FindAssets("t:Model");
            bool hasAltarRuins = prefabGuids
                .Concat(modelGuids)
                .Distinct()
                .Select(AssetDatabase.GUIDToAssetPath)
                .Any(path =>
                {
                    string normalized = path.ToLowerInvariant();
                    return (normalized.Contains("altar") && normalized.Contains("ruins"))
                        || normalized.Contains("underhill");
                });
            if (!hasAltarRuins)
                errors.Add("The user-selected Altar Ruins Free package is not imported. Import it and run THE SHADE → Environment → Bind Imported Altar Ruins Prefabs.");

            return errors;
        }
    }
}