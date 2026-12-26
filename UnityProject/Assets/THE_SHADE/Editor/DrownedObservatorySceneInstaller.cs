using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Profile;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using TheShade.Runtime;

namespace TheShade.EditorTools
{
    [InitializeOnLoad]
    public static class DrownedObservatorySceneInstaller
    {
        public const string ScenePath = "Assets/Scenes/DrownedObservatory.unity";

        static DrownedObservatorySceneInstaller()
        {
            EditorApplication.delayCall += EnsurePlayableSceneExists;
        }

        [MenuItem("THE SHADE/Environment/Create or Repair Playable Drowned Observatory")]
        public static void CreateOrRepairPlayableScene()
        {
            EnsurePlayableSceneExists();
            if (File.Exists(ScenePath))
            {
                Scene scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
                if (Object.FindObjectOfType<DrownedObservatoryRuntimeBuilder>() == null)
                {
                    GameObject bootstrap = new GameObject("THE_SHADE_RuntimeBootstrap");
                    bootstrap.AddComponent<DrownedObservatoryRuntimeBuilder>();
                    Undo.RegisterCreatedObjectUndo(bootstrap, "Repair THE SHADE Runtime Bootstrap");
                }
                EnsureSceneSupportObjects(scene);
                EditorSceneManager.MarkSceneDirty(scene);
                EditorSceneManager.SaveScene(scene);
            }

            EditorUtility.DisplayDialog(
                "THE SHADE — Playable Region",
                "The Drowned Observatory scene is ready and has been added to the Android Build Settings. Press Play to start the movement, camera, touch HUD, shadow puzzle and gate sequence.",
                "OK");
        }

        [MenuItem("THE SHADE/Environment/Bind Imported Altar Ruins Prefabs")]
        public static void BindImportedAltarRuinsPrefabs()
        {
            EnsurePlayableSceneExists();

            List<GameObject> candidates = FindAltarRuinsObjects();
            if (candidates.Count == 0)
            {
                EditorUtility.DisplayDialog(
                    "THE SHADE — Altar Ruins Not Found",
                    "No imported Altar Ruins prefabs or model objects were found in the AssetDatabase. Import the user's selected Altar Ruins Free package into this Unity project, then run this command again. The playable region will continue using its procedural fallback until those source files are available.",
                    "OK");
                return;
            }

            Scene scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            DrownedObservatoryRuntimeBuilder builder = Object.FindObjectOfType<DrownedObservatoryRuntimeBuilder>();
            if (builder == null)
            {
                EditorUtility.DisplayDialog("THE SHADE", "The runtime world builder is missing from the scene. Run Create or Repair Playable Drowned Observatory first.", "OK");
                return;
            }

            SerializedObject serialized = new SerializedObject(builder);
            SerializedProperty property = serialized.FindProperty("importedAltarRuinsPrefabs");
            if (property == null)
            {
                EditorUtility.DisplayDialog("THE SHADE", "The Altar Ruins binding field was not found. Check the Unity Console for compilation errors.", "OK");
                return;
            }

            int count = Mathf.Min(candidates.Count, 48);
            property.arraySize = count;
            for (int i = 0; i < count; i++)
                property.GetArrayElementAtIndex(i).objectReferenceValue = candidates[i];

            serialized.ApplyModifiedProperties();
            EditorUtility.SetDirty(builder);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);

            EditorUtility.DisplayDialog(
                "THE SHADE — Altar Ruins Bound",
                count + " imported prefab/model objects are now assigned to the Drowned Observatory scene. The runtime builder will use matching arch and column assets where available, and retain the designed fallback pieces for any missing roles. Material conversion and mobile optimization still require an import audit and device test.",
                "OK");
        }

        private static void EnsurePlayableSceneExists()
        {
            if (EditorApplication.isCompiling || EditorApplication.isUpdating)
            {
                EditorApplication.delayCall += EnsurePlayableSceneExists;
                return;
            }

            EnsureUrpConfigured();
            AndroidProjectConfigurator.EnableInputSystemBackend();

            if (!File.Exists(ScenePath))
            {
                string directory = Path.GetDirectoryName(ScenePath);
                if (!string.IsNullOrEmpty(directory))
                    Directory.CreateDirectory(directory);

                Scene previousActiveScene = SceneManager.GetActiveScene();
                Scene generatedScene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive);
                SceneManager.SetActiveScene(generatedScene);

                GameObject bootstrap = new GameObject("THE_SHADE_RuntimeBootstrap");
                bootstrap.AddComponent<DrownedObservatoryRuntimeBuilder>();
                EnsureSceneSupportObjects(generatedScene);
                EditorSceneManager.SaveScene(generatedScene, ScenePath);
                EditorSceneManager.CloseScene(generatedScene, true);

                if (previousActiveScene.IsValid() && previousActiveScene.isLoaded)
                    SceneManager.SetActiveScene(previousActiveScene);
            }

            List<EditorBuildSettingsScene> buildScenes = EditorBuildSettings.scenes.ToList();
            int existingIndex = buildScenes.FindIndex(scene => scene.path == ScenePath);
            if (existingIndex < 0)
                buildScenes.Insert(0, new EditorBuildSettingsScene(ScenePath, true));
            else if (!buildScenes[existingIndex].enabled)
                buildScenes[existingIndex] = new EditorBuildSettingsScene(ScenePath, true);

            EditorBuildSettings.scenes = buildScenes.ToArray();

            BuildProfile activeProfile = BuildProfile.GetActiveBuildProfile();
            if (activeProfile != null && activeProfile.overrideGlobalScenes)
            {
                List<EditorBuildSettingsScene> profileScenes = activeProfile.scenes != null
                    ? activeProfile.scenes.ToList()
                    : new List<EditorBuildSettingsScene>();
                int profileSceneIndex = profileScenes.FindIndex(scene => scene.path == ScenePath);

                if (profileSceneIndex < 0)
                    profileScenes.Insert(0, new EditorBuildSettingsScene(ScenePath, true));
                else if (!profileScenes[profileSceneIndex].enabled)
                    profileScenes[profileSceneIndex] = new EditorBuildSettingsScene(ScenePath, true);

                activeProfile.scenes = profileScenes.ToArray();
                EditorUtility.SetDirty(activeProfile);
                AssetDatabase.SaveAssets();
            }
        }


        private static void EnsureUrpConfigured()
        {
            string[] existingGuids = AssetDatabase.FindAssets("t:UniversalRenderPipelineAsset");
            UniversalRenderPipelineAsset pipeline = null;

            for (int i = 0; i < existingGuids.Length && pipeline == null; i++)
            {
                string path = AssetDatabase.GUIDToAssetPath(existingGuids[i]);
                pipeline = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(path);
            }

            if (pipeline == null)
            {
                const string settingsFolder = "Assets/Settings";
                if (!AssetDatabase.IsValidFolder(settingsFolder))
                    AssetDatabase.CreateFolder("Assets", "Settings");

                Selection.activeObject = AssetDatabase.LoadAssetAtPath<DefaultAsset>(settingsFolder);
                EditorApplication.ExecuteMenuItem("Assets/Create/Rendering/URP Asset (with Universal Renderer)");
                AssetDatabase.SaveAssets();
                AssetDatabase.Refresh();

                string[] createdGuids = AssetDatabase.FindAssets("t:UniversalRenderPipelineAsset");
                for (int i = 0; i < createdGuids.Length && pipeline == null; i++)
                {
                    string path = AssetDatabase.GUIDToAssetPath(createdGuids[i]);
                    pipeline = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(path);
                }

                if (pipeline == null)
                {
                    Debug.LogError("THE SHADE could not create a URP Asset automatically. Run Assets > Create > Rendering > URP Asset (with Universal Renderer), then assign it in Project Settings > Graphics.");
                    return;
                }

                pipeline.name = "THE_SHADE_URP_Android";
                pipeline.renderScale = 0.9f;
                pipeline.shadowDistance = 38f;
                pipeline.msaaSampleCount = 2;
                EditorUtility.SetDirty(pipeline);
            }

            GraphicsSettings.defaultRenderPipeline = pipeline;
            AssetDatabase.SaveAssets();
            Debug.Log("THE SHADE URP configured: " + pipeline.name);
        }

        private static void EnsureSceneSupportObjects(Scene scene)
        {
            if (!scene.IsValid() || !scene.isLoaded)
                return;

            GameObject[] roots = scene.GetRootGameObjects();

            EventSystem eventSystem = null;
            for (int i = 0; i < roots.Length && eventSystem == null; i++)
                eventSystem = roots[i].GetComponentInChildren<EventSystem>(true);

            if (eventSystem == null)
            {
                GameObject eventSystemObject = new GameObject("EventSystem");
                eventSystem = eventSystemObject.AddComponent<EventSystem>();
                Undo.RegisterCreatedObjectUndo(eventSystemObject, "Create THE SHADE EventSystem");
            }

            if (eventSystem.GetComponent<InputSystemUIInputModule>() == null)
            {
                InputSystemUIInputModule module = eventSystem.gameObject.AddComponent<InputSystemUIInputModule>();
                module.AssignDefaultActions();
            }

            Canvas canvas = null;
            for (int i = 0; i < roots.Length && canvas == null; i++)
                canvas = roots[i].GetComponentInChildren<Canvas>(true);

            if (canvas == null)
            {
                GameObject canvasObject = new GameObject("THE_SHADE_UI", typeof(Canvas), typeof(CanvasScaler));
                canvas = canvasObject.GetComponent<Canvas>();
                canvas.renderMode = RenderMode.ScreenSpaceOverlay;
                Undo.RegisterCreatedObjectUndo(canvasObject, "Create THE SHADE UI Canvas");
            }

            if (canvas.GetComponent<GraphicRaycaster>() == null)
                canvas.gameObject.AddComponent<GraphicRaycaster>();

            CanvasScaler scaler = canvas.GetComponent<CanvasScaler>();
            if (scaler == null)
                scaler = canvas.gameObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
        }

        private static List<GameObject> FindAltarRuinsObjects()
        {
            string[] prefabGuids = AssetDatabase.FindAssets("t:Prefab");
            string[] modelGuids = AssetDatabase.FindAssets("t:Model");
            IEnumerable<string> paths = prefabGuids
                .Concat(modelGuids)
                .Distinct()
                .Select(AssetDatabase.GUIDToAssetPath)
                .Where(path =>
                {
                    string lower = path.ToLowerInvariant();
                    return lower.Contains("altar") || lower.Contains("ruins") || lower.Contains("underhill");
                });

            List<GameObject> result = new List<GameObject>();
            HashSet<string> seen = new HashSet<string>();
            foreach (string path in paths)
            {
                GameObject asset = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                if (asset != null && seen.Add(path))
                    result.Add(asset);
            }

            return result
                .OrderByDescending(asset => ScoreAssetName(asset.name))
                .Take(48)
                .ToList();
        }

        private static int ScoreAssetName(string assetName)
        {
            string name = assetName.ToLowerInvariant();
            int score = 0;
            if (name.Contains("arch")) score += 10;
            if (name.Contains("column") || name.Contains("pillar")) score += 8;
            if (name.Contains("wall")) score += 6;
            if (name.Contains("stone") || name.Contains("ruin")) score += 3;
            return score;
        }
    }
}