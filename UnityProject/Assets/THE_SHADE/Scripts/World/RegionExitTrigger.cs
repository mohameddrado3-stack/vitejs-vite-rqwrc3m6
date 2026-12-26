using System;
using UnityEngine;
using TheShade.Player;

namespace TheShade.Runtime
{
    [RequireComponent(typeof(BoxCollider))]
    public sealed class RegionExitTrigger : MonoBehaviour
    {
        public event Action<ThirdPersonMotor> PlayerEntered;

        private bool activated;

        private void Awake()
        {
            BoxCollider trigger = GetComponent<BoxCollider>();
            trigger.isTrigger = true;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (activated)
                return;

            ThirdPersonMotor motor = other.GetComponentInParent<ThirdPersonMotor>();
            if (motor == null)
                return;

            activated = true;
            PlayerEntered?.Invoke(motor);
        }

        public void ResetTrigger()
        {
            activated = false;
        }
    }
}