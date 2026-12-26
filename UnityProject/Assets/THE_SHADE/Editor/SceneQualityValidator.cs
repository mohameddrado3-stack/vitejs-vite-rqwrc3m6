using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;
using TheShade.Audio;
using TheShade.Player;
using TheShade.Input;
using TheShade.CameraSystem;
using TheShade.Puzzle;
using TheShade.World;

namespace TheShade.EditorTools
{
    public static class SceneQualityValidator
    {
        private static readonly string[] RequiredFloatParameters = { "MoveSpeed", "MoveAmount", "MoveX", "MoveY", "TurnRate", "VerticalSpeed" };
        private static readonly string[] RequiredBoolParameters = { "Grounded", "Sprint" };
        private static readonly string[] RequiredTriggerParameters = { "Jump", "Land", "Interact" };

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
            if (motor == null) motor = selected.GetComponentInChildren<ThirdPersonMotor>(true);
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

            if (controller == null) errors.Add("CharacterController is missing.");
            else
            {
                if (Mathf.Abs(controller.height - 1.8f) > 0.08f) warnings.Add("CharacterController height differs from the 1.80 m target.");
                if (Mathf.Abs(controller.radius - 0.32f) > 0.05f) warnings.Add("CharacterController radius differs from the 0.32 m target.");
            }

            if (input == null) errors.Add("PlayerInputRouter is missing from the player root.");
            if (animator == null) errors.Add("No Animator was found under the player.");
            else
            {
                if (animator.avatar == null || !animator.avatar.isValid) errors.Add("Animator has no valid Avatar.");
                else if (!animator.avatar.isHuman) warnings.Add("The Avatar is not Humanoid. Confirm that this is intentional for the hero rig.");
                if (animator.runtimeAnimatorController == null) errors.Add("Animator Controller is not assigned.");
                if (animator.applyRootMotion) errors.Add("Apply Root Motion must be disabled while ThirdPersonMotor owns character movement.");
                if (animator.GetComponent<CharacterAnimatorBridge>() == null)
                    errors.Add("CharacterAnimatorBridge is missing from the Animator GameObject.");

                if (animator.runtimeAnimatorController is AnimatorController animatorController)
                {
                    bool hasIkPass = false;
                    AnimatorControllerLayer[] layers = animatorController.layers;
                    for (int layerIndex = 0; layerIndex < layers.Length; layerIndex++)
                        hasIkPass |= layers[layerIndex].iKPass;
                    if (!hasIkPass) warnings.Add("Animator Controller has no IK Pass enabled. Grounded foot placement will not run.");
                }

                CheckParameters(animator.parameters, errors);

                Renderer[] characterRenderers = motor.GetComponentsInChildren<Renderer>(true);
                bool hasCharacterBounds = false;
                Bounds characterBounds = new Bounds(motor.transform.position, Vector3.zero);
                for (int rendererIndex = 0; rendererIndex < characterRenderers.Length; rendererIndex++)
                {
                    Renderer characterRenderer = characterRenderers[rendererIndex];
                    if (characterRenderer == null || !characterRenderer.enabled) continue;
                    if (!hasCharacterBounds)
                    {
                        characterBounds = characterRenderer.bounds;
                        hasCharacterBounds = true;
                    }
                    else characterBounds.Encapsulate(characterRenderer.bounds);
                }

                if (!hasCharacterBounds) errors.Add("The hero has no enabled Renderer components.");
                else if (characterBounds.size.y < 1.55f || characterBounds.size.y > 2.05f)
                    warnings.Add("Visual character height is " + characterBounds.size.y.ToString("0.00") + " m; target is approximately 1.80 m.");

                if (motor.GetComponent<FootstepAudio>() == null)
                    warnings.Add("FootstepAudio is missing from the player root.");
            }

            SerializedObject serialized = new SerializedObject(motor);
            SerializedProperty cameraProperty = serialized.FindProperty("cameraRig");
            if (cameraProperty == null || cameraProperty.objectReferenceValue == null) errors.Add("OrbitCameraRig is not assigned.");
            ShowReport("Selected Player Validation", errors, warnings);
        }

        [MenuItem("THE SHADE/Quality/Validate Scene Systems")]
        public static void ValidateSceneSystems()
        {
            List<string> errors = new List<string>();
            List<string> warnings = new List<string>();

            ShadowPuzzleReceiver[] receivers = Object.FindObjectsByType<ShadowPuzzleReceiver>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            if (receivers.Length == 0) warnings.Add("No ShadowPuzzleReceiver objects are present in the loaded scene.");

            for (int i = 0; i < receivers.Length; i++)
            {
                ShadowPuzzleReceiver receiver = receivers[i];
                SerializedObject serialized = new SerializedObject(receiver);
                SerializedProperty light = serialized.FindProperty("puzzleLight");
                SerializedProperty region = serialized.FindProperty("receiverRegion");
                SerializedProperty layers = serialized.FindProperty("shadowCasterLayers");
                string path = GetHierarchyPath(receiver.transform);

                if (light == null || light.objectReferenceValue == null) errors.Add(path + ": puzzleLight is not assigned.");
                if (region == null || region.objectReferenceValue == null) errors.Add(path + ": receiverRegion BoxCollider is not assigned.");
                if (layers == null || layers.intValue == 0) errors.Add(path + ": shadowCasterLayers is empty.");
                if (light != null && light.objectReferenceValue is Light puzzleLight)
                {
                    if (puzzleLight.type != LightType.Directional)
                        errors.Add(path + ": the geometric shadow receiver requires a Directional Light.");
                    if (puzzleLight.shadows == LightShadows.None || puzzleLight.shadowStrength <= 0.01f)
                        errors.Add(path + ": visible shadows are disabled on the puzzle light.");

                    SerializedProperty casterMask = serializedReceiver.FindProperty("shadowCasterLayers");
                    if (casterMask == null || casterMask.intValue == 0)
                        errors.Add(path + ": shadow caster layer mask is empty.");
                    if (puzzleLight.type == LightType.Area)
                        errors.Add(path + ": area lights are unsupported by the geometric shadow sensor; use directional, point or spot light.");
                }
            }

            ShadowPuzzleSequence[] sequences = Object.FindObjectsByType<ShadowPuzzleSequence>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            if (sequences.Length == 0)
                warnings.Add("No ShadowPuzzleSequence exists in the loaded scene.");

            for (int i = 0; i < sequences.Length; i++)
            {
                SerializedObject sequenceObject = new SerializedObject(sequences[i]);
                SerializedProperty sequenceReceivers = sequenceObject.FindProperty("receivers");
                string sequencePath = GetHierarchyPath(sequences[i].transform);

                if (sequenceReceivers == null || sequenceReceivers.arraySize == 0)
                {
                    errors.Add(sequencePath + ": puzzle sequence has no shadow receivers.");
                    continue;
                }

                for (int receiverIndex = 0; receiverIndex < sequenceReceivers.arraySize; receiverIndex++)
                {
                    SerializedProperty receiverReference = sequenceReceivers.GetArrayElementAtIndex(receiverIndex);
                    if (receiverReference.objectReferenceValue == null)
                        errors.Add(sequencePath + ": puzzle receiver reference " + receiverIndex + " is empty.");
                }
            }

            EventSystem[] eventSystems = Object.FindObjectsByType<EventSystem>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            if (eventSystems.Length == 0) errors.Add("No EventSystem exists. Mobile UI controls cannot receive pointer events.");
            for (int i = 0; i < eventSystems.Length; i++)
                if (eventSystems[i].GetComponent<InputSystemUIInputModule>() == null)
                    errors.Add(GetHierarchyPath(eventSystems[i].transform) + ": add InputSystemUIInputModule.");

            GraphicRaycaster[] raycasters = Object.FindObjectsByType<GraphicRaycaster>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            if (raycasters.Length == 0) errors.Add("No GraphicRaycaster exists. Canvas controls cannot receive pointer events.");

            WorldChunkStreamer[] streamers = Object.FindObjectsByType<WorldChunkStreamer>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            for (int i = 0; i < streamers.Length; i++)
            {
                SerializedObject serialized = new SerializedObject(streamers[i]);
                SerializedProperty chunks = serialized.FindProperty("chunks");
                if (chunks == null) continue;

                for (int c = 0; c < chunks.arraySize; c++)
                {
                    SerializedProperty element = chunks.GetArrayElementAtIndex(c);
                    SerializedProperty scenePath = element.FindPropertyRelative("scenePath");
                    string value = scenePath != null ? scenePath.stringValue : string.Empty;
                    if (string.IsNullOrWhiteSpace(value))
                    {
                        errors.Add(GetHierarchyPath(streamers[i].transform) + ": world chunk " + c + " has no scene path.");
                        continue;
                    }

                    bool enabledInBuild = false;
                    EditorBuildSettingsScene[] buildScenes = EditorBuildSettings.scenes;
                    for (int s = 0; s < buildScenes.Length; s++)
                        if (buildScenes[s].enabled && buildScenes[s].path == value) { enabledInBuild = true; break; }
                    if (!enabledInBuild) errors.Add("World chunk scene is not enabled in Build Settings: " + value);
                }
            }

            if (!(GraphicsSettings.currentRenderPipeline is UniversalRenderPipelineAsset))
                errors.Add("No active URP asset is assigned to the current Editor quality level.");

            ShowReport("Scene Systems Validation", errors, warnings);
        }

        private static void CheckParameters(AnimatorControllerParameter[] parameters, List<string> errors)
        {
            for (int i = 0; i < RequiredFloatParameters.Length; i++)
                if (!HasParameter(parameters, RequiredFloatParameters[i], AnimatorControllerParameterType.Float))
                    errors.Add("Animator float parameter missing or wrong type: " + RequiredFloatParameters[i]);
            for (int i = 0; i < RequiredBoolParameters.Length; i++)
                if (!HasParameter(parameters, RequiredBoolParameters[i], AnimatorControllerParameterType.Bool))
                    errors.Add("Animator bool parameter missing or wrong type: " + RequiredBoolParameters[i]);
            for (int i = 0; i < RequiredTriggerParameters.Length; i++)
                if (!HasParameter(parameters, RequiredTriggerParameters[i], AnimatorControllerParameterType.Trigger))
                    errors.Add("Animator trigger missing or wrong type: " + RequiredTriggerParameters[i]);
        }

        private static bool HasParameter(AnimatorControllerParameter[] parameters, string name, AnimatorControllerParameterType type)
        {
            for (int i = 0; i < parameters.Length; i++)
                if (parameters[i].nameHash == Animator.StringToHash(name) && parameters[i].type == type) return true;
            return false;
        }

        private static string GetHierarchyPath(Transform transform)
        {
            string path = transform.name;
            Transform parent = transform.parent;
            while (parent != null) { path = parent.name + "/" + path; parent = parent.parent; }
            return path;
        }

        private static void ShowReport(string title, List<string> errors, List<string> warnings)
        {
            string report = "Errors: " + errors.Count + "\nWarnings: " + warnings.Count + "\n";
            for (int i = 0; i < errors.Count; i++) report += "\nERROR: " + errors[i];
            for (int i = 0; i < warnings.Count; i++) report += "\nWARNING: " + warnings[i];
            Debug.Log("THE SHADE — " + title + "\n" + report);
            EditorUtility.DisplayDialog("THE SHADE — " + title, report, "OK");
        }
    }
}
