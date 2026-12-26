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
        [SerializeField] private Animator characterAnimator;
        [SerializeField] private Transform leftFoot;
        [SerializeField] private Transform rightFoot;
        [SerializeField] private AudioClip[] defaultClips;
        [SerializeField] private FootstepSurfaceSet[] surfaceSets;
        [SerializeField, Range(0f, 1f)] private float volume = 0.62f;
        [SerializeField, Range(0.8f, 1.2f)] private float minimumPitch = 0.94f;
        [SerializeField, Range(0.8f, 1.2f)] private float maximumPitch = 1.06f;
        [SerializeField] private LayerMask groundLayers = ~0;
        [SerializeField, Min(0.05f)] private float rayOriginHeight = 0.22f;
        [SerializeField, Min(0.2f)] private float rayDistance = 1.15f;

        private AudioSource source;
        private AudioClip lastClip;
        private float distanceSinceStep;
        private float lastPlaybackTime = float.NegativeInfinity;
        private bool nextLeftFoot = true;
        [SerializeField] private bool useDistanceFallback = true;
        [SerializeField, Min(0.1f)] private float minimumStepSpeed = 0.55f;
        [SerializeField, Min(0.3f)] private float walkingStepDistance = 1.22f;
        [SerializeField, Min(0.3f)] private float sprintingStepDistance = 1.62f;

        private void Awake()
        {
            source = GetComponent<AudioSource>();
            source.playOnAwake = false;
            source.spatialBlend = 1f;
            source.dopplerLevel = 0f;
            source.rolloffMode = AudioRolloffMode.Logarithmic;

            if (characterAnimator == null)
                characterAnimator = GetComponentInChildren<Animator>(true);

            if (defaultClips == null || defaultClips.Length == 0)
                defaultClips = new[] { ProceduralSoundLibrary.StoneFootstep };

            CacheFootBones();
        }

        public void Configure(Animator value)
        {
            characterAnimator = value;
            CacheFootBones();
        }

        public void UpdateMovement(float horizontalSpeed, bool grounded, float deltaTime)
        {
            if (!useDistanceFallback || !grounded || horizontalSpeed < minimumStepSpeed)
            {
                if (!grounded || horizontalSpeed < 0.15f)
                    distanceSinceStep = 0f;
                return;
            }

            float normalizedSpeed = Mathf.InverseLerp(1.8f, 6f, horizontalSpeed);
            float distancePerStep = Mathf.Lerp(walkingStepDistance, sprintingStepDistance, normalizedSpeed);
            distanceSinceStep += horizontalSpeed * Mathf.Max(0f, deltaTime);

            if (distanceSinceStep < distancePerStep || Time.time - lastPlaybackTime < 0.09f)
                return;

            distanceSinceStep = Mathf.Max(0f, distanceSinceStep - distancePerStep);
            if (nextLeftFoot)
                PlayLeftFootstep();
            else
                PlayRightFootstep();
            nextLeftFoot = !nextLeftFoot;
        }

        public void PlayLeftFootstep()
        {
            PlayFootstepFrom(leftFoot);
        }

        public void PlayRightFootstep()
        {
            PlayFootstepFrom(rightFoot);
        }

        public void PlayFootstepOnGround()
        {
            PlayFootstepFrom(null);
        }

        private void CacheFootBones()
        {
            if (characterAnimator == null || !characterAnimator.isHuman)
                return;

            leftFoot = characterAnimator.GetBoneTransform(HumanBodyBones.LeftFoot);
            rightFoot = characterAnimator.GetBoneTransform(HumanBodyBones.RightFoot);
        }

        private void PlayFootstepFrom(Transform foot)
        {
            if (source == null)
                return;

            Vector3 footPosition = foot != null ? foot.position : transform.position;
            Vector3 rayOrigin = footPosition + Vector3.up * rayOriginHeight;

            if (!Physics.Raycast(
                    rayOrigin,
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

                    clips = surface.clips != null && surface.clips.Length > 0
                        ? surface.clips
                        : defaultClips;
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

            int index = UnityEngine.Random.Range(0, clips.Length);
            if (clips.Length > 1 && clips[index] == lastClip)
                index = (index + UnityEngine.Random.Range(1, clips.Length)) % clips.Length;

            AudioClip clip = clips[index];
            if (clip == null)
                return;

            lastClip = clip;
            lastPlaybackTime = Time.time;
            distanceSinceStep = 0f;
            source.pitch = UnityEngine.Random.Range(minimumPitch, maximumPitch);
            source.PlayOneShot(clip, volume * surfaceVolume);
        }
    }
}
