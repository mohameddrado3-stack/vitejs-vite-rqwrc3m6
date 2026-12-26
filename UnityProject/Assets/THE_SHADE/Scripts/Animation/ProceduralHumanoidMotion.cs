using UnityEngine;
using TheShade.Player;

namespace TheShade.Animation
{
    [DisallowMultipleComponent]
    public sealed class ProceduralHumanoidMotion : MonoBehaviour
    {
        [SerializeField] private Animator animator;
        [SerializeField] private ThirdPersonMotor movementSource;
        [SerializeField, Min(0.1f)] private float referenceMoveSpeed = 4.6f;
        [SerializeField, Range(0f, 35f)] private float legSwingDegrees = 22f;
        [SerializeField, Range(0f, 28f)] private float armSwingDegrees = 16f;
        [SerializeField, Range(0f, 35f)] private float kneeBendDegrees = 18f;
        [SerializeField, Range(0f, 0.05f)] private float walkingBob = 0.018f;
        [SerializeField, Range(0f, 0.02f)] private float breathingBob = 0.006f;
        [SerializeField, Range(0.1f, 3f)] private float breathingSpeed = 1.15f;

        private Transform hips;
        private Transform spine;
        private Transform chest;
        private Transform head;
        private Transform leftUpperArm;
        private Transform rightUpperArm;
        private Transform leftUpperLeg;
        private Transform rightUpperLeg;
        private Transform leftLowerLeg;
        private Transform rightLowerLeg;

        private Quaternion hipsRotation;
        private Quaternion spineRotation;
        private Quaternion chestRotation;
        private Quaternion headRotation;
        private Quaternion leftArmRotation;
        private Quaternion rightArmRotation;
        private Quaternion leftLegRotation;
        private Quaternion rightLegRotation;
        private Quaternion leftKneeRotation;
        private Quaternion rightKneeRotation;
        private Vector3 hipsPosition;

        private float phase;
        private bool bonesCached;

        public void Configure(Animator targetAnimator, ThirdPersonMotor motor = null)
        {
            animator = targetAnimator;
            movementSource = motor;
            CacheBones();
        }

        private void Awake()
        {
            if (animator == null)
                animator = GetComponent<Animator>();
            CacheBones();
        }

        private void CacheBones()
        {
            if (animator == null || bonesCached)
                return;

            hips = animator.GetBoneTransform(HumanBodyBones.Hips);
            spine = animator.GetBoneTransform(HumanBodyBones.Spine);
            chest = animator.GetBoneTransform(HumanBodyBones.Chest);
            if (chest == null)
                chest = animator.GetBoneTransform(HumanBodyBones.UpperChest);
            head = animator.GetBoneTransform(HumanBodyBones.Head);
            leftUpperArm = animator.GetBoneTransform(HumanBodyBones.LeftUpperArm);
            rightUpperArm = animator.GetBoneTransform(HumanBodyBones.RightUpperArm);
            leftUpperLeg = animator.GetBoneTransform(HumanBodyBones.LeftUpperLeg);
            rightUpperLeg = animator.GetBoneTransform(HumanBodyBones.RightUpperLeg);
            leftLowerLeg = animator.GetBoneTransform(HumanBodyBones.LeftLowerLeg);
            rightLowerLeg = animator.GetBoneTransform(HumanBodyBones.RightLowerLeg);

            hipsRotation = GetRotation(hips);
            spineRotation = GetRotation(spine);
            chestRotation = GetRotation(chest);
            headRotation = GetRotation(head);
            leftArmRotation = GetRotation(leftUpperArm);
            rightArmRotation = GetRotation(rightUpperArm);
            leftLegRotation = GetRotation(leftUpperLeg);
            rightLegRotation = GetRotation(rightUpperLeg);
            leftKneeRotation = GetRotation(leftLowerLeg);
            rightKneeRotation = GetRotation(rightLowerLeg);
            hipsPosition = hips != null ? hips.localPosition : Vector3.zero;
            bonesCached = true;
        }

        private void LateUpdate()
        {
            if (animator == null)
                return;

            if (animator.runtimeAnimatorController != null)
                return;

            if (!bonesCached)
                CacheBones();
            if (!bonesCached)
                return;

            float speed = movementSource != null ? movementSource.CurrentSpeed : 0f;
            float movementBlend = movementSource == null
                ? 0f
                : Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.12f, referenceMoveSpeed, speed));

            if (movementBlend > 0.01f)
                phase += Time.deltaTime * Mathf.Lerp(4.2f, 8.8f, movementBlend);
            else
                phase += Time.deltaTime * 1.3f;

            float cycle = Mathf.Sin(phase);
            float oppositeCycle = Mathf.Sin(phase + Mathf.PI);
            float breath = Mathf.Sin(Time.time * breathingSpeed);
            float sideSway = Mathf.Sin(Time.time * 0.55f);

            ApplyRotation(hips, hipsRotation, new Vector3(0f, 0f, sideSway * 0.55f));
            ApplyRotation(spine, spineRotation, new Vector3(breath * 0.55f + cycle * 2.4f * movementBlend, 0f, sideSway * 0.7f));
            ApplyRotation(chest, chestRotation, new Vector3(breath * 0.9f + cycle * 1.6f * movementBlend, sideSway * 0.35f, -sideSway * 0.9f));
            ApplyRotation(head, headRotation, new Vector3(-breath * 0.3f, sideSway * 1.1f, -sideSway * 0.6f));

            ApplyRotation(leftUpperArm, leftArmRotation, new Vector3(-cycle * armSwingDegrees * movementBlend, 0f, -1.2f - breath * 0.35f));
            ApplyRotation(rightUpperArm, rightArmRotation, new Vector3(-oppositeCycle * armSwingDegrees * movementBlend, 0f, 1.2f + breath * 0.35f));

            ApplyRotation(leftUpperLeg, leftLegRotation, new Vector3(cycle * legSwingDegrees * movementBlend, 0f, 0f));
            ApplyRotation(rightUpperLeg, rightLegRotation, new Vector3(oppositeCycle * legSwingDegrees * movementBlend, 0f, 0f));
            ApplyRotation(leftLowerLeg, leftKneeRotation, new Vector3(Mathf.Max(0f, -cycle) * kneeBendDegrees * movementBlend, 0f, 0f));
            ApplyRotation(rightLowerLeg, rightKneeRotation, new Vector3(Mathf.Max(0f, -oppositeCycle) * kneeBendDegrees * movementBlend, 0f, 0f));

            if (hips != null)
            {
                float bob = movementBlend > 0.01f
                    ? Mathf.Abs(Mathf.Sin(phase * 2f)) * walkingBob * movementBlend
                    : breath * breathingBob;
                hips.localPosition = hipsPosition + Vector3.up * bob;
            }
        }

        private static Quaternion GetRotation(Transform bone)
        {
            return bone != null ? bone.localRotation : Quaternion.identity;
        }

        private static void ApplyRotation(Transform bone, Quaternion baseRotation, Vector3 offsetEuler)
        {
            if (bone != null)
                bone.localRotation = baseRotation * Quaternion.Euler(offsetEuler);
        }

        private void OnDisable()
        {
            RestoreBasePose();
        }

        private void RestoreBasePose()
        {
            if (!bonesCached)
                return;

            if (hips != null)
            {
                hips.localRotation = hipsRotation;
                hips.localPosition = hipsPosition;
            }
            if (spine != null) spine.localRotation = spineRotation;
            if (chest != null) chest.localRotation = chestRotation;
            if (head != null) head.localRotation = headRotation;
            if (leftUpperArm != null) leftUpperArm.localRotation = leftArmRotation;
            if (rightUpperArm != null) rightUpperArm.localRotation = rightArmRotation;
            if (leftUpperLeg != null) leftUpperLeg.localRotation = leftLegRotation;
            if (rightUpperLeg != null) rightUpperLeg.localRotation = rightLegRotation;
            if (leftLowerLeg != null) leftLowerLeg.localRotation = leftKneeRotation;
            if (rightLowerLeg != null) rightLowerLeg.localRotation = rightKneeRotation;
        }
    }
}