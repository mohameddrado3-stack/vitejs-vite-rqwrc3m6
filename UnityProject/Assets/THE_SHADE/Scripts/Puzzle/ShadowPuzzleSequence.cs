using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace TheShade.Puzzle
{
    public sealed class ShadowPuzzleSequence : MonoBehaviour
    {
        [SerializeField] private List<ShadowPuzzleReceiver> receivers = new List<ShadowPuzzleReceiver>();
        [SerializeField] private Animator exitAnimator;
        [SerializeField] private string exitOpenParameter = "Open";
        [SerializeField] private UnityEvent onPuzzleSolved;

        private int exitOpenHash;
        private bool solved;

        private void Awake() => exitOpenHash = Animator.StringToHash(exitOpenParameter);

        private void Update()
        {
            if (solved || receivers.Count == 0)
                return;

            for (int i = 0; i < receivers.Count; i++)
            {
                if (receivers[i] == null || !receivers[i].IsActive)
                    return;
            }

            solved = true;
            if (exitAnimator != null)
                exitAnimator.SetBool(exitOpenHash, true);
            onPuzzleSolved?.Invoke();
        }

        public void ResetPuzzle()
        {
            solved = false;
            if (exitAnimator != null)
                exitAnimator.SetBool(exitOpenHash, false);
        }
    }
}
