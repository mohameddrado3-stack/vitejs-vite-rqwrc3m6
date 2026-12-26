using UnityEngine;
using UniVRM10;

namespace TheShade.Player
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Vrm10Instance))]
    public sealed class Vrm10BlinkDriver : MonoBehaviour
    {
        private enum BlinkState
        {
            Waiting,
            Closing,
            Holding,
            Opening
        }

        [SerializeField, Range(1.5f, 8f)] private float minimumInterval = 2.6f;
        [SerializeField, Range(2f, 12f)] private float maximumInterval = 5.4f;
        [SerializeField, Range(0.04f, 0.2f)] private float closeDuration = 0.085f;
        [SerializeField, Range(0.01f, 0.12f)] private float closedHold = 0.045f;
        [SerializeField, Range(0.04f, 0.25f)] private float openDuration = 0.12f;

        private Vrm10Instance vrm;
        private ExpressionKey blinkKey;
        private BlinkState state;
        private float timer;
        private float blinkWeight;
        private float nextBlinkAt;

        private void OnValidate()
        {
            minimumInterval = Mathf.Max(1.5f, minimumInterval);
            maximumInterval = Mathf.Max(minimumInterval, maximumInterval);
            closeDuration = Mathf.Max(0.04f, closeDuration);
            closedHold = Mathf.Max(0.01f, closedHold);
            openDuration = Mathf.Max(0.04f, openDuration);
        }

        private void Awake()
        {
            vrm = GetComponent<Vrm10Instance>();
            blinkKey = ExpressionKey.CreateFromPreset(ExpressionPreset.blink);
        }

        private void OnEnable()
        {
            state = BlinkState.Waiting;
            blinkWeight = 0f;
            ScheduleNextBlink();
            ApplyBlinkWeight();
        }

        private void Update()
        {
            if (vrm == null || vrm.Runtime == null || Time.timeScale <= 0f)
                return;

            float deltaTime = Time.deltaTime;
            timer += deltaTime;

            switch (state)
            {
                case BlinkState.Waiting:
                    if (timer >= nextBlinkAt)
                    {
                        state = BlinkState.Closing;
                        timer = 0f;
                    }
                    break;

                case BlinkState.Closing:
                    blinkWeight = Mathf.Clamp01(timer / closeDuration);
                    if (timer >= closeDuration)
                    {
                        blinkWeight = 1f;
                        state = BlinkState.Holding;
                        timer = 0f;
                    }
                    ApplyBlinkWeight();
                    break;

                case BlinkState.Holding:
                    if (timer >= closedHold)
                    {
                        state = BlinkState.Opening;
                        timer = 0f;
                    }
                    break;

                case BlinkState.Opening:
                    blinkWeight = 1f - Mathf.Clamp01(timer / openDuration);
                    ApplyBlinkWeight();
                    if (timer >= openDuration)
                    {
                        blinkWeight = 0f;
                        ApplyBlinkWeight();
                        state = BlinkState.Waiting;
                        timer = 0f;
                        ScheduleNextBlink();
                    }
                    break;
            }
        }

        private void ScheduleNextBlink()
        {
            nextBlinkAt = Random.Range(minimumInterval, Mathf.Max(minimumInterval, maximumInterval));
        }

        private void ApplyBlinkWeight()
        {
            if (vrm != null && vrm.Runtime != null)
                vrm.Runtime.Expression.SetWeight(blinkKey, blinkWeight);
        }

        private void OnDisable()
        {
            blinkWeight = 0f;
            ApplyBlinkWeight();
        }
    }
}
