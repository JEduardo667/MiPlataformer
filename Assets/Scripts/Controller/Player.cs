using platform.Movement;
using platform.Combat;
using platform.Core;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
namespace platform.Controller
{
    public class Player : MonoBehaviour
    {
        [SerializeField, Range(0, 1)] float walkSpeedFract = 0.5f;
        //[SerializeField, Range(0, 1)] float sprintSpeedFract = 1f;
        [SerializeField] float shootPoseDuration = 0.35f;
        [SerializeField] ParticleSystem wallSlideParticles;
        [SerializeField] UnityEvent onPause;

        PlayerInput playerInput;
        Mover mover;
        GunBuster gunBuster;
        Health health;
        Animator animator;
        SpriteRenderer spriteRenderer;

        float shootPoseTimer;
        bool inputLocked;

        public void SetInputLocked(bool locked)
        {
            inputLocked = locked;
        }

        private void Awake()
        {
            playerInput = GetComponent<PlayerInput>();
            mover = GetComponent<Mover>();
            gunBuster = GetComponent<GunBuster>();
            health = GetComponent<Health>();
            animator = GetComponent<Animator>();
            spriteRenderer = GetComponent<SpriteRenderer>();
        }

        private void OnEnable()
        {
            if (health != null)
            {
                health.OnDamageSourceReceived += HandleDamageReceived;
            }
        }

        private void OnDisable()
        {
            if (health != null)
            {
                health.OnDamageSourceReceived -= HandleDamageReceived;
            }
        }

        void Update()
        {
            if (health != null && health.IsDead())
            {
                return;
            }

            if (inputLocked)
            {
                return;
            }

            HandlePause();

            if (Time.timeScale == 0f) 
            {
                return; 
            }

            if (!mover.IsKnockedBack())
            {
                HandleMovement();
                HandleDash();
                HandleJump();
                HandleFire();
            }

            UpdateAnimations();

            //FUTURO SPRINT

            //InputAction fireAction = playerInput.actions["Fire"];
            //if (fireAction.WasPerformedThisFrame())
            //{
            //    print("FIRE!!!!");
            //}

            //Movimiento

        }

        private void HandleMovement()
        {
            Vector2 inputValue = playerInput.actions["Locomotion"].ReadValue<Vector2>();
            //InputAction sprintAction = playerInput.actions["Sprint"];

            mover.MoveTo(inputValue.x, walkSpeedFract);
            /*
            if (sprintAction.IsPressed())
            {
                mover.MoveTo(inputValue.x, sprintSpeedFract);
            }
            else
            {
                mover.MoveTo(inputValue.x, walkSpeedFract);
            }
            */
        }

        private void HandleJump()
        {
            InputAction jumpAction = playerInput.actions["Jump"];

            if (jumpAction.WasPressedThisFrame())
            {
                if (mover.IsGrounded())
                {
                    mover.Jump();
                }
                else if (mover.IsTouchingWall())
                {
                    mover.WallJump();
                }
            }
            else if (jumpAction.WasReleasedThisFrame())
            {
                mover.CancelJump();
            }
            
            mover.SetJumpHeld(jumpAction.IsPressed());
        }

        void HandleDash()
        {
            InputAction dashAction = playerInput.actions["Dash"];

            if (dashAction.WasPressedThisFrame())
            {
                Vector2 inputValue = playerInput.actions["Locomotion"].ReadValue<Vector2>();

                float directionX = inputValue.x != 0 ? Mathf.Sign(inputValue.x) : transform.localScale.x;
                mover.Dash(directionX);
            }

        }
        void HandleFire()
        {
            InputAction fireAction = playerInput.actions["Fire"];
            if (fireAction.WasPerformedThisFrame())
            {
                float shootDirection = mover.IsWallSliding() ? -transform.localScale.x : transform.localScale.x;
                if (gunBuster.Shoot(shootDirection))
                {
                    shootPoseTimer = shootPoseDuration;
                }
            }
        }

        void HandleDamageReceived(Vector2 damageSourcePosition)
        {
            mover.ApplyKnockback(damageSourcePosition);
        }

        void UpdateAnimations()
        {
            if (shootPoseTimer > 0f)
            {
                shootPoseTimer -= Time.deltaTime;
            }

            bool isGrounded = mover.IsGrounded();
            bool isWallSliding = mover.IsWallSliding();
            bool isMoving = mover.GetHorizontalSpeed() > 0.1f;
            bool isHurt = mover.IsKnockedBack();

            if (spriteRenderer != null)
            {
                spriteRenderer.flipX = isWallSliding && !isHurt;
            }

            UpdateWallSlideParticles(isWallSliding && !isHurt);

            if (animator != null)
            {
                animator.SetBool("IsShooting", shootPoseTimer > 0f);
                animator.SetBool("IsMoving", isMoving);
                animator.SetBool("IsGrounded", isGrounded);
                animator.SetBool("IsWallSliding", isWallSliding);
                animator.SetBool("IsHurt", isHurt);
                animator.SetFloat("VelocityY", mover.GetVerticalVelocity());
            }
        }

        void UpdateWallSlideParticles(bool shouldEmit)
        {
            if (wallSlideParticles == null) return;

            if (shouldEmit && !wallSlideParticles.isPlaying)
            {
                wallSlideParticles.Play();
            }
            else if (!shouldEmit && wallSlideParticles.isPlaying)
            {
                wallSlideParticles.Stop();
            }
        }

        void HandlePause()
        {
            InputAction pauseAction = playerInput.actions["Pause"];
            if (pauseAction.WasPressedThisFrame())
            {
                onPause?.Invoke();
            }
        }
    }
}
