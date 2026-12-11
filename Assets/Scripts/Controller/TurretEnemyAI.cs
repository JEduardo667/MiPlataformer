using System.Collections;
using UnityEngine;
using platform.Combat;
using platform.Core;

namespace platform.Controller
{
    [RequireComponent(typeof(GunBuster))]
    public class TurretEnemyAI : MonoBehaviour
    {
        [Header("Detection")]
        [SerializeField] float detectionRange = 10f;

        [Header("Burst Fire")]
        [SerializeField] int shotsPerBurst = 2;
        [SerializeField] float burstCooldown = 1.6f;

        [Header("Death")]
        [SerializeField] float deathAnimationDuration = 0.55f;

        Transform player;
        Health health;
        GunBuster gunBuster;
        Animator animator;
        Rigidbody2D rigidBody;
        Collider2D collider;

        int shotsFiredInBurst;
        float burstTimer;
        bool isDying;

        void Awake()
        {
            GameObject playerObj = GameObject.FindWithTag("Player");
            if (playerObj != null)
            {
                player = playerObj.transform;
            }

            health = GetComponent<Health>();
            gunBuster = GetComponent<GunBuster>();
            animator = GetComponent<Animator>();
            rigidBody = GetComponent<Rigidbody2D>();
            collider = GetComponent<Collider2D>();
        }

        void OnEnable()
        {
            if (health != null)
            {
                health.onDamageTaken.AddListener(HandleDamageTaken);
                health.onDie.AddListener(HandleDie);
            }
        }

        void OnDisable()
        {
            if (health != null)
            {
                health.onDamageTaken.RemoveListener(HandleDamageTaken);
                health.onDie.RemoveListener(HandleDie);
            }
        }

        void Update()
        {
            if (isDying || (health != null && health.IsDead()))
            {
                return;
            }

            if (burstTimer > 0f)
            {
                burstTimer -= Time.deltaTime;
            }

            if (player == null) return;

            float distanceToPlayer = Vector2.Distance(transform.position, player.position);
            if (distanceToPlayer <= detectionRange)
            {
                float directionX = Mathf.Sign(player.position.x - transform.position.x);
                UpdateFacing(directionX);

                if (burstTimer <= 0f && gunBuster.Shoot(directionX))
                {
                    if (animator != null)
                    {
                        animator.SetTrigger("Attack");
                    }

                    shotsFiredInBurst++;
                    if (shotsFiredInBurst >= shotsPerBurst)
                    {
                        shotsFiredInBurst = 0;
                        burstTimer = burstCooldown;
                    }
                }
            }
        }

        void HandleDamageTaken()
        {
            if (isDying || (health != null && health.IsDead())) return;

            if (animator != null)
            {
                animator.SetTrigger("Hurt");
            }
        }

        void HandleDie()
        {
            if (isDying) return;
            isDying = true;

            if (rigidBody != null)
            {
                rigidBody.linearVelocity = Vector2.zero;
                rigidBody.simulated = false;
            }

            if (collider != null)
            {
                collider.enabled = false;
            }

            if (animator != null)
            {
                animator.ResetTrigger("Attack");
                animator.ResetTrigger("Hurt");
                animator.Play("Death", 0, 0f);
                StartCoroutine(DisableAfterDeathRoutine());
            }
            else
            {
                gameObject.SetActive(false);
            }
        }

        IEnumerator DisableAfterDeathRoutine()
        {
            yield return new WaitForSeconds(deathAnimationDuration);
            gameObject.SetActive(false);
        }

        void UpdateFacing(float directionX)
        {
            if (Mathf.Abs(directionX) > 0.01f)
            {
                transform.localScale = new Vector3(
                    Mathf.Sign(directionX) * Mathf.Abs(transform.localScale.x),
                    transform.localScale.y,
                    transform.localScale.z
                );
            }
        }

        void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(transform.position, detectionRange);
        }
    }
}
