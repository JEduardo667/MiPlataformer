using UnityEngine;
using UnityEngine.Events;

namespace platform.Movement
{
    public class Mover : MonoBehaviour
    {
        [SerializeField] float maxSpeed = 8f;
        [SerializeField] float jumpForce = 12f;

        [Header("Ground Check")]
        [SerializeField] Vector2 groundBoxSize = new Vector2(0.8f, 0.2f);
        [SerializeField] float groundCastDistance = 0.5f;
        [SerializeField] LayerMask groundLayer;

        [Header("Advanced Jump Parameters")]
        [SerializeField] float fallGravityScale = 6f; // gravedad para dar peso
        [SerializeField] float lowJumpGravityScale = 5f;

        [Header("Wall Check")]
        [SerializeField] Vector2 wallBoxSize = new Vector2(0.2f, 0.8f);
        [SerializeField] float wallCastDistance = 0.5f;

        [Header("Wall Slide & Jump")]
        [SerializeField] float wallSlideSpeed = 2f; // velocidad al deslizarse
        [SerializeField] Vector2 wallJumpForce = new Vector2(10f, 12f); 
        [SerializeField] float wallJumpInputBlockTime = 0.15f; 

        [Header("Dash")]
        [SerializeField] float dashForce = 15f;
        [SerializeField] float dashDuration = 0.25f;
        [SerializeField, Range(0.5f, 1.2f)] float dashJumpSpeedMultiplier = 0.75f;

        [Header("Jump Parameters")]
        [SerializeField] float jumpCutMultiplier = 0.5f;

        [Header("Events")]
        public UnityEvent onJump;
        public UnityEvent onDash;

        [Header("Knockback")]
        [SerializeField] float knockbackForce = 6f;
        [SerializeField] float knockbackUpwardFactor = 0.35f;
        [SerializeField] float knockbackDuration = 0.25f;

        float currentDashTime = 0f;
        float currentWallJumpTime = 0f;
        float currentKnockbackTime = 0f;
        float currentInputX = 0f;
        float dashDirectionX = 1f;
        float defaultGravity;
        bool isJumpHeld;
        bool hasAirDashed;
        bool isDashJumping;
        Coroutine dashCoroutine;
        Rigidbody2D rigidbody;

        void Awake()
        {
            rigidbody = GetComponent<Rigidbody2D>();
            defaultGravity = rigidbody.gravityScale;
        }

        void Update()
        {
            UpdateGroundStateReset();
            ApplyJumpPhysics();
        }

        public void MoveTo(float directionX, float speedFraction)
        {
            currentInputX = directionX;

            if (currentKnockbackTime > 0f) return;

            UpdateFacingDirection(directionX);
            
            if (currentDashTime > 0 || currentWallJumpTime > 0) return;

            if (isDashJumping)
            {
                float dashJumpSpeed = GetDashJumpSpeed();
                if (Mathf.Abs(directionX) > 0.01f)
                {
                    dashDirectionX = Mathf.Sign(directionX);
                    rigidbody.linearVelocity = new Vector2(directionX * dashJumpSpeed, rigidbody.linearVelocity.y);
                }
                else
                {
                    rigidbody.linearVelocity = new Vector2(dashDirectionX * dashJumpSpeed, rigidbody.linearVelocity.y);
                }
                return;
            }

            float totSpeed = maxSpeed * Mathf.Clamp01(speedFraction);
            rigidbody.linearVelocity = new Vector2(directionX * totSpeed, rigidbody.linearVelocity.y);
        }

        private void UpdateFacingDirection(float directionX)
        {
            if (directionX > 0f)
            {
                transform.localScale = new Vector3(1f, 1f, 1f);
            }
            else if (directionX < 0f)
            {
                transform.localScale = new Vector3(-1f, 1f, 1f);
            }
        }

        public void CancelJump()
        {
            if (rigidbody.linearVelocity.y > 0)
            {
                rigidbody.linearVelocity = new Vector2(rigidbody.linearVelocity.x, rigidbody.linearVelocity.y * jumpCutMultiplier);
            }
        }

        public void Dash(float directionX)
        {

            if (currentDashTime > 0) return;

            if (!IsGrounded())
            {
                if (hasAirDashed) return;
                hasAirDashed = true;
            }

            dashDirectionX = Mathf.Sign(directionX != 0f ? directionX : transform.localScale.x);
            isDashJumping = false;

            onDash?.Invoke();
            dashCoroutine = StartCoroutine(DashRoutine(dashDirectionX));
        }

        private void StopDash()
        {
            if (dashCoroutine != null)
            {
                StopCoroutine(dashCoroutine);
                dashCoroutine = null;
            }

            currentDashTime = 0f;
            rigidbody.gravityScale = defaultGravity;
        }

        private float GetDashJumpSpeed()
        {
            return dashForce * dashJumpSpeedMultiplier;
        }

        private void UpdateGroundStateReset()
        {
            if (currentDashTime <= 0f && IsGrounded() && rigidbody.linearVelocity.y <= 0.01f)
            {
                hasAirDashed = false;
                isDashJumping = false;
            }
        }

        private System.Collections.IEnumerator DashRoutine(float directionX)
        {
            currentDashTime = dashDuration;
            
            rigidbody.gravityScale = 0f;

            while (currentDashTime > 0)
            {
                rigidbody.linearVelocity = new Vector2(directionX * dashForce, 0f);
                currentDashTime -= Time.deltaTime;
                
                yield return new WaitForFixedUpdate(); 
            }

            rigidbody.gravityScale = defaultGravity;
            currentDashTime = 0f;
            dashCoroutine = null;
        }

        public void Jump()
        {
            if (IsGrounded())
            {
                if (currentDashTime > 0f)
                {
                    StopDash();
                    isDashJumping = true;
                    rigidbody.linearVelocity = new Vector2(dashDirectionX * GetDashJumpSpeed(), jumpForce);
                }
                else
                {
                    isDashJumping = false;
                    rigidbody.linearVelocity = new Vector2(rigidbody.linearVelocity.x, jumpForce);
                }

                onJump?.Invoke();
            }
        }

        public void SetJumpHeld(bool isHeld)
        {
            isJumpHeld = isHeld;
        }

        private void ApplyJumpPhysics()
        {
            if (currentDashTime > 0f) return;

            if (currentKnockbackTime > 0f)
            {
                rigidbody.gravityScale = defaultGravity;
                return;
            }

            if (IsWallSliding())
            {
                isDashJumping = false;
  
                rigidbody.gravityScale = 0f; 
                rigidbody.linearVelocity = new Vector2(rigidbody.linearVelocity.x, -wallSlideSpeed);
            }

            else if (rigidbody.linearVelocity.y < 0)
            {
                rigidbody.gravityScale = fallGravityScale;
            }
            else if (rigidbody.linearVelocity.y > 0 && !isJumpHeld)
            {
                rigidbody.gravityScale = lowJumpGravityScale;
            }
            else
            {
                rigidbody.gravityScale = defaultGravity;
            }
        }

        public bool IsWallSliding()
        {
            bool isPressingTowardWall = currentInputX * Mathf.Sign(transform.localScale.x) > 0.01f;
            return !IsGrounded() && IsTouchingWall() && isPressingTowardWall && rigidbody.linearVelocity.y <= 0f;
        }

        public void ApplyKnockback(Vector2 damageSourcePosition)
        {
            StopDash();
            isDashJumping = false;
            currentWallJumpTime = 0f;

            float deltaX = transform.position.x - damageSourcePosition.x;
            float pushDirectionX = Mathf.Abs(deltaX) > 0.01f ? Mathf.Sign(deltaX) : -Mathf.Sign(transform.localScale.x);

            Vector2 knockbackDirection = new Vector2(pushDirectionX, knockbackUpwardFactor).normalized;
            rigidbody.linearVelocity = knockbackDirection * knockbackForce;

            StopCoroutine(nameof(KnockbackRoutine));
            StartCoroutine(nameof(KnockbackRoutine));
        }

        private System.Collections.IEnumerator KnockbackRoutine()
        {
            currentKnockbackTime = knockbackDuration;

            while (currentKnockbackTime > 0f)
            {
                currentKnockbackTime -= Time.deltaTime;
                yield return null;
            }

            currentKnockbackTime = 0f;
            rigidbody.linearVelocity = Vector2.zero;
        }

        public bool IsKnockedBack()
        {
            return currentKnockbackTime > 0f;
        }

        public float GetHorizontalSpeed()
        {
            return Mathf.Abs(rigidbody.linearVelocity.x);
        }

        public float GetVerticalVelocity()
        {
            return rigidbody.linearVelocity.y;
        }

        public void WallJump()
        {
            isDashJumping = false;

            float jumpDirection = -Mathf.Sign(transform.localScale.x);
            
            rigidbody.linearVelocity = new Vector2(rigidbody.linearVelocity.x, 0f);
            
            rigidbody.linearVelocity = new Vector2(jumpDirection * wallJumpForce.x, wallJumpForce.y);

            UpdateFacingDirection(jumpDirection);

            StartCoroutine(WallJumpRoutine());
            onJump?.Invoke();
        }

        private System.Collections.IEnumerator WallJumpRoutine()
        {
            currentWallJumpTime = wallJumpInputBlockTime;
            
            while (currentWallJumpTime > 0)
            {
                currentWallJumpTime -= Time.deltaTime;
                yield return null; 
            }
        }


        public bool IsTouchingWall()
        {
            Vector2 castDirection = new Vector2(transform.localScale.x, 0f);
            
            return Physics2D.BoxCast(
                transform.position,
                wallBoxSize,
                0f, 
                castDirection,
                wallCastDistance,
                groundLayer
            );
        }

        
        public bool IsGrounded()
        {
            return Physics2D.BoxCast(
                transform.position,
                groundBoxSize,
                0f,
                Vector2.down,
                groundCastDistance,
                groundLayer
            );
        }

        void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.darkOliveGreen;
            
            Vector3 groundBoxPosition = transform.position + Vector3.down * groundCastDistance;
            Gizmos.DrawWireCube(groundBoxPosition, groundBoxSize);

            Vector3 wallBoxPosition = transform.position + (Vector3.right * transform.localScale.x * wallCastDistance);
            Gizmos.DrawWireCube(wallBoxPosition, wallBoxSize);
        }
    }
}