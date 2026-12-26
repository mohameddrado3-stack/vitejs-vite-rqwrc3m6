using System;
using System.Collections;
using System.IO;
using UniGLTF;
using UniVRM10;
using UnityEngine;
using UnityEngine.Networking;
using TheShade.Animation;

namespace TheShade.Player
{
    [DisallowMultipleComponent]
    public sealed class VrmNpcRuntimeLoader : MonoBehaviour
    {
        [SerializeField] private string streamingAssetsRelativePath = "Characters/Digital.vrm";
        [SerializeField, Min(1.2f)] private float targetHeight = 1.8f;
        [SerializeField] private float yawOffset;
        [SerializeField] private Transform visualAnchor;
        [SerializeField] private bool loadOnStart = true;

        private Vrm10Instance loadedVrm;
        private bool loading;
        private bool loaded;

        public bool IsLoaded => loaded;
        public bool IsLoading => loading;
        public event Action<GameObject> NpcLoaded;

        public void Configure(string relativePath, float height, float yaw)
        {
            if (loading || loaded)
                return;

            streamingAssetsRelativePath = relativePath;
            targetHeight = Mathf.Max(1.2f, height);
            yawOffset = yaw;
            loadOnStart = false;
        }

        private void Awake()
        {
            if (visualAnchor == null)
                visualAnchor = transform;
        }

        private void Start()
        {
            if (loadOnStart)
                StartCoroutine(LoadNpc());
        }

        public void LoadNpcNow()
        {
            if (!loading && !loaded)
                StartCoroutine(LoadNpc());
        }

        private IEnumerator LoadNpc()
        {
            if (loading || loaded)
                yield break;

            loading = true;
            string relative = streamingAssetsRelativePath.Replace('\\', '/').TrimStart('/');
            string filePath = Path.Combine(Application.streamingAssetsPath, relative).Replace('\\', '/');
            string uri;

            try
            {
                uri = filePath.Contains("://") || filePath.StartsWith("jar:", StringComparison.OrdinalIgnoreCase)
                    ? filePath
                    : new Uri(filePath).AbsoluteUri;
            }
            catch (Exception exception)
            {
                Debug.LogWarning("THE SHADE NPC: invalid StreamingAssets path '" + relative + "'. " + exception.Message, this);
                loading = false;
                yield break;
            }

            using (UnityWebRequest request = UnityWebRequest.Get(uri))
            {
                yield return request.SendWebRequest();

                if (request.result != UnityWebRequest.Result.Success)
                {
                    Debug.LogWarning("THE SHADE NPC: optional character file not found at '" + relative + "'. " + request.error, this);
                    loading = false;
                    yield break;
                }

                byte[] bytes = request.downloadHandler.data;
                if (bytes == null || bytes.Length < 16)
                {
                    Debug.LogWarning("THE SHADE NPC: character file is empty or invalid at '" + relative + "'.", this);
                    loading = false;
                    yield break;
                }

                System.Threading.Tasks.Task<Vrm10Instance> task;
                try
                {
                    task = Vrm10.LoadBytesAsync(
                        new ReadOnlyMemory<byte>(bytes),
                        canLoadVrm0X: true,
                        showMeshes: false,
                        materialGenerator: new UrpVrm10MaterialDescriptorGenerator());
                }
                catch (Exception exception)
                {
                    Debug.LogError("THE SHADE NPC: VRM import could not start. " + exception.Message, this);
                    loading = false;
                    yield break;
                }

                while (!task.IsCompleted)
                    yield return null;

                if (task.IsCanceled || task.IsFaulted || task.Result == null)
                {
                    string reason = task.Exception != null
                        ? task.Exception.GetBaseException().Message
                        : "VRM loading was cancelled.";
                    Debug.LogError("THE SHADE NPC: VRM import failed. " + reason, this);
                    loading = false;
                    yield break;
                }

                loadedVrm = task.Result;
            }

            RuntimeGltfInstance instance = loadedVrm.GetComponent<RuntimeGltfInstance>();
            if (instance == null)
            {
                Debug.LogError("THE SHADE NPC: imported model has no RuntimeGltfInstance.", this);
                Destroy(loadedVrm.gameObject);
                loadedVrm = null;
                loading = false;
                yield break;
            }

            instance.ShowMeshes();
            instance.EnableUpdateWhenOffscreen();

            Vrm10BlinkDriver blink = loadedVrm.GetComponent<Vrm10BlinkDriver>();
            if (blink == null)
                blink = loadedVrm.gameObject.AddComponent<Vrm10BlinkDriver>();

            Transform model = loadedVrm.transform;
            model.SetParent(visualAnchor, false);
            model.localPosition = Vector3.zero;
            model.localRotation = Quaternion.Euler(0f, yawOffset, 0f);
            model.localScale = Vector3.one;

            if (!TryGetBounds(model, out Bounds before) || before.size.y < 0.05f)
            {
                Debug.LogError("THE SHADE NPC: the imported character has no measurable render bounds.", this);
                Destroy(loadedVrm.gameObject);
                loadedVrm = null;
                loading = false;
                yield break;
            }

            model.localScale = Vector3.one * (targetHeight / before.size.y);
            Physics.SyncTransforms();

            if (!TryGetBounds(model, out Bounds after))
            {
                Debug.LogError("THE SHADE NPC: character bounds could not be measured after scaling.", this);
                Destroy(loadedVrm.gameObject);
                loadedVrm = null;
                loading = false;
                yield break;
            }

            Vector3 grounded = model.position;
            grounded.y += transform.position.y - after.min.y;
            model.position = grounded;

            Animator npcAnimator = loadedVrm.GetComponentInChildren<Animator>(true);
            if (npcAnimator != null && npcAnimator.avatar != null
                && npcAnimator.avatar.isValid && npcAnimator.isHuman)
            {
                ProceduralHumanoidMotion idleMotion = npcAnimator.GetComponent<ProceduralHumanoidMotion>();
                if (idleMotion == null)
                    idleMotion = npcAnimator.gameObject.AddComponent<ProceduralHumanoidMotion>();
                idleMotion.Configure(npcAnimator, null);
            }
            else
            {
                Debug.LogWarning("THE SHADE NPC: the model loaded, but no valid Humanoid Avatar was available for procedural idle motion.", this);
            }

            loaded = true;
            loading = false;
            NpcLoaded?.Invoke(loadedVrm.gameObject);
        }

        private static bool TryGetBounds(Transform root, out Bounds bounds)
        {
            Renderer[] renderers = root.GetComponentsInChildren<Renderer>(true);
            bool found = false;
            bounds = new Bounds(root.position, Vector3.zero);

            for (int i = 0; i < renderers.Length; i++)
            {
                Renderer renderer = renderers[i];
                if (renderer == null || !renderer.enabled)
                    continue;

                if (!found)
                {
                    bounds = renderer.bounds;
                    found = true;
                }
                else
                {
                    bounds.Encapsulate(renderer.bounds);
                }
            }

            return found;
        }

        private void OnDestroy()
        {
            if (loadedVrm != null)
            {
                Destroy(loadedVrm.gameObject);
                loadedVrm = null;
            }
        }
    }
}