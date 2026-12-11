using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using platform.Controller;
using platform.Movement;
using platform.UI;

namespace platform.Core
{
    public class LevelIntroSequence : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] Player player;
        [SerializeField] ReadyBannerUI readyBanner;
        [SerializeField] CameraFollow cameraFollow;

        [Header("Parabolic Entrance")]
        [SerializeField] Vector2 startOffset = new Vector2(-10f, 2.5f);
        [SerializeField] float arcHeight = 3f;
        [SerializeField] float jumpDuration = 0.85f;
        [SerializeField] float delayBeforeJump = 0.2f;
        [SerializeField] float delayBeforeReady = 0.15f;

        [Header("Events")]
        [SerializeField] UnityEvent onIntroStarted;
        [SerializeField] UnityEvent onIntroCompleted;

        void Start()
        {
            if (player == null)
            {
                GameObject playerObj = GameObject.FindWithTag("Player");
                if (playerObj != null)
                {
                    player = playerObj.GetComponent<Player>();
                }
            }

            if (cameraFollow == null && Camera.main != null)
            {
                cameraFollow = Camera.main.GetComponent<CameraFollow>();
            }

            if (player != null)
            {
                StartCoroutine(IntroRoutine());
            }
        }

        IEnumerator IntroRoutine()
        {
            onIntroStarted?.Invoke();

            Transform playerTransform = player.transform;
            Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
            Animator animator = player.GetComponent<Animator>();
            Mover mover = player.GetComponent<Mover>();

            Vector2 landingPosition = playerTransform.position;
            Vector2 startPosition = landingPosition + startOffset;

            player.SetInputLocked(true);

            if (cameraFollow != null)
            {
                cameraFollow.SnapToTarget();
                cameraFollow.enabled = false;
            }

            if (rb != null)
            {
                rb.linearVelocity = Vector2.zero;
                rb.simulated = false;
            }

            playerTransform.position = startPosition;
            float facingDir = Mathf.Abs(landingPosition.x - startPosition.x) > 0.01f
                ? Mathf.Sign(landingPosition.x - startPosition.x)
                : 1f;
            playerTransform.localScale = new Vector3(
                facingDir * Mathf.Abs(playerTransform.localScale.x),
                playerTransform.localScale.y,
                playerTransform.localScale.z
            );

            if (animator != null)
            {
                animator.SetBool("IsGrounded", false);
                animator.SetBool("IsMoving", false);
                animator.SetBool("IsWallSliding", false);
                animator.SetBool("IsShooting", false);
                animator.SetBool("IsHurt", false);
                animator.SetFloat("VelocityY", 5f);
            }

            yield return new WaitForSeconds(delayBeforeJump);

            if (mover != null)
            {
                mover.onJump?.Invoke();
            }

            float elapsed = 0f;
            while (elapsed < jumpDuration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / jumpDuration);

                Vector2 linearPos = Vector2.Lerp(startPosition, landingPosition, t);
                float parabolaY = 4f * arcHeight * t * (1f - t);
                playerTransform.position = new Vector2(linearPos.x, linearPos.y + parabolaY);

                if (animator != null)
                {
                    float verticalTrend = (landingPosition.y - startPosition.y) + 4f * arcHeight * (1f - 2f * t);
                    animator.SetFloat("VelocityY", verticalTrend);
                }

                yield return null;
            }

            playerTransform.position = landingPosition;

            if (rb != null)
            {
                rb.simulated = true;
                rb.linearVelocity = Vector2.zero;
            }

            if (animator != null)
            {
                animator.SetBool("IsGrounded", true);
                animator.SetBool("IsMoving", false);
                animator.SetFloat("VelocityY", 0f);
            }

            yield return new WaitForSeconds(delayBeforeReady);

            if (readyBanner != null)
            {
                yield return readyBanner.PlayReadyRoutine();
            }

            if (cameraFollow != null)
            {
                cameraFollow.enabled = true;
            }

            player.SetInputLocked(false);
            onIntroCompleted?.Invoke();
        }
    }
}
