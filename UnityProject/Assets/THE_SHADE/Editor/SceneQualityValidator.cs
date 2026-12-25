using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using TheShade.Player;
using TheShade.Input;
using TheShade.CameraSystem;
using TheShade.Puzzle;
using TheShade.World;

namespace TheShade.EditorTools
{
    public static class SceneQualityValidator
    {
        private static readonly string[] RequiredFloatParameters =
        {
            "MoveSpeed",
            "MoveAmount",
            "VerticalSpeed"
        };

        private static readonly string[] RequiredBoolParameters =
        {
            "Grounded",
            "Sprint"
        };

        private static readonly string[] RequiredTriggerParameters =
        {
            "Jump",
            "Land"
        };

        [MenuItem("THE SHADE/Quality/Validate Selected Player")]
        public static void ValidateSelectedPlayer()
        {
            GameObject selected = Selection.activeGameObject;
            if (selected == null)
            {
                EditorUtility.DisplayDialog("THE SHADE", "Select the player root GameObject first.", "OK");
                return;
            }

            ThirdPersonMotor motor = selected.GetComponentInParent<ThirdPersonMotor>();
            if (motor == null)
                motor = selected.GetComponentInChildren<ThirdPersonMotor>(true);

            if (motor == null)
            {
                EditorUtility.DisplayDialog("THE SHADE", "No ThirdPersonMotor was found on the selected object or its hierarchy.", "OK");
                return;
            }

            List<string> errors = new List<string>();
            List<string> warnings = new List<string>();

            CharacterController controller = motor.GetComponent<CharacterController>();
            PlayerInputRouter input = motor.GetComponent<PlayerInputRouter>();
            Animator animator = motor.GetComponentInChildren<Animator>(true);

            if (controller == null)
                errors.Add("CharacterController is missing.");
            else
            {
                if (Mathf.Abs(controller.height - 1.8f) > 0.08f)
                    warnings.Add($"CharacterController height is {controller.height:0.00} m; target is 1.80 m.");
                if (Mathf.Abs(controller.radius - 0.32f) > 0.05f)
                    warnings.Add($"CharacterController radius is {controller.radius:0.00} m; target is 0.32 m.");
            }

            if (input == null)
                errors.Add("PlayerInputRouter is missing from the player root.");

            if (animator == null)
                errors.Add("No Animator was found under the player.");
            else
            {
                if (animator.avatar == null || !animator.avatar.isValid)
                    errors.Add("Animator has no valid Avatar.");
                else if (!animator.avatar.isHuman)
                    warnings.Add("The Avatar is not Humanoid. Confirm that this is intentional for the hero rig.");

                AnimatorControllerParameter[] parameters = animator.parameters;
                CheckParameters(parameters, errors);
            }

            SerializedObject motorSerialized = new SerializedObject(motor);
            SerializedProperty cameraProperty = motorSerialized.FindProperty("cameraRig");
            if (cameraProperty == null || cameraProperty.objectReferenceValue == null)
                errors.Add("OrbitCameraRig is not assigned on ThirdPersonMotor.");

            SerializedProperty animatorProperty = motorSerialized.FindProperty("animatorBridge");
            if (animatorProperty == null || animatorProperty.objectReferenceValue == null)
                warnings.Add("CharacterAnimatorBridge is not assigned directly. Runtime child lookup will be used.");

            ShowReport("Selected Player Validation", errors, warnings);
        }

        [MenuItem("THE SHADE/Quality/Validate Scene Systems")]
        public static void ValidateSceneSystems()
        {
            List<string> errors = new List<string>();
            List<string> warnings = new List<string>();

            ShadowPuzzleReceiver[] receivers = Object.FindObjectsByType<ShadowPuzzleReceiver>(
                FindObjectsInactive.Include,
                FindObjectsSortMode.None);

            if (receivers.Length == 0)
                warnings.Add("No ShadowPuzzleReceiver objects are present in the loaded scene.");

            for (int i = 0; i < receivers.Length; i++)
            {
                ShadowPuzzleReceiver receiver = receivers[i];
                SerializedObject serialized = new SerializedObject(receiver);

                SerializedProperty light = serialized.FindProperty("puzzleLight");
                SerializedProperty region = serialized.FindProperty("receiverRegion");
                SerializedProperty layers = serialized.FindProperty("shadowCasterLayers");

                string path = GetHierarchyPath(receiver.transform);

                if (light == null || light.objectReferenceValue == null)
                    errors.Add($"{path}: puzzleLight is not assigned.");

                if (region == null || region.objectReferenceValue == null)
                    errors.Add($"{path}: receiverRegion BoxCollider is not assigned.");

                if (layers == null || layers.intValue == 0)
                    errors.Add($"{path}: shadowCasterLayers is empty. Assign only the layers that can cast puzzle shadows.");

                if (light != null && light.objectReferenceValue is Light puzzleLight
                    && puzzleLight.shadows == LightShadows.None)
                    warnings.Add($"{path}: Light shadows are disabled. The visible shadow and puzzle sensor may disagree.");
            }

            WorldChunkStreamer[] streamers = Object.FindObjectsByType<WorldChunkStreamer>(
                FindObjectsInactive.Include,
                FindObjectsSortMode.None);

            for (int i = 0; i < streamers.Length; i++)
            {
                SerializedObject serialized = new SerializedObject(streamers[i]);
                SerializedProperty chunks = serialized.FindProperty("chunks");
                if (chunks == null)
                    continue;

                for (int c = 0; c < chunks.arraySize; c++)
                {
                    SerializedProperty element = chunks.GetArrayElementAtIndex(c);
                    SerializedProperty scenePath = element.FindPropertyRelative("scenePath");
                    string value = scenePath != null ? scenePath.stringValue : string.Empty;

                    if (string.IsNullOrWhiteSpace(value))
                    {
                        errors.Add($"{GetHierarchyPath(streamers[i].transform)}: world chunk {c} has no scene path.");
                        continue;
                    }

                    bool enabledInBuild = false;
                    EditorBuildSettingsScene[] buildScenes = EditorBuildSettings.scenes;

                    for (int s = 0; s < buildScenes.Length; s++)
                    {
                        if (buildScenes[s].enabled && buildScenes[s].path == value)
                        {
                            enabledInBuild = true;
                            break;
                        }
                    }

                    if (!enabledInBuild)
                        errors.Add($"World chunk scene is not enabled in Build Settings: {value}");
                }
            }

            if (!(UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline is UniversalRenderPipelineAsset))
                errors.Add("No active URP asset is assigned to the current Editor quality level.");

            ShowReport("Scene Systems Validation", errors, warnings);
        }

        private static void CheckParameters(
            AnimatorControllerParameter[] parameters,
            List<string> errors)
        {
            for (int i = 0; i < RequiredFloatParameters.Length; i++)
            {
                if (!HasParameter(parameters, RequiredFloatParameters[i], AnimatorControllerParameterType.Float))
                    errors.Add($"Animator parameter '{RequiredFloatParameters[i]}' is missing or has the wrong type.");
            }

            for (int i = 0; i < RequiredBoolParameters.Length; i++)
            {
                if (!HasParameter(parameters, RequiredBoolParameters[i], AnimatorControllerParameterType.Bool))
                    errors.Add($"Animator parameter '{RequiredBoolParameters[i]}' is missing or has the wrong type.");
            }

            for (int i = 0; i < RequiredTriggerParameters.Length; i++)
            {
                if (!HasParameter(parameters, RequiredTriggerParameters[i], AnimatorControllerParameterType.Trigger))
                    errors.Add($"Animator trigger '{RequiredTriggerParameters[i]}' is missing or has the wrong type.");
            }
        }

        private static bool HasParameter(
            AnimatorControllerParameter[] parameters,
            string parameterName,
            AnimatorControllerParameterType expectedType)
        {
            for (int i = 0; i < parameters.Length; i++)
            {
                if (parameters[i].nameHash == Animator.StringToHash(parameterName)
                    && parameters[i].type == expectedType)
                    return true;
            }

            return false;
        }

        private static string GetHierarchyPath(Transform transform)
        {
            string path = transform.name;
            Transform parent = transform.parent;

            while (parent != null)
            {
                path = parent.name + "/" + path;
                parent = parent.parent;
            }

            return path;
        }

        private static void ShowReport(string title, List<string> errors, List<string> warnings)
        {
            string report = $"Errors: {errors.Count}\nWarnings: {warnings.Count}\n";

            for (int i = 0; i < errors.Count; i++)
                report += "\nERROR: " + errors[i];

            for (int i = 0; i < warnings.Count; i++)
                report += "\nWARNING: " + warnings[i];

            Debug.Log($"THE SHADE — {title}\n{report}");

            MessageType type = errors.Count > 0
                ? MessageType.Error
                : warnings.Count > 0 ? MessageType.Warning : MessageType.Info;

            EditorUtility.DisplayDialog(
                "THE SHADE — " + title,
                report,
                "OK");
        }
    }
}
