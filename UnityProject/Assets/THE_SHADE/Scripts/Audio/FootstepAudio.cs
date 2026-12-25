using UnityEngine;

namespace TheShade.Audio
{
    [RequireComponent(typeof(AudioSource))]
    public sealed class FootstepAudio : MonoBehaviour
    {
        [SerializeField] private AudioClip[] footstepClips;
        [SerializeField, Range(0f, 1f)] private float volume = 0.62f;
        [SerializeField, Range(0.8f, 1.2f)] private float minimumPitch = 0.94f;
        [SerializeField, Range(0.8f, 1.2f)] private float maximumPitch = 1.06f;
        [SerializeField] private LayerMask groundLayers = ~0;
        [SerializeField] private float surfaceOffset = 0.25f;

        private AudioSource source;

        private void Awake()
        {
            source = GetComponent<AudioSource>();
            source.playOnAwake = false;
            source.spatialBlend = 1f;
        }

        public void PlayFootstep()
        {
            if (footstepClips == null || footstepClips.Length == 0 || source == null)
                return;
            AudioClip clip = footstepClips[Random.Range(0, footstepClips.Length)];
            if (clip == null)
                return;
            source.pitch = Random.Range(minimumPitch, maximumPitch);
            source.PlayOneShot(clip, volume);
        }

        public void PlayFootstepOnGround()
        {
            if (Physics.Raycast(transform.position + Vector3.up * surfaceOffset,
                    Vector3.down, out _, 1.6f, groundLayers, QueryTriggerInteraction.Ignore))
                PlayFootstep();
        }
    }
}
