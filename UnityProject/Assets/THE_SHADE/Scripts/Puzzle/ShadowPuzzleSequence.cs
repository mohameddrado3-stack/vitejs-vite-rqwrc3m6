using System;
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

        public bool IsSolved => solved;
        public event Action PuzzleSolved;

        public void ConfigureReceivers(IEnumerable<ShadowPuzzleReceiver> values)
        {
            if (receivers == null)
                receivers = new List<ShadowPuzzleReceiver>();
            else
                receivers.Clear();

            if (values != null)
            {
                foreach (ShadowPuzzleReceiver receiver in values)
                    if (receiver != null)
                        receivers.Add(receiver);
            }
            solved = false;
        }

        private void Awake()
        {
            exitOpenHash = Animator.StringToHash(exitOpenParameter);
        }

        private void OnValidate()
        {
            if (receivers == null)
                receivers = new List<ShadowPuzzleReceiver>();

            if (string.IsNullOrWhiteSpace(exitOpenParameter))
                exitOpenParameter = "Open";

            exitOpenHash = Animator.StringToHash(exitOpenParameter);
        }

        private void Update()
        {
            if (solved || receivers == null || receivers.Count == 0)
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
            PuzzleSolved?.Invoke();
        }

        public void ResetPuzzle()
        {
            solved = false;

            if (receivers != null)
            {
                for (int i = 0; i < receivers.Count; i++)
                    receivers[i]?.ResetReceiverState();
            }

            if (exitAnimator != null)
                exitAnimator.SetBool(exitOpenHash, false);
        }
    }
}
