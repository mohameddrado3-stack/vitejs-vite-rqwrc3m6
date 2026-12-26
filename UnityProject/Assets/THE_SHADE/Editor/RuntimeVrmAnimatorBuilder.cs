using System;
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

            bool ready = idle != null && walk != null && run != null && sprint != null
                && jumpStart != null && fallLoop != null && landing != null
                && walkThreshold < runThreshold
                && ValidateClip(idle, false) == null
                && ValidateClip(walk, false) == null
                && ValidateClip(run, false) == null
                && ValidateClip(sprint, false) == null
                && ValidateClip(jumpStart, false) == null
                && ValidateClip(fallLoop, false) == null
                && ValidateClip(landing, false) == null
                && (interaction == null || ValidateClip(interaction, true) == null);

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

        private string ValidateAllClips()
        {
            AnimationClip[] required = { idle, walk, run, sprint, jumpStart, fallLoop, landing };
            string[] labels = { "Idle", "Walk", "Run", "Sprint", "Jump Start", "Fall Loop", "Landing" };

            for (int i = 0; i < required.Length; i++)
            {
                string error = ValidateClip(required[i], false);
                if (error != null)
                    return labels[i] + ": " + error;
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
            locomotion.AddChild(sprint, 1f);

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