using UnityEngine;
using VeritasMortis.Core.Input;
using VeritasMortis.Persistence;

namespace VeritasMortis.Investigation.Interaction
{
    /// <summary>
    /// Grounded first-person investigative exploration controller for Veritas Mortis interior environments.
    /// Uses CharacterController collision (zero wall/furniture clipping), smoothed mouse look with
    /// pitch clamping, configurable sensitivity/Invert-Y via VeritasInputService, and Reduced-Motion compliance.
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    public sealed class ExplorationPlayerController : MonoBehaviour
    {
        [Header("Movement & Camera")]
        [SerializeField] private Transform cameraPivot;
        [SerializeField] private float walkSpeed = 2.25f;
        [SerializeField] private float gravity = -18.0f;
        [SerializeField] private float minPitch = -68f;
        [SerializeField] private float maxPitch = 72f;
        [SerializeField] private float lookSmoothing = 18f;
        [SerializeField] private float eyeHeight = 1.66f;
        [SerializeField] private float stepSwayAmplitude = 0.012f;

        private CharacterController controller;
        private float yaw;
        private float pitch;
        private float targetYaw;
        private float targetPitch;
        private float verticalVelocity;
        private float stepPhase;
        private bool reducedMotion;

        public Transform CameraPivot => cameraPivot;
        public float WalkSpeed => walkSpeed;

        /// <summary>Synchronizes internal yaw/pitch state and teleports the player rig cleanly.</summary>
        public void SetPoseImmediate(Vector3 worldPosition, float yawDegrees, float pitchDegrees)
        {
            if (controller == null) controller = GetComponent<CharacterController>();
            if (controller != null) controller.enabled = false;

            transform.position = worldPosition;
            yaw = targetYaw = yawDegrees;
            pitch = targetPitch = Mathf.Clamp(pitchDegrees, minPitch, maxPitch);
            verticalVelocity = 0f;
            stepPhase = 0f;

            transform.rotation = Quaternion.Euler(0f, yaw, 0f);
            if (cameraPivot != null)
            {
                cameraPivot.localPosition = new Vector3(0f, eyeHeight, 0f);
                cameraPivot.localRotation = Quaternion.Euler(pitch, 0f, 0f);
            }

            if (controller != null) controller.enabled = true;
        }

        private void Awake()
        {
            controller = GetComponent<CharacterController>();
            controller.height = 1.80f;
            controller.radius = 0.28f;
            controller.center = new Vector3(0f, 0.90f, 0f);
            controller.stepOffset = 0.25f;
            controller.skinWidth = 0.04f;

            yaw = targetYaw = transform.eulerAngles.y;
            if (cameraPivot != null)
            {
                pitch = targetPitch = NormalizeSignedAngle(cameraPivot.localEulerAngles.x);
            }

            reducedMotion = UserSettingsService.Load().reducedMotion;
        }

        private void Update()
        {
            if (!Application.isPlaying)
            {
                return;
            }

            var input = VeritasInputService.Instance;
            if (input.CurrentContext != InputContext.Gameplay)
            {
                return;
            }

            float dt = Mathf.Min(Time.deltaTime, 0.05f);

            // Look rotation
            Vector2 look = input.GetLookDelta();
            targetYaw += look.x;
            targetPitch = Mathf.Clamp(targetPitch - look.y, minPitch, maxPitch);

            float smoothT = reducedMotion ? 1f : (1f - Mathf.Exp(-lookSmoothing * dt));
            yaw = Mathf.LerpAngle(yaw, targetYaw, smoothT);
            pitch = Mathf.Lerp(pitch, targetPitch, smoothT);

            transform.rotation = Quaternion.Euler(0f, yaw, 0f);

            // Grounded CharacterController movement (prevents wall/furniture clipping)
            Vector2 move = input.GetMovementInput();
            Vector3 horizontal = (transform.forward * move.y + transform.right * move.x) * walkSpeed;

            if (controller.isGrounded && verticalVelocity < 0f)
            {
                verticalVelocity = -2f;
            }
            verticalVelocity += gravity * dt;

            Vector3 velocity = horizontal + Vector3.up * verticalVelocity;
            controller.Move(velocity * dt);

            if (cameraPivot != null)
            {
                float bob = 0f;
                if (!reducedMotion && move.sqrMagnitude > 0.01f && controller.isGrounded)
                {
                    stepPhase += dt * 7.2f;
                    bob = Mathf.Sin(stepPhase) * stepSwayAmplitude;
                }
                else
                {
                    stepPhase = 0f;
                }

                cameraPivot.localPosition = new Vector3(0f, eyeHeight + bob, 0f);
                cameraPivot.localRotation = Quaternion.Euler(pitch, 0f, 0f);
            }
        }

        private static float NormalizeSignedAngle(float angle)
        {
            angle %= 360f;
            if (angle > 180f) angle -= 360f;
            if (angle < -180f) angle += 360f;
            return angle;
        }
    }
}
