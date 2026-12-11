using UnityEngine;
using platform.Core;

namespace platform.Controller
{
    public class AIController : MonoBehaviour
    {
        [Header("Chase")]
        [SerializeField] float moveSpeed = 6.5f;
        [SerializeField] float chaseRange = 8f;

        [Header("Tilt")]
        [SerializeField] float chaseTiltAngle = 18f;
        [SerializeField] float tiltSpeed = 10f;

        Transform player;
        Rigidbody2D rb;
        Health health;
        SpriteRenderer spriteRenderer;

        void Awake()
        {
            GameObject playerObj = GameObject.FindWithTag("Player");
            if (playerObj != null)
            {
                player = playerObj.transform;
            }

            rb = GetComponent<Rigidbody2D>();
            health = GetComponent<Health>();
            spriteRenderer = GetComponent<SpriteRenderer>();
        }

        void Update()
        {
            if (health != null && health.IsDead())
            {
                DieBehavior();
                return;
            }

            if (player == null) return;

            float distanceToPlayer = Vector2.Distance(transform.position, player.position);

            if (distanceToPlayer <= chaseRange)
            {
                ChasePlayer();
            }
            else
            {
                Idle();
            }
        }

        void ChasePlayer()
        {
            float directionX = Mathf.Sign(player.position.x - transform.position.x);

            rb.linearVelocity = new Vector2(directionX * moveSpeed, rb.linearVelocity.y);
            UpdateFacing(directionX);
            UpdateTilt(-directionX * chaseTiltAngle);
        }

        void Idle()
        {
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
            UpdateTilt(0f);
        }

        void UpdateFacing(float directionX)
        {
            if (spriteRenderer == null) return;

            if (directionX < 0f)
            {
                spriteRenderer.flipX = false;
            }
            else if (directionX > 0f)
            {
                spriteRenderer.flipX = true;
            }
        }

        void UpdateTilt(float targetAngle)
        {
            Quaternion targetRotation = Quaternion.Euler(0f, 0f, targetAngle);
            transform.rotation = Quaternion.Lerp(transform.rotation, targetRotation, tiltSpeed * Time.deltaTime);
        }

        void DieBehavior()
        {
            rb.linearVelocity = Vector2.zero;
            gameObject.SetActive(false);
        }

        void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.deepSkyBlue;
            Gizmos.DrawWireSphere(transform.position, chaseRange);
        }
    }
}
