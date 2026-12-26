using UnityEngine;
using TheShade.Audio;

namespace TheShade.Player
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Animator))]
    public sealed class CharacterAnimationEventRelay : MonoBehaviour
    {
        [SerializeField] private FootstepAudio footstepAudio;

        public void Configure(FootstepAudio audio)
        {
            footstepAudio = audio;
        }

        public void AnimationEvent_LeftFootstep()
        {
            ResolveFootstepAudio();
            footstepAudio?.PlayLeftFootstep();
        }

        public void AnimationEvent_RightFootstep()
        {
            ResolveFootstepAudio();
            footstepAudio?.PlayRightFootstep();
        }

        public void AnimationEvent_Footstep()
        {
            ResolveFootstepAudio();
            footstepAudio?.PlayFootstepOnGround();
        }

        private void ResolveFootstepAudio()
        {
            if (footstepAudio == null)
                footstepAudio = GetComponentInParent<FootstepAudio>();
        }
    }
}
