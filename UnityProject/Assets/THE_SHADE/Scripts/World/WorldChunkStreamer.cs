using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace TheShade.World
{
    [Serializable]
    public sealed class WorldChunkDefinition
    {
        [Tooltip("Full path of the scene as listed in Build Settings, for example Assets/World/Region_01.unity.")]
        public string scenePath;
        public Bounds worldBounds = new Bounds(Vector3.zero, new Vector3(60f, 40f, 60f));
        [Min(5f)] public float loadDistance = 55f;
        [Min(5f)] public float unloadHysteresis = 25f;
    }

    public sealed class WorldChunkStreamer : MonoBehaviour
    {
        [SerializeField] private Transform player;
        [SerializeField] private List<WorldChunkDefinition> chunks = new List<WorldChunkDefinition>();
        [SerializeField, Min(0.25f)] private float updateInterval = 0.75f;
        [SerializeField, Min(1)] private int maximumConcurrentOperations = 1;

        private readonly HashSet<string> pendingScenes = new HashSet<string>();
        private float nextUpdateTime;
        private int activeOperations;

        private void OnValidate()
        {
            updateInterval = Mathf.Max(0.25f, updateInterval);
            maximumConcurrentOperations = Mathf.Max(1, maximumConcurrentOperations);
        }

        private void Update()
        {
            if (player == null || Time.time < nextUpdateTime)
                return;

            nextUpdateTime = Time.time + updateInterval;

            for (int i = 0; i < chunks.Count; i++)
            {
                WorldChunkDefinition chunk = chunks[i];
                if (chunk == null || string.IsNullOrWhiteSpace(chunk.scenePath))
                    continue;

                float distanceSquared = chunk.worldBounds.SqrDistance(player.position);
                float loadDistanceSquared = chunk.loadDistance * chunk.loadDistance;
                float unloadDistance = chunk.loadDistance + chunk.unloadHysteresis;
                Scene scene = SceneManager.GetSceneByPath(chunk.scenePath);
                bool loaded = scene.IsValid() && scene.isLoaded;
                bool pending = pendingScenes.Contains(chunk.scenePath);

                if (activeOperations >= maximumConcurrentOperations)
                    break;

                if (!loaded && !pending && distanceSquared <= loadDistanceSquared)
                    StartCoroutine(LoadChunk(chunk.scenePath));
                else if (loaded
                    && !pending
                    && scene != SceneManager.GetActiveScene()
                    && distanceSquared > unloadDistance * unloadDistance)
                    StartCoroutine(UnloadChunk(chunk.scenePath, scene));
            }
        }

        private IEnumerator LoadChunk(string scenePath)
        {
            if (!pendingScenes.Add(scenePath))
                yield break;

            activeOperations++;
            AsyncOperation operation = null;

            try
            {
                operation = SceneManager.LoadSceneAsync(scenePath, LoadSceneMode.Additive);
            }
            catch (Exception exception)
            {
                Debug.LogError($"THE SHADE could not start loading world chunk '{scenePath}': {exception.Message}");
            }

            if (operation != null)
            {
                while (!operation.isDone)
                    yield return null;

                Scene loadedScene = SceneManager.GetSceneByPath(scenePath);
                if (!loadedScene.IsValid() || !loadedScene.isLoaded)
                    Debug.LogError($"THE SHADE world chunk did not become available: {scenePath}");
            }
            else
            {
                Debug.LogError(
                    $"THE SHADE world chunk is missing or unavailable. Add it to the Android Build Profile: {scenePath}");
            }

            activeOperations = Mathf.Max(0, activeOperations - 1);
            pendingScenes.Remove(scenePath);
        }

        private IEnumerator UnloadChunk(string scenePath, Scene scene)
        {
            if (!pendingScenes.Add(scenePath))
                yield break;

            activeOperations++;
            AsyncOperation operation = null;

            try
            {
                operation = SceneManager.UnloadSceneAsync(scene);
            }
            catch (Exception exception)
            {
                Debug.LogError($"THE SHADE could not unload world chunk '{scenePath}': {exception.Message}");
            }

            if (operation != null)
            {
                while (!operation.isDone)
                    yield return null;
            }

            activeOperations = Mathf.Max(0, activeOperations - 1);
            pendingScenes.Remove(scenePath);
        }

        private void OnDisable()
        {
            StopAllCoroutines();
            pendingScenes.Clear();
            activeOperations = 0;
        }
    }
}
