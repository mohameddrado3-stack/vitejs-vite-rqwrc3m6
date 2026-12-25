using System;
using UnityEngine;

namespace TheShade.Audio
{
    [Serializable]
    public sealed class FootstepSurfaceSet
    {
        public PhysicMaterial material;
        public AudioClip[] clips;
        [Range(0f, 2f)] public float volumeMultiplier = 1f;
    }

    [RequireComponent(typeof(AudioSource))]
    public sealed class FootstepAudio : MonoBehaviour
    {
        [SerializeField] private AudioClip[] defaultClips;
        [SerializeField] private FootstepSurfaceSet[] surfaceSets;
        [SerializeField, Range(0f, 1f)] private float volume = 0.62f;
        [SerializeField, Range(0.8f, 1.2f)] private float minimumPitch = 0.94f;
        [SerializeField, Range(0.8f, 1.2f)] private float maximumPitch = 1.06f;
        [SerializeField] private LayerMask groundLayers = ~0;
        [SerializeField, Min(0.05f)] private float rayOriginHeight = 0.25f;
        [SerializeField, Min(0.2f)] private float rayDistance = 1.6f;

        private AudioSource source;

        private void Awake()
        {
            source = GetComponent<AudioSource>();
            source.playOnAwake = false;
            source.spatialBlend = 1f;
            source.dopplerLevel = 0f;
        }

        public void PlayFootstepOnGround()
        {
            if (source == null)
                return;

            if (!Physics.Raycast(
                    transform.position + Vector3.up * rayOriginHeight,
                    Vector3.down,
                    out RaycastHit hit,
                    rayDistance,
                    groundLayers,
                    QueryTriggerInteraction.Ignore))
                return;

            AudioClip[] clips = defaultClips;
            float surfaceVolume = 1f;
            PhysicMaterial groundMaterial = hit.collider != null
                ? hit.collider.sharedMaterial
                : null;

            if (groundMaterial != null && surfaceSets != null)
            {
                for (int i = 0; i < surfaceSets.Length; i++)
                {
                    FootstepSurfaceSet surface = surfaceSets[i];
                    if (surface == null || surface.material != groundMaterial)
                        continue;

                    clips = surface.clips;
                    surfaceVolume = surface.volumeMultiplier;
                    break;
                }
            }

            PlayRandom(clips, surfaceVolume);
        }

        private void PlayRandom(AudioClip[] clips, float surfaceVolume)
        {
            if (clips == null || clips.Length == 0 || source == null)
                return;

            AudioClip clip = clips[UnityEngine.Random.Range(0, clips.Length)];
            if (clip == null)
                return;

            source.pitch = UnityEngine.Random.Range(minimumPitch, maximumPitch);
            source.PlayOneShot(clip, volume * surfaceVolume);
        }
    }
}
