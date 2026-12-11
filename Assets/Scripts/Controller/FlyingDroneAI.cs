using UnityEngine;
using platform.Core;

namespace platform.Controller
{
    public class FlyingDroneAI : MonoBehaviour
    {
        enum DroneState
        {
            Idle,
            Swooping,
            HitRecoil,
            Paused,
            Escaping
        }

        [Header("Detection")]
        [SerializeField] float detectionRange = 9f;

        [Header("Attack Behavior")]
        [SerializeField] float swoopSpeed = 10f;
        [SerializeField] float initialStopDistance = 2.2f; 
        [SerializeField] float secondStopDistance = 0f; 
        [SerializeField] float arriveThreshold = 0.2f;
        [SerializeField] float pauseDuration = 0.8f;
        [SerializeField] float maxSwoopDuration = 1.5f;
        [SerializeField] int maxAttacks = 2;

        [Header("Hit Recoil & Escape")]
        [SerializeField] float hitRecoilHeight = 2f; 
        [SerializeField] float hitRecoilSpeed = 6f;
        [SerializeField] float escapeSpeed = 12f; 
        [SerializeField] float escapeViewportMargin = 0.15f;

        Transform player;
        Rigidbody2D rb;
        Health health;
        Camera mainCamera;

        DroneState currentState = DroneState.Idle;
        Vector2 targetPosition;
        float stateTimer;
        int attackCount;

        void Awake()
        {
            GameObject playerObj = GameObject.FindWithTag("Player");
            if (playerObj != null)
            {
                player = playerObj.transform;
            }

            rb = GetComponent<Rigidbody2D>();
            health = GetComponent<Health>();
            mainCamera = Camera.main;
        }

        void Update()
        {
            if (health != null && health.IsDead())
            {
                DieBehavior();
                return;
            }

            if (currentState == DroneState.Escaping)
            {
                HandleEscaping();
                return;
            }

            if (player == null) return;

            switch (currentState)
            {
                case DroneState.Idle:
                    HandleIdle();
                    break;
                case DroneState.Swooping:
                    HandleSwooping();
                    break;
                case DroneState.HitRecoil:
                    HandleHitRecoil();
                    break;
                case DroneState.Paused:
                    HandlePaused();
                    break;
            }
        }

        void HandleIdle()
        {
            rb.linearVelocity = Vector2.zero;

            float distanceToPlayer = Vector2.Distance(transform.position, player.position);
            if (distanceToPlayer <= detectionRange)
            {
                StartSwoop();
            }
        }

        void HandleSwooping()
        {
            stateTimer += Time.deltaTime;

            Vector2 toTarget = targetPosition - (Vector2)transform.position;
            if (toTarget.magnitude <= arriveThreshold || stateTimer >= maxSwoopDuration)
            {
                EnterPause();
                return;
            }

            rb.linearVelocity = toTarget.normalized * swoopSpeed;
            UpdateFacing(toTarget.x);
        }

        void HandleHitRecoil()
        {
            stateTimer += Time.deltaTime;

            Vector2 toTarget = targetPosition - (Vector2)transform.position;
            if (toTarget.magnitude <= arriveThreshold || stateTimer >= 0.6f)
            {
                EnterPause();
                return;
            }

            rb.linearVelocity = toTarget.normalized * hitRecoilSpeed;
        }

        void HandlePaused()
        {
            rb.linearVelocity = Vector2.zero;
            stateTimer += Time.deltaTime;

            if (stateTimer >= pauseDuration)
            {
                if (attackCount >= maxAttacks)
                {
                    EnterEscaping();
                }
                else
                {
                    StartSwoop();
                }
            }
        }

        void HandleEscaping()
        {
            stateTimer += Time.deltaTime;
            rb.linearVelocity = Vector2.up * escapeSpeed;

            if (IsAboveCameraView() || stateTimer >= 3f)
            {
                gameObject.SetActive(false);
            }
        }

        void StartSwoop()
        {
            attackCount++;

            Vector2 currentPos = transform.position;
            Vector2 playerPos = player.position;
            Vector2 directionToPlayer = (playerPos - currentPos).normalized;

            float stopDistance = attackCount == 1 ? initialStopDistance : secondStopDistance;

            if (stopDistance > 0f && Vector2.Distance(currentPos, playerPos) > stopDistance)
            {
                targetPosition = playerPos - directionToPlayer * stopDistance;
            }
            else
            {
                targetPosition = playerPos;
            }

            currentState = DroneState.Swooping;
            stateTimer = 0f;
            UpdateFacing(directionToPlayer.x);
        }

        void EnterHitRecoil()
        {
            targetPosition = (Vector2)transform.position + Vector2.up * hitRecoilHeight;
            currentState = DroneState.HitRecoil;
            stateTimer = 0f;
        }

        void EnterPause()
        {
            rb.linearVelocity = Vector2.zero;
            currentState = DroneState.Paused;
            stateTimer = 0f;
        }

        void EnterEscaping()
        {
            currentState = DroneState.Escaping;
            stateTimer = 0f;
        }

        bool IsAboveCameraView()
        {
            if (mainCamera == null)
            {
                mainCamera = Camera.main;
                if (mainCamera == null) return false;
            }

            Vector3 viewportPos = mainCamera.WorldToViewportPoint(transform.position);
            return viewportPos.y > 1f + escapeViewportMargin;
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

        void DieBehavior()
        {
            rb.linearVelocity = Vector2.zero;
            gameObject.SetActive(false);
        }

        void OnCollisionEnter2D(Collision2D collision)
        {
            if (currentState == DroneState.Swooping && collision.gameObject.CompareTag("Player"))
            {
                EnterHitRecoil();
            }
        }

        void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.deepSkyBlue;
            Gizmos.DrawWireSphere(transform.position, detectionRange);

            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, initialStopDistance);
        }
    }
}
