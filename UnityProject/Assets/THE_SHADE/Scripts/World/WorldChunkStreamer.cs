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
        public string sceneName;
        public Bounds worldBounds = new Bounds(Vector3.zero, new Vector3(60f, 40f, 60f));
        [Min(5f)] public float loadDistance = 55f;
        [Min(5f)] public float unloadHysteresis = 25f;
    }

    public sealed class WorldChunkStreamer : MonoBehaviour
    {
        [SerializeField] private Transform player;
        [SerializeField] private List<WorldChunkDefinition> chunks = new List<WorldChunkDefinition>();
        [SerializeField, Min(0.25f)] private float updateInterval = 1f;

        private readonly HashSet<string> pendingScenes = new HashSet<string>();
        private float nextUpdateTime;

        private void Update()
        {
            if (player == null || Time.time < nextUpdateTime)
                return;

            nextUpdateTime = Time.time + updateInterval;

            foreach (WorldChunkDefinition chunk in chunks)
            {
                if (chunk == null || string.IsNullOrWhiteSpace(chunk.sceneName))
                    continue;

                float distanceSquared = chunk.worldBounds.SqrDistance(player.position);
                float loadDistanceSquared = chunk.loadDistance * chunk.loadDistance;
                float unloadDistance = chunk.loadDistance + chunk.unloadHysteresis;
                Scene scene = SceneManager.GetSceneByName(chunk.sceneName);
                bool loaded = scene.IsValid() && scene.isLoaded;

                if (!loaded && distanceSquared <= loadDistanceSquared)
                    StartCoroutine(LoadChunk(chunk.sceneName));
                else if (loaded && scene.name != SceneManager.GetActiveScene().name
                    && distanceSquared > unloadDistance * unloadDistance)
                    StartCoroutine(UnloadChunk(scene));
            }
        }

        private IEnumerator LoadChunk(string sceneName)
        {
            if (!pendingScenes.Add(sceneName))
                yield break;

            AsyncOperation operation = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive);
            if (operation != null)
            {
                while (!operation.isDone)
                    yield return null;
            }
            pendingScenes.Remove(sceneName);
        }

        private IEnumerator UnloadChunk(Scene scene)
        {
            if (!pendingScenes.Add(scene.name))
                yield break;

            AsyncOperation operation = SceneManager.UnloadSceneAsync(scene);
            if (operation != null)
            {
                while (!operation.isDone)
                    yield return null;
            }
            pendingScenes.Remove(scene.name);
        }
    }
}
