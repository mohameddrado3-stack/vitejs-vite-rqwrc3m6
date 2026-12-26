using System;
using System.Collections;
using System.IO;
using UniGLTF;
using UniVRM10;
using UnityEngine;
using UnityEngine.Networking;
using TheShade.Audio;
using TheShade.Animation;

namespace TheShade.Player
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(ThirdPersonMotor))]
    public sealed class VrmHeroRuntimeLoader : MonoBehaviour
    {
        public enum HeroCharacterAsset
        {
            Alloy,
            Digital,
            Altered,
            Xzander
        }

        [Header("Select one licensed VRM character")]
        [SerializeField] private HeroCharacterAsset selectedCharacter = HeroCharacterAsset.Alloy;
        [SerializeField] private RuntimeAnimatorController animatorController;
        [SerializeField] private Transform visualAnchor;
        [SerializeField, Min(1.2f)] private float targetVisualHeight = 1.8f;
        [SerializeField] private float modelYawOffset;
        [SerializeField] private bool loadOnStart = true;
        [SerializeField] private bool allowMissingAssetFallback;

        [Header("Diagnostics")]
        [SerializeField] private bool logModelMeasurements = true;

        private ThirdPersonMotor motor;
        private Vrm10Instance loadedVrm;
        private bool isLoading;
        private bool hasLoaded;

        public event Action<GameObject> CharacterLoaded;
        public bool IsLoading => isLoading;
        public bool HasLoaded => hasLoaded;

        public void SetSelectedCharacter(HeroCharacterAsset character)
        {
            if (isLoading || hasLoaded)
                return;
            selectedCharacter = character;
        }

        public void SetAnimatorController(RuntimeAnimatorController controller)
        {
            if (isLoading || hasLoaded)
                return;
            animatorController = controller;
        }

        public void SetAllowMissingAssetFallback(bool allowFallback)
        {
            allowMissingAssetFallback = allowFallback;
        }

        private void Awake()
        {
            motor = GetComponent<ThirdPersonMotor>();
            if (visualAnchor == null)
                visualAnchor = transform;
        }

        private void Start()
        {
            if (loadOnStart)
                StartCoroutine(LoadCharacter());
        }

        public void LoadCharacterNow()
        {
            if (!isLoading && !hasLoaded)
                StartCoroutine(LoadCharacter());
        }

        private IEnumerator LoadCharacter()
        {
            if (isLoading || hasLoaded)
                yield break;

            bool hasAnimationController = animatorController != null;
            if (!hasAnimationController)
                Debug.LogWarning("THE SHADE: no Humanoid Animator Controller is assigned. The selected VRM will still load and remain visible; locomotion animation and animation-event footsteps will stay inactive until a controller is assigned.", this);

            isLoading = true;
            string relativePath = GetCharacterRelativePath(selectedCharacter);
            string fullPath = Path.Combine(Application.streamingAssetsPath, relativePath).Replace('\\', '/');
            string requestUri;

            try
            {
                requestUri = fullPath.Contains("://") || fullPath.StartsWith("jar:", StringComparison.OrdinalIgnoreCase)
                    ? fullPath
                    : new Uri(fullPath).AbsoluteUri;
            }
            catch (Exception exception)
            {
                Debug.LogError("THE SHADE: invalid StreamingAssets path. " + exception.Message, this);
                isLoading = false;
                yield break;
            }

            using (UnityWebRequest request = UnityWebRequest.Get(requestUri))
            {
                yield return request.SendWebRequest();

                if (request.result != UnityWebRequest.Result.Success)
                {
                    string message = "THE SHADE: could not load the hero VRM at '" + requestUri + "'. " + request.error
                        + " Place the licensed .vrm file under Assets/StreamingAssets/" + relativePath + ".";
                    if (allowMissingAssetFallback)
                        Debug.LogWarning(message + " The temporary hero visual will remain active.", this);
                    else
                        Debug.LogError(message, this);
                    isLoading = false;
                    yield break;
                }

                byte[] modelBytes = request.downloadHandler.data;
                if (modelBytes == null || modelBytes.Length < 16)
                {
                    Debug.LogError("THE SHADE: the downloaded VRM file is empty or invalid.", this);
                    isLoading = false;
                    yield break;
                }

                System.Threading.Tasks.Task<Vrm10Instance> loadTask;
                try
                {
                    loadTask = Vrm10.LoadBytesAsync(
                        new ReadOnlyMemory<byte>(modelBytes),
                        canLoadVrm0X: true,
                        showMeshes: false,
                        materialGenerator: new UrpVrm10MaterialDescriptorGenerator());
                }
                catch (Exception exception)
                {
                    Debug.LogError("THE SHADE: VRM import could not start. " + exception.Message, this);
                    isLoading = false;
                    yield break;
                }

                while (!loadTask.IsCompleted)
                    yield return null;

                if (loadTask.IsCanceled || loadTask.IsFaulted)
                {
                    string reason = loadTask.Exception != null
                        ? loadTask.Exception.GetBaseException().Message
                        : "VRM loading was cancelled.";
                    Debug.LogError("THE SHADE: VRM import failed. " + reason, this);
                    isLoading = false;
                    yield break;
                }

                loadedVrm = loadTask.Result;
            }

            if (loadedVrm == null)
            {
                Debug.LogError("THE SHADE: UniVRM returned no character instance.", this);
                isLoading = false;
                yield break;
            }

            RuntimeGltfInstance runtimeInstance = loadedVrm.GetComponent<RuntimeGltfInstance>();
            if (runtimeInstance == null)
            {
                Debug.LogError("THE SHADE: the VRM instance has no RuntimeGltfInstance.", this);
                Destroy(loadedVrm.gameObject);
                loadedVrm = null;
                isLoading = false;
                yield break;
            }

            runtimeInstance.ShowMeshes();
            runtimeInstance.EnableUpdateWhenOffscreen();

            Vrm10BlinkDriver blinkDriver = loadedVrm.GetComponent<Vrm10BlinkDriver>();
            if (blinkDriver == null)
                blinkDriver = loadedVrm.gameObject.AddComponent<Vrm10BlinkDriver>();

            Transform modelRoot = loadedVrm.transform;
            modelRoot.SetParent(visualAnchor, false);
            modelRoot.localPosition = Vector3.zero;
            modelRoot.localRotation = Quaternion.Euler(0f, modelYawOffset, 0f);
            modelRoot.localScale = Vector3.one;

            Physics.SyncTransforms();
            if (!TryGetRenderBounds(modelRoot, out Bounds initialBounds) || initialBounds.size.y <= 0.05f)
            {
                Debug.LogError("THE SHADE: imported VRM has no measurable character render bounds.", this);
                Destroy(loadedVrm.gameObject);
                loadedVrm = null;
                isLoading = false;
                yield break;
            }

            float scaleMultiplier = targetVisualHeight / initialBounds.size.y;
            modelRoot.localScale = Vector3.one * scaleMultiplier;
            Physics.SyncTransforms();

            if (!TryGetRenderBounds(modelRoot, out Bounds scaledBounds))
            {
                Debug.LogError("THE SHADE: character bounds could not be measured after scaling.", this);
                Destroy(loadedVrm.gameObject);
                loadedVrm = null;
                isLoading = false;
                yield break;
            }

            Vector3 groundedPosition = modelRoot.position;
            groundedPosition.y += transform.position.y - scaledBounds.min.y;
            modelRoot.position = groundedPosition;

            Animator animator = modelRoot.GetComponentInChildren<Animator>(true);
            if (animator == null || animator.avatar == null || !animator.avatar.isValid || !animator.avatar.isHuman)
            {
                Debug.LogError("THE SHADE: imported VRM does not provide a valid Humanoid Avatar.", this);
                Destroy(loadedVrm.gameObject);
                loadedVrm = null;
                isLoading = false;
                yield break;
            }

            animator.runtimeAnimatorController = animatorController;
            animator.applyRootMotion = false;

            FootstepAudio footsteps = GetComponent<FootstepAudio>();
            if (footsteps == null)
                footsteps = gameObject.AddComponent<FootstepAudio>();
            footsteps.Configure(animator);
            motor.ConfigureFootstepAudio(footsteps);

            if (hasAnimationController)
            {
                ProceduralHumanoidMotion fallbackMotion = animator.GetComponent<ProceduralHumanoidMotion>();
                if (fallbackMotion != null)
                    fallbackMotion.enabled = false;

                CharacterAnimatorBridge bridge = animator.GetComponent<CharacterAnimatorBridge>();
                if (bridge == null)
                    bridge = animator.gameObject.AddComponent<CharacterAnimatorBridge>();
                bridge.Configure(animator, transform);
                motor.ConfigureAnimatorBridge(bridge);

                CharacterAnimationEventRelay eventRelay = animator.GetComponent<CharacterAnimationEventRelay>();
                if (eventRelay == null)
                    eventRelay = animator.gameObject.AddComponent<CharacterAnimationEventRelay>();
                eventRelay.Configure(footsteps);
            }
            else
            {
                ProceduralHumanoidMotion fallbackMotion = animator.GetComponent<ProceduralHumanoidMotion>();
                if (fallbackMotion == null)
                    fallbackMotion = animator.gameObject.AddComponent<ProceduralHumanoidMotion>();
                fallbackMotion.Configure(animator, motor);
            }

            if (logModelMeasurements)
            {
                Debug.Log(
                    "THE SHADE hero loaded. Source height: " + initialBounds.size.y.ToString("0.000")
                    + " m; applied scale: " + scaleMultiplier.ToString("0.000")
                    + "; final height: " + scaledBounds.size.y.ToString("0.000")
                    + " m; triangles: " + CountTriangles(modelRoot) + ".",
                    this);
            }

            hasLoaded = true;
            isLoading = false;
            CharacterLoaded?.Invoke(loadedVrm.gameObject);
        }

        private static string GetCharacterRelativePath(HeroCharacterAsset character)
        {
            switch (character)
            {
                case HeroCharacterAsset.Alloy:
                    return "Characters/Alloy.vrm";
                case HeroCharacterAsset.Digital:
                    return "Characters/Digital.vrm";
                case HeroCharacterAsset.Altered:
                    return "Characters/Altered.vrm";
                case HeroCharacterAsset.Xzander:
                    return "Characters/Xzander.vrm";
                default:
                    return "Characters/Alloy.vrm";
            }
        }

        private static bool TryGetRenderBounds(Transform root, out Bounds combined)
        {
            Renderer[] renderers = root.GetComponentsInChildren<Renderer>(true);
            bool found = false;
            combined = new Bounds(root.position, Vector3.zero);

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

        private static int CountTriangles(Transform root)
        {
            MeshFilter[] meshFilters = root.GetComponentsInChildren<MeshFilter>(true);
            SkinnedMeshRenderer[] skinnedMeshes = root.GetComponentsInChildren<SkinnedMeshRenderer>(true);
            int total = 0;

            for (int i = 0; i < meshFilters.Length; i++)
            {
                Mesh mesh = meshFilters[i] != null ? meshFilters[i].sharedMesh : null;
                if (mesh == null)
                    continue;
                for (int subMesh = 0; subMesh < mesh.subMeshCount; subMesh++)
                    total += (int)(mesh.GetIndexCount(subMesh) / 3);
            }

            for (int i = 0; i < skinnedMeshes.Length; i++)
            {
                Mesh mesh = skinnedMeshes[i] != null ? skinnedMeshes[i].sharedMesh : null;
                if (mesh == null)
                    continue;
                for (int subMesh = 0; subMesh < mesh.subMeshCount; subMesh++)
                    total += (int)(mesh.GetIndexCount(subMesh) / 3);
            }

            return total;
        }
    }
}
