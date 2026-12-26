using System;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;
using TheShade.Audio;
using TheShade.CameraSystem;
using TheShade.Input;
using TheShade.Player;

namespace TheShade.EditorTools
{
    public sealed class HeroCharacterImportWizard : EditorWindow
    {
        [SerializeField] private GameObject modelPrefab;
        [SerializeField] private OrbitCameraRig cameraRig;
        [SerializeField] private AnimationClip idleClip;
        [SerializeField] private AnimationClip walkClip;
        [SerializeField] private AnimationClip runClip;
        [SerializeField] private AnimationClip sprintClip;
        [SerializeField] private AnimationClip jumpStartClip;
        [SerializeField] private AnimationClip fallLoopClip;
        [SerializeField] private AnimationClip landClip;
        [SerializeField] private AnimationClip interactionClip;
        [SerializeField, Min(1.2f)] private float targetHeight = 1.8f;
        [SerializeField, Min(0.1f)] private float walkSpeed = 2.35f;
        [SerializeField, Min(0.1f)] private float runSpeed = 4.4f;
        [SerializeField, Min(0.1f)] private float sprintSpeed = 6f;

        [MenuItem("THE SHADE/Character/Build Humanoid Hero")]
        public static void Open()
        {
            GetWindow<HeroCharacterImportWizard>("Hero Character Setup");
        }

        private void OnGUI()
        {
            EditorGUILayout.LabelField("THE SHADE — Humanoid Hero Setup", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox(
                "Import a licensed VRM/FBX humanoid prefab, then assign real animation clips. This creates a scaled 1.8 m player prefab and a locomotion/jump Animator Controller. It does not invent or substitute animation clips.",
                MessageType.Info);

            EditorGUILayout.Space(6f);
            modelPrefab = (GameObject)EditorGUILayout.ObjectField("Imported Model Prefab", modelPrefab, typeof(GameObject), false);
            cameraRig = (OrbitCameraRig)EditorGUILayout.ObjectField("Scene Camera Rig (optional)", cameraRig, typeof(OrbitCameraRig), true);

            EditorGUILayout.Space(6f);
            EditorGUILayout.LabelField("Animation clips", EditorStyles.boldLabel);
            idleClip = ClipField("Idle", idleClip);
            walkClip = ClipField("Walk", walkClip);
            runClip = ClipField("Run", runClip);
            sprintClip = ClipField("Sprint", sprintClip);
            jumpStartClip = ClipField("Jump Start", jumpStartClip);
            fallLoopClip = ClipField("Fall Loop", fallLoopClip);
            landClip = ClipField("Landing", landClip);
            interactionClip = ClipField("Interaction (optional)", interactionClip);

            EditorGUILayout.Space(6f);
            EditorGUILayout.LabelField("Character scale and movement", EditorStyles.boldLabel);
            targetHeight = EditorGUILayout.Slider("Visual height (metres)", targetHeight, 1.2f, 2.2f);
            walkSpeed = EditorGUILayout.Slider("Walk speed", walkSpeed, 1.2f, 3.2f);
            runSpeed = EditorGUILayout.Slider("Run speed", runSpeed, 3f, 5.2f);
            sprintSpeed = EditorGUILayout.Slider("Sprint speed", sprintSpeed, 4.5f, 7f);

            bool valid = HasRequiredInputs();
            if (sprintSpeed <= runSpeed || runSpeed <= walkSpeed)
                EditorGUILayout.HelpBox("Movement speeds must increase: Walk < Run < Sprint.", MessageType.Error);
            else if (!valid)
                EditorGUILayout.HelpBox("Required: a model prefab with a valid Humanoid Avatar, plus Idle, Walk, Run, Sprint, Jump Start, Fall Loop and Landing clips.", MessageType.Warning);

            EditorGUILayout.Space(10f);
            EditorGUI.BeginDisabledGroup(!valid || walkSpeed >= runSpeed || runSpeed >= sprintSpeed);
            if (GUILayout.Button("Build Player Prefab and Animator", GUILayout.Height(36f)))
                BuildHero();
            EditorGUI.EndDisabledGroup();
        }

        private static AnimationClip ClipField(string label, AnimationClip clip)
        {
            return (AnimationClip)EditorGUILayout.ObjectField(label, clip, typeof(AnimationClip), false);
        }

        private bool HasRequiredInputs()
        {
            if (modelPrefab == null || idleClip == null || walkClip == null || runClip == null
                || sprintClip == null || jumpStartClip == null || fallLoopClip == null || landClip == null)
                return false;

            Animator sourceAnimator = modelPrefab.GetComponentInChildren<Animator>(true);
            return sourceAnimator != null
                && sourceAnimator.avatar != null
                && sourceAnimator.avatar.isValid
                && sourceAnimator.avatar.isHuman;
        }

        private void BuildHero()
        {
            if (!HasRequiredInputs())
            {
                EditorUtility.DisplayDialog("THE SHADE", "The model must contain a valid Humanoid Animator Avatar. Check the model Rig import settings first.", "OK");
                return;
            }

            AnimatorController controllerAsset = null;
            GameObject playerRoot = null;

            try
            {
                EnsureAssetFolder("Assets/THE_SHADE/Animation");
                EnsureAssetFolder("Assets/THE_SHADE/Animation/Generated");
                EnsureAssetFolder("Assets/THE_SHADE/Prefabs");
                EnsureAssetFolder("Assets/THE_SHADE/Prefabs/Player");

                string controllerPath = AssetDatabase.GenerateUniqueAssetPath(
                    "Assets/THE_SHADE/Animation/Generated/THE_SHADE_Hero.controller");
                controllerAsset = CreateAnimatorController(controllerPath);

                playerRoot = new GameObject("THE_SHADE_Player");
                Undo.RegisterCreatedObjectUndo(playerRoot, "Create THE SHADE Player");

                CharacterController capsule = playerRoot.AddComponent<CharacterController>();
                capsule.height = targetHeight;
                capsule.radius = Mathf.Min(0.32f, targetHeight * 0.18f);
                capsule.center = new Vector3(0f, targetHeight * 0.5f, 0f);
                capsule.minMoveDistance = 0f;
                capsule.skinWidth = 0.035f;
                capsule.stepOffset = Mathf.Min(0.28f, targetHeight * 0.16f);
                capsule.slopeLimit = 48f;

                playerRoot.AddComponent<PlayerInputRouter>();
                ThirdPersonMotor motor = playerRoot.AddComponent<ThirdPersonMotor>();
                SerializedObject motorSetup = new SerializedObject(motor);
                motorSetup.FindProperty("walkSpeed").floatValue = walkSpeed;
                motorSetup.FindProperty("runSpeed").floatValue = runSpeed;
                motorSetup.FindProperty("sprintSpeed").floatValue = sprintSpeed;
                motorSetup.FindProperty("characterHeight").floatValue = targetHeight;
                motorSetup.FindProperty("characterRadius").floatValue = Mathf.Min(0.32f, targetHeight * 0.18f);
                motorSetup.ApplyModifiedPropertiesWithoutUndo();
                capsule.height = targetHeight;
                capsule.radius = Mathf.Min(0.32f, targetHeight * 0.18f);
                capsule.center = new Vector3(0f, targetHeight * 0.5f, 0f);

                GameObject modelInstance = PrefabUtility.InstantiatePrefab(modelPrefab) as GameObject;
                if (modelInstance == null)
                    throw new InvalidOperationException("Unity could not instantiate the selected character prefab.");

                Undo.RegisterCreatedObjectUndo(modelInstance, "Add Hero Model");
                modelInstance.transform.SetParent(playerRoot.transform, false);
                modelInstance.transform.localPosition = Vector3.zero;
                modelInstance.transform.localRotation = Quaternion.identity;
                modelInstance.transform.localScale = Vector3.one;

                if (!TryGetRenderBounds(modelInstance, out Bounds initialBounds) || initialBounds.size.y <= 0.05f)
                    throw new InvalidOperationException("The selected model has no measurable Renderer bounds.");

                float scaleFactor = targetHeight / initialBounds.size.y;
                modelInstance.transform.localScale = Vector3.one * scaleFactor;

                Physics.SyncTransforms();
                if (!TryGetRenderBounds(modelInstance, out Bounds scaledBounds))
                    throw new InvalidOperationException("The character bounds could not be recalculated after scaling.");

                Vector3 modelPosition = modelInstance.transform.localPosition;
                modelPosition.y += playerRoot.transform.position.y - scaledBounds.min.y;
                modelInstance.transform.localPosition = modelPosition;

                Animator animator = modelInstance.GetComponentInChildren<Animator>(true);
                if (animator == null || animator.avatar == null || !animator.avatar.isValid || !animator.avatar.isHuman)
                    throw new InvalidOperationException("The imported character lost its valid Humanoid Avatar after instantiation.");

                animator.runtimeAnimatorController = controllerAsset;
                animator.applyRootMotion = false;

                CharacterAnimatorBridge bridge = animator.GetComponent<CharacterAnimatorBridge>();
                if (bridge == null)
                    bridge = animator.gameObject.AddComponent<CharacterAnimatorBridge>();
                bridge.Configure(animator, playerRoot.transform);

                FootstepAudio footsteps = playerRoot.AddComponent<FootstepAudio>();
                footsteps.Configure(animator);

                CharacterAnimationEventRelay eventRelay = animator.GetComponent<CharacterAnimationEventRelay>();
                if (eventRelay == null)
                    eventRelay = animator.gameObject.AddComponent<CharacterAnimationEventRelay>();
                eventRelay.Configure(footsteps);

                SerializedObject motorSerialized = new SerializedObject(motor);
                SerializedProperty bridgeProperty = motorSerialized.FindProperty("animatorBridge");
                if (bridgeProperty != null)
                    bridgeProperty.objectReferenceValue = bridge;
                motorSerialized.ApplyModifiedPropertiesWithoutUndo();

                string prefabPath = AssetDatabase.GenerateUniqueAssetPath(
                    "Assets/THE_SHADE/Prefabs/Player/THE_SHADE_Player.prefab");
                bool prefabSaved;
                PrefabUtility.SaveAsPrefabAssetAndConnect(
                    playerRoot,
                    prefabPath,
                    InteractionMode.UserAction,
                    out prefabSaved);

                if (!prefabSaved)
                    throw new InvalidOperationException("Unity failed to save the player prefab.");

                if (cameraRig != null)
                {
                    SerializedObject cameraProperty = new SerializedObject(motor);
                    SerializedProperty cameraReference = cameraProperty.FindProperty("cameraRig");
                    if (cameraReference != null)
                    {
                        cameraReference.objectReferenceValue = cameraRig;
                        cameraProperty.ApplyModifiedProperties();
                    }

                    cameraRig.SetTarget(playerRoot.transform);
                    EditorUtility.SetDirty(cameraRig);
                }

                EditorSceneManager.MarkSceneDirty(playerRoot.scene);
                AssetDatabase.SaveAssets();
                Selection.activeGameObject = playerRoot;
                EditorGUIUtility.PingObject(AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath));

                string cameraMessage = cameraRig == null
                    ? "\nAssign an OrbitCameraRig to ThirdPersonMotor in the Inspector and set its target to this player."
                    : "\nThe supplied scene camera rig has been linked to this player.";

                EditorUtility.DisplayDialog(
                    "THE SHADE — Hero created",
                    "Player prefab saved:\n" + prefabPath
                    + "\n\nAnimator Controller:\n" + controllerAsset.name
                    + "\n\nVisual height: " + targetHeight.ToString("0.00") + " m"
                    + "\nModel scale multiplier: " + scaleFactor.ToString("0.000")
                    + cameraMessage
                    + "\n\nSet footstep audio clips and animation events on the left/right foot contacts before calling the animation set complete.",
                    "OK");
            }
            catch (Exception exception)
            {
                if (playerRoot != null && !PrefabUtility.IsPartOfPrefabInstance(playerRoot))
                    DestroyImmediate(playerRoot);

                Debug.LogException(exception);
                EditorUtility.DisplayDialog("THE SHADE — Hero setup failed", exception.Message, "OK");
            }
        }

        private AnimatorController CreateAnimatorController(string assetPath)
        {
            AnimatorController controller = AnimatorController.CreateAnimatorControllerAtPath(assetPath);
            AddParameter(controller, "MoveSpeed", AnimatorControllerParameterType.Float);
            AddParameter(controller, "MoveAmount", AnimatorControllerParameterType.Float);
            AddParameter(controller, "MoveX", AnimatorControllerParameterType.Float);
            AddParameter(controller, "MoveY", AnimatorControllerParameterType.Float);
            AddParameter(controller, "TurnRate", AnimatorControllerParameterType.Float);
            AddParameter(controller, "VerticalSpeed", AnimatorControllerParameterType.Float);
            AddParameter(controller, "Grounded", AnimatorControllerParameterType.Bool);
            AddParameter(controller, "Sprint", AnimatorControllerParameterType.Bool);
            AddParameter(controller, "Jump", AnimatorControllerParameterType.Trigger);
            AddParameter(controller, "Land", AnimatorControllerParameterType.Trigger);
            AddParameter(controller, "Interact", AnimatorControllerParameterType.Trigger);

            AnimatorControllerLayer[] layers = controller.layers;
            layers[0].iKPass = true;
            controller.layers = layers;

            AnimatorStateMachine stateMachine = controller.layers[0].stateMachine;
            AnimatorState locomotion = stateMachine.AddState("Locomotion", new Vector3(260f, 100f));
            stateMachine.defaultState = locomotion;

            BlendTree locomotionTree = new BlendTree
            {
                name = "Hero_Locomotion_1D",
                blendType = BlendTreeType.Simple1D,
                blendParameter = "MoveSpeed",
                useAutomaticThresholds = false
            };
            locomotionTree.AddChild(idleClip, 0f);
            locomotionTree.AddChild(walkClip, walkSpeed / sprintSpeed);
            locomotionTree.AddChild(runClip, runSpeed / sprintSpeed);
            locomotionTree.AddChild(sprintClip, 1f);
            AssetDatabase.AddObjectToAsset(locomotionTree, controller);
            locomotion.motion = locomotionTree;

            AnimatorState jumpStart = stateMachine.AddState("Jump_Start", new Vector3(560f, 20f));
            AnimatorState fallLoop = stateMachine.AddState("Fall_Loop", new Vector3(820f, 20f));
            AnimatorState landing = stateMachine.AddState("Landing", new Vector3(1080f, 20f));
            jumpStart.motion = jumpStartClip;
            fallLoop.motion = fallLoopClip;
            landing.motion = landClip;

            AnimatorStateTransition fallFromEdge = locomotion.AddTransition(fallLoop);
            fallFromEdge.hasExitTime = false;
            fallFromEdge.duration = 0.12f;
            fallFromEdge.AddCondition(AnimatorConditionMode.IfNot, 0f, "Grounded");
            fallFromEdge.AddCondition(AnimatorConditionMode.Less, -0.1f, "VerticalSpeed");

            AnimatorStateTransition beginJump = locomotion.AddTransition(jumpStart);
            ConfigureTriggerTransition(beginJump, "Jump", 0.08f);

            AnimatorStateTransition reachApex = jumpStart.AddTransition(fallLoop);
            reachApex.hasExitTime = false;
            reachApex.duration = 0.1f;
            reachApex.AddCondition(AnimatorConditionMode.Less, 0f, "VerticalSpeed");

            AnimatorStateTransition landFromStart = jumpStart.AddTransition(landing);
            ConfigureTriggerTransition(landFromStart, "Land", 0.08f);

            AnimatorStateTransition landFromFall = fallLoop.AddTransition(landing);
            ConfigureTriggerTransition(landFromFall, "Land", 0.08f);

            AnimatorStateTransition recover = landing.AddTransition(locomotion);
            recover.hasExitTime = true;
            recover.exitTime = 0.88f;
            recover.duration = 0.12f;

            if (interactionClip != null)
            {
                AnimatorState interaction = stateMachine.AddState("Interaction", new Vector3(560f, 260f));
                interaction.motion = interactionClip;

                AnimatorStateTransition enterInteraction = stateMachine.AddAnyStateTransition(interaction);
                ConfigureTriggerTransition(enterInteraction, "Interact", 0.1f);

                AnimatorStateTransition leaveInteraction = interaction.AddTransition(locomotion);
                leaveInteraction.hasExitTime = true;
                leaveInteraction.exitTime = 0.95f;
                leaveInteraction.duration = 0.14f;
            }

            EditorUtility.SetDirty(controller);
            AssetDatabase.SaveAssets();
            return controller;
        }

        private static void ConfigureTriggerTransition(AnimatorStateTransition transition, string trigger, float duration)
        {
            transition.hasExitTime = false;
            transition.duration = duration;
            transition.AddCondition(AnimatorConditionMode.If, 0f, trigger);
        }

        private static void AddParameter(AnimatorController controller, string parameterName, AnimatorControllerParameterType type)
        {
            controller.AddParameter(parameterName, type);
        }

        private static bool TryGetRenderBounds(GameObject root, out Bounds combined)
        {
            Renderer[] renderers = root.GetComponentsInChildren<Renderer>(true);
            bool found = false;
            combined = new Bounds(root.transform.position, Vector3.zero);

            for (int i = 0; i < renderers.Length; i++)
            {
                Renderer renderer = renderers[i];
                if (renderer == null || !renderer.enabled)
                    continue;

                if (!found)
                {
                    combined = renderer.bounds;
                    found = true;
                }
                else
                {
                    combined.Encapsulate(renderer.bounds);
                }
            }

            return found;
        }

        private static void EnsureAssetFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path))
                return;

            int separator = path.LastIndexOf('/');
            string parent = path.Substring(0, separator);
            string folder = path.Substring(separator + 1);
            EnsureAssetFolder(parent);
            AssetDatabase.CreateFolder(parent, folder);
        }
    }
}
