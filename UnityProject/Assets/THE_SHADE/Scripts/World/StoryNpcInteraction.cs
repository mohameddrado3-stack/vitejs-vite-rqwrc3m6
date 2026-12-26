using UnityEngine;
using TheShade.Player;

namespace TheShade.Runtime
{
    [DisallowMultipleComponent]
    public sealed class StoryNpcInteraction : MonoBehaviour
    {
        [SerializeField] private string characterName = "Archivist";
        [SerializeField, TextArea(2, 4)] private string dialogue = "The light is not the key. The shape of its shadow is.";
        [SerializeField, Min(1f)] private float interactionRadius = 3.1f;
        [SerializeField, Min(1f)] private float turnSpeed = 5f;

        private ThirdPersonMotor playerMotor;
        private MobileGameHUD hud;
        private Transform player;
        private bool subscribed;
        private bool wasInRange;

        public void ConfigureDialogue(string name, string text)
        {
            characterName = string.IsNullOrWhiteSpace(name) ? "Wanderer" : name;
            dialogue = string.IsNullOrWhiteSpace(text) ? "The seal is waiting." : text;
        }

        public void Configure(ThirdPersonMotor motor, MobileGameHUD gameHud)
        {
            if (subscribed && playerMotor != null)
                playerMotor.InteractPressed -= TrySpeak;

            playerMotor = motor;
            hud = gameHud;
            player = motor != null ? motor.transform : null;

            if (playerMotor != null)
            {
                playerMotor.InteractPressed += TrySpeak;
                subscribed = true;
            }
        }

        private void Update()
        {
            if (player == null)
                return;

            Vector3 offset = player.position - transform.position;
            offset.y = 0f;
            bool inRange = offset.sqrMagnitude <= interactionRadius * interactionRadius;

            if (inRange != wasInRange && hud != null)
            {
                hud.SetStatus(inRange
                    ? characterName.ToUpperInvariant() + " IN RANGE — PRESS F / USE TO SPEAK."
                    : "OBJECTIVE: Restore the First Seal. Find the bronze console and align the obelisk shadow.");
                wasInRange = inRange;
            }

            if (!inRange || offset.sqrMagnitude < 0.01f)
                return;

            Quaternion target = Quaternion.LookRotation(offset.normalized, Vector3.up);
            transform.rotation = Quaternion.Slerp(transform.rotation, target, turnSpeed * Time.deltaTime);
        }

        private void TrySpeak()
        {
            if (player == null || hud == null)
                return;

            float distance = Vector3.Distance(player.position, transform.position);
            if (distance > interactionRadius)
                return;

            hud.SetStatus(characterName.ToUpperInvariant() + ": " + dialogue);
        }

        private void OnDestroy()
        {
            if (subscribed && playerMotor != null)
                playerMotor.InteractPressed -= TrySpeak;
        }
    }
}