using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;
using TheShade.Runtime;

namespace TheShade.EditorTools
{
    public sealed class RuntimeVrmAnimatorBuilder : EditorWindow
    {
        [SerializeField] private AnimationClip idle;
        [SerializeField] private AnimationClip walk;
        [SerializeField] private AnimationClip run;
        [SerializeField] private AnimationClip sprint;
        [SerializeField] private AnimationClip jumpStart;
        [SerializeField] private AnimationClip fallLoop;
        [SerializeField] private AnimationClip landing;
        [SerializeField] private AnimationClip interaction;

        [SerializeField, Range(0.2f, 0.7f)] private float walkThreshold = 0.39f;
        [SerializeField, Range(0.45f, 0.9f)] private float runThreshold = 0.73f;

        [MenuItem("THE SHADE/Character/Build Runtime VRM Animator Controller")]
        public static void Open()
        {
            GetWindow<RuntimeVrmAnimatorBuilder>("Runtime VRM Animator");
        }

        private void OnGUI()
        {
            EditorGUILayout.LabelField("THE SHADE — Runtime VRM Animator", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox(
                "Assign real, in-place Humanoid clips imported from a licensed animation pack. The generated controller is assigned to the Drowned Observatory scene builder so it can animate the runtime-loaded VRM. No animation clips are generated or substituted.",
                MessageType.Info);

            EditorGUILayout.Space(6f);
            EditorGUILayout.LabelField("Locomotion", EditorStyles.boldLabel);
            idle = ClipField("Idle", idle);
            walk = ClipField("Walk", walk);
            run = ClipField("Run", run);
            sprint = ClipField("Sprint", sprint);

            EditorGUILayout.Space(6f);
            EditorGUILayout.LabelField("Air and interaction", EditorStyles.boldLabel);
            jumpStart = ClipField("Jump Start", jumpStart);
            fallLoop = ClipField("Fall Loop", fallLoop);
            landing = ClipField("Landing", landing);
            interaction = ClipField("Interaction (optional)", interaction);

            EditorGUILayout.Space(6f);
            EditorGUILayout.LabelField("Locomotion Blend", EditorStyles.boldLabel);
            walkThreshold = EditorGUILayout.Slider("Walk Threshold", walkThreshold, 0.2f, 0.7f);
            runThreshold = EditorGUILayout.Slider("Run Threshold", runThreshold, 0.45f, 0.9f);

            if (walkThreshold >= runThreshold)
                EditorGUILayout.HelpBox("Thresholds must increase: Walk < Run < Sprint.", MessageType.Error);

            if (GUILayout.Button("Auto-detect imported Humanoid locomotion clips", GUILayout.Height(30f)))
                AutoDetectClips();

            bool ready = idle != null && walk != null && run != null
                && jumpStart != null && fallLoop != null && landing != null
                && walkThreshold < runThreshold
                && ValidateClip(idle, false) == null
                && ValidateClip(walk, false) == null
                && ValidateClip(run, false) == null
                && (sprint == null || ValidateClip(sprint, true) == null)
                && ValidateClip(jumpStart, false) == null
                && ValidateClip(fallLoop, false) == null
                && ValidateClip(landing, false) == null
                && (interaction == null || ValidateClip(interaction, true) == null);

            if (sprint == null && run != null)
                EditorGUILayout.HelpBox("No separate Sprint clip assigned. The Run clip will be time-scaled for the sprint state.", MessageType.Info);

            EditorGUILayout.Space(10f);
            EditorGUI.BeginDisabledGroup(!ready);
            if (GUILayout.Button("Generate and Assign Runtime Animator Controller", GUILayout.Height(38f)))
                GenerateAndAssign();
            EditorGUI.EndDisabledGroup();
        }

        private static AnimationClip ClipField(string label, AnimationClip clip)
        {
            return (AnimationClip)EditorGUILayout.ObjectField(label, clip, typeof(AnimationClip), false);
        }

        private void GenerateAndAssign()
        {
            string validation = ValidateAllClips();
            if (sprint == null)
                sprint = run;

            if (!string.IsNullOrEmpty(validation) || walkThreshold >= runThreshold)
            {
                EditorUtility.DisplayDialog(
                    "THE SHADE — Animation Import Check",
                    string.IsNullOrEmpty(validation) ? "Walk, run and sprint thresholds must increase in that order." : validation,
                    "OK");
                return;
            }

            EnsureFolder("Assets/THE_SHADE/Animation");
            EnsureFolder("Assets/THE_SHADE/Animation/Generated");

            string path = AssetDatabase.GenerateUniqueAssetPath(
                "Assets/THE_SHADE/Animation/Generated/THE_SHADE_RuntimeVRM.controller");

            AnimatorController controller = AnimatorController.CreateAnimatorControllerAtPath(path);
            try
            {
                AddParameters(controller);
                BuildStateMachine(controller);
                AssetDatabase.SaveAssets();
                AssetDatabase.Refresh();

                DrownedObservatoryRuntimeBuilder builder = FindObjectOfType<DrownedObservatoryRuntimeBuilder>();
                if (builder != null)
                {
                    SerializedObject serialized = new SerializedObject(builder);
                    SerializedProperty field = serialized.FindProperty("heroAnimatorController");
                    if (field != null)
                    {
                        field.objectReferenceValue = controller;
                        serialized.ApplyModifiedProperties();
                        EditorUtility.SetDirty(builder);
                        EditorSceneManager.MarkSceneDirty(builder.gameObject.scene);
                        EditorSceneManager.SaveScene(builder.gameObject.scene);
                    }
                    else
                    {
                        Debug.LogWarning("THE SHADE: generated Animator Controller was created, but the scene builder field could not be found. Assign it manually to Hero Animator Controller.");
                    }
                }
                else
                {
                    Debug.LogWarning("THE SHADE: generated Animator Controller was created. Open DrownedObservatory.unity and assign it to the Hero Animator Controller field on DrownedObservatoryRuntimeBuilder.");
                }

                Selection.activeObject = controller;
                EditorUtility.DisplayDialog(
                    "THE SHADE — Animator Ready",
                    "The Humanoid Animator Controller was generated and assigned when the Drowned Observatory scene builder was available. Open the scene and press Play to test the imported VRM. Footstep sounds still require audio clips and contact events.",
                    "OK");
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
                EditorUtility.DisplayDialog("THE SHADE — Animator Build Failed", exception.Message, "OK");
                AssetDatabase.DeleteAsset(path);
            }
        }

        private void AutoDetectClips()
        {
            List<AnimationClip> candidates = new List<AnimationClip>();
            string[] guids = AssetDatabase.FindAssets("t:AnimationClip", new[] { "Assets" });

            for (int i = 0; i < guids.Length; i++)
            {
                string assetPath = AssetDatabase.GUIDToAssetPath(guids[i]);
                ModelImporter importer = AssetImporter.GetAtPath(assetPath) as ModelImporter;
                if (importer != null && importer.animationType != ModelImporterAnimationType.Human)
                    continue;

                UnityEngine.Object[] assets = AssetDatabase.LoadAllAssetsAtPath(assetPath);
                for (int assetIndex = 0; assetIndex < assets.Length; assetIndex++)
                {
                    AnimationClip clip = assets[assetIndex] as AnimationClip;
                    if (clip == null || clip.legacy || clip.length <= 0.01f || candidates.Contains(clip))
                        continue;

                    string clipName = clip.name.ToLowerInvariant();
                    if (ContainsAny(clipName, "attack", "punch", "sword", "weapon", "death", "hit", "slash", "block"))
                        continue;

                    candidates.Add(clip);
                }
            }

            candidates = candidates
                .OrderBy(clip => AssetDatabase.GetAssetPath(clip), StringComparer.OrdinalIgnoreCase)
                .ThenBy(clip => clip.name, StringComparer.OrdinalIgnoreCase)
                .ToList();

            idle = FindClip(candidates, name => ContainsAny(name, "idle", "stand", "breath"));
            walk = FindClip(candidates, name =>
                ContainsAny(name, "walk_forward", "walk_fwd", "walk")
                && !ContainsAny(name, "back", "left", "right", "strafe", "crouch"));
            run = FindClip(candidates, name =>
                ContainsAny(name, "run_forward", "run_fwd", "run")
                && !ContainsAny(name, "sprint", "climb", "back", "left", "right", "strafe"));
            sprint = FindClip(candidates, name =>
                ContainsAny(name, "sprint_forward", "sprint")
                && !ContainsAny(name, "back", "left", "right", "strafe"));
            jumpStart = FindClip(candidates, name =>
                ContainsAny(name, "jump_start", "jumpstart", "jump_takeoff", "takeoff"));
            if (jumpStart == null)
                jumpStart = FindClip(candidates, name =>
                    ContainsAny(name, "jump")
                    && !ContainsAny(name, "loop", "air", "fall", "end", "land"));

            fallLoop = FindClip(candidates, name =>
                ContainsAny(name, "fall", "jump_loop", "jump_air", "in_air", "airborne"));
            landing = FindClip(candidates, name =>
                ContainsAny(name, "landing", "jump_end", "land"));

            if (interaction == null)
                interaction = FindClip(candidates, name =>
                    ContainsAny(name, "interact", "inspect", "look_around", "wave", "gesture"));

            int assigned = new[] { idle, walk, run, jumpStart, fallLoop, landing }.Count(clip => clip != null);
            string sprintNote = sprint != null ? "Sprint found." : "Sprint will reuse Run at a faster playback rate.";
            EditorUtility.DisplayDialog(
                "THE SHADE — Animation Scan",
                assigned + " of 6 required movement groups were detected. " + sprintNote
                + "\n\nReview every selected clip before generating the controller. The scan ignores combat/weapon clips and excludes non-Humanoid FBX sources.",
                "OK");
        }

        private static AnimationClip FindClip(List<AnimationClip> clips, Func<string, bool> predicate)
        {
            return clips.FirstOrDefault(clip => predicate(clip.name.ToLowerInvariant()));
        }

        private static bool ContainsAny(string value, params string[] tokens)
        {
            for (int i = 0; i < tokens.Length; i++)
                if (value.Contains(tokens[i]))
                    return true;
            return false;
        }

        private string ValidateAllClips()
        {
            AnimationClip[] required = { idle, walk, run, jumpStart, fallLoop, landing };
            string[] labels = { "Idle", "Walk", "Run", "Jump Start", "Fall Loop", "Landing" };

            for (int i = 0; i < required.Length; i++)
            {
                string error = ValidateClip(required[i], false);
                if (error != null)
                    return labels[i] + ": " + error;
            }

            if (sprint != null)
            {
                string error = ValidateClip(sprint, true);
                if (error != null)
                    return "Sprint: " + error;
            }

            if (interaction != null)
            {
                string error = ValidateClip(interaction, true);
                if (error != null)
                    return "Interaction: " + error;
            }

            return null;
        }

        private static string ValidateClip(AnimationClip clip, bool optional)
        {
            if (clip == null)
                return optional ? null : "Assign an animation clip.";

            if (clip.legacy)
                return "Legacy animation clips cannot drive a Humanoid Animator Controller.";

            if (clip.length <= 0.01f)
                return "The animation clip has no usable duration.";

            string assetPath = AssetDatabase.GetAssetPath(clip);
            ModelImporter importer = string.IsNullOrEmpty(assetPath)
                ? null
                : AssetImporter.GetAtPath(assetPath) as ModelImporter;

            if (importer != null && importer.animationType != ModelImporterAnimationType.Human)
                return "The source FBX must use Animation Type = Humanoid, not Generic or Legacy.";

            return null;
        }

        private void AddParameters(AnimatorController controller)
        {
            controller.AddParameter("MoveSpeed", AnimatorControllerParameterType.Float);
            controller.AddParameter("MoveAmount", AnimatorControllerParameterType.Float);
            controller.AddParameter("MoveX", AnimatorControllerParameterType.Float);
            controller.AddParameter("MoveY", AnimatorControllerParameterType.Float);
            controller.AddParameter("TurnRate", AnimatorControllerParameterType.Float);
            controller.AddParameter("Grounded", AnimatorControllerParameterType.Bool);
            controller.AddParameter("VerticalSpeed", AnimatorControllerParameterType.Float);
            controller.AddParameter("Sprint", AnimatorControllerParameterType.Bool);
            controller.AddParameter("Jump", AnimatorControllerParameterType.Trigger);
            controller.AddParameter("Land", AnimatorControllerParameterType.Trigger);
            controller.AddParameter("Interact", AnimatorControllerParameterType.Trigger);
        }

        private void BuildStateMachine(AnimatorController controller)
        {
            AnimatorControllerLayer[] layers = controller.layers;
            layers[0].iKPass = true;
            controller.layers = layers;
            AnimatorStateMachine machine = controller.layers[0].stateMachine;

            BlendTree locomotion = new BlendTree
            {
                name = "THE_SHADE_Locomotion_1D",
                blendType = BlendTreeType.Simple1D,
                blendParameter = "MoveSpeed",
                useAutomaticThresholds = false
            };
            AssetDatabase.AddObjectToAsset(locomotion, controller);
            locomotion.AddChild(idle, 0f);
            locomotion.AddChild(walk, walkThreshold);
            locomotion.AddChild(run, runThreshold);
            locomotion.AddChild(sprint != null ? sprint : run, 1f);

            if (sprint == null)
            {
                ChildMotion[] children = locomotion.children;
                children[3].timeScale = 1.22f;
                locomotion.children = children;
            }

            AnimatorState locomotionState = machine.AddState("Locomotion");
            locomotionState.motion = locomotion;
            machine.defaultState = locomotionState;

            AnimatorState jumpState = machine.AddState("Jump Start");
            jumpState.motion = jumpStart;

            AnimatorState fallState = machine.AddState("Fall Loop");
            fallState.motion = fallLoop;

            AnimatorState landState = machine.AddState("Landing");
            landState.motion = landing;

            AnimatorStateTransition jumpTransition = locomotionState.AddTransition(jumpState);
            jumpTransition.hasExitTime = false;
            jumpTransition.duration = 0.08f;
            jumpTransition.AddCondition(AnimatorConditionMode.If, 0f, "Jump");

            AnimatorStateTransition jumpToFall = jumpState.AddTransition(fallState);
            jumpToFall.hasExitTime = true;
            jumpToFall.exitTime = 0.65f;
            jumpToFall.duration = 0.08f;
            jumpToFall.AddCondition(AnimatorConditionMode.IfNot, 0f, "Grounded");
            jumpToFall.AddCondition(AnimatorConditionMode.Less, 0f, "VerticalSpeed");

            AnimatorStateTransition jumpToLand = jumpState.AddTransition(landState);
            jumpToLand.hasExitTime = true;
            jumpToLand.exitTime = 0.42f;
            jumpToLand.duration = 0.08f;
            jumpToLand.AddCondition(AnimatorConditionMode.If, 0f, "Grounded");

            AnimatorStateTransition fallToLand = fallState.AddTransition(landState);
            fallToLand.hasExitTime = false;
            fallToLand.duration = 0.08f;
            fallToLand.AddCondition(AnimatorConditionMode.If, 0f, "Grounded");
            fallToLand.AddCondition(AnimatorConditionMode.If, 0f, "Land");

            AnimatorStateTransition landToLocomotion = landState.AddTransition(locomotionState);
            landToLocomotion.hasExitTime = true;
            landToLocomotion.exitTime = 0.88f;
            landToLocomotion.duration = 0.12f;

            if (interaction != null)
            {
                AnimatorState interactState = machine.AddState("Interaction");
                interactState.motion = interaction;

                AnimatorStateTransition interactTransition = locomotionState.AddTransition(interactState);
                interactTransition.hasExitTime = false;
                interactTransition.duration = 0.1f;
                interactTransition.AddCondition(AnimatorConditionMode.If, 0f, "Interact");

                AnimatorStateTransition interactToLocomotion = interactState.AddTransition(locomotionState);
                interactToLocomotion.hasExitTime = true;
                interactToLocomotion.exitTime = 0.92f;
                interactToLocomotion.duration = 0.12f;
            }

            EditorUtility.SetDirty(controller);
        }

        private static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path))
                return;

            string parent = System.IO.Path.GetDirectoryName(path).Replace('\\', '/');
            string folder = System.IO.Path.GetFileName(path);
            if (!AssetDatabase.IsValidFolder(parent))
                EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, folder);
        }
    }
}