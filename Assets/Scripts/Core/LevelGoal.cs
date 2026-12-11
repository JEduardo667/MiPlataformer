using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using platform.Controller;
using platform.Movement;

namespace platform.Core
{
    public class LevelGoal : MonoBehaviour
    {
        [Header("Trigger")]
        [SerializeField] string targetTag = "Player";

        [Header("Victory Sequence")]
        [SerializeField] float delayBeforeVictoryJump = 1f;
        [SerializeField] float groundSettleDelay = 0.50f;
        [SerializeField] float verticalJumpHeight = 2.6f;
        [SerializeField] float verticalJumpDuration = 0.55f;
        [SerializeField] float delayBeforeExitJump = 0.15f;

        [Header("Parabolic Exit")]
        [SerializeField] Vector2 exitJumpOffset = new Vector2(14f, 4f);
        [SerializeField] float exitArcHeight = 4.5f;
        [SerializeField] float exitJumpDuration = 1.0f;

        [Header("Events")]
        public UnityEvent onLevelCompleted;

        bool completed;

        void OnTriggerEnter2D(Collider2D other)
        {
            if (completed) return;

            if (other.CompareTag(targetTag))
            {
                completed = true;
                StartCoroutine(VictorySequenceRoutine(other.gameObject));
            }
        }

        IEnumerator VictorySequenceRoutine(GameObject playerObj)
        {

            if (TryGetComponent(out SpriteRenderer goalSprite))
            {
                goalSprite.enabled = false;
            }

            if (TryGetComponent(out Collider2D goalCol))
            {
                goalCol.enabled = false;
            }

            Player player = playerObj.GetComponent<Player>();
            Mover mover = playerObj.GetComponent<Mover>();
            Rigidbody2D rb = playerObj.GetComponent<Rigidbody2D>();
            Animator animator = playerObj.GetComponent<Animator>();
            SpriteRenderer playerSr = playerObj.GetComponent<SpriteRenderer>();
            Transform playerTransform = playerObj.transform;


            if (player != null)
            {
                player.SetInputLocked(true);
            }

            CameraFollow cameraFollow = Camera.main != null ? Camera.main.GetComponent<CameraFollow>() : null;
            if (cameraFollow != null)
            {
                cameraFollow.enabled = false;
            }

            if (rb != null)
            {
                rb.linearVelocity = new Vector2(0f, Mathf.Min(rb.linearVelocity.y, 0f));
            }

            playerTransform.localScale = new Vector3(
                Mathf.Abs(playerTransform.localScale.x),
                playerTransform.localScale.y,
                playerTransform.localScale.z
            );

            if (playerSr != null)
            {
                playerSr.flipX = false;
            }

            if (mover != null && rb != null)
            {
                float fallTimeout = 2f;
                while (!mover.IsGrounded() && fallTimeout > 0f)
                {
                    rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
                    if (animator != null)
                    {
                        animator.SetBool("IsGrounded", false);
                        animator.SetBool("IsMoving", false);
                        animator.SetBool("IsWallSliding", false);
                        animator.SetBool("IsShooting", false);
                        animator.SetBool("IsHurt", false);
                        animator.SetFloat("VelocityY", rb.linearVelocity.y);
                    }
                    fallTimeout -= Time.deltaTime;
                    yield return null;
                }
            }

            if (rb != null)
            {
                float settleTimer = groundSettleDelay;
                while (settleTimer > 0f)
                {
                    rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
                    settleTimer -= Time.deltaTime;
                    yield return null;
                }

                rb.linearVelocity = Vector2.zero;
                rb.simulated = false;
            }

            if (animator != null)
            {
                animator.SetBool("IsGrounded", true);
                animator.SetBool("IsMoving", false);
                animator.SetBool("IsWallSliding", false);
                animator.SetBool("IsShooting", false);
                animator.SetBool("IsHurt", false);
                animator.SetFloat("VelocityY", 0f);
            }

            yield return new WaitForSeconds(delayBeforeVictoryJump);

            Vector2 groundPos = playerTransform.position;

            if (mover != null)
            {
                mover.onJump?.Invoke();
            }

            yield return PerformParabolicJump(playerTransform, animator, groundPos, groundPos, verticalJumpHeight, verticalJumpDuration);

            playerTransform.position = groundPos;
            if (animator != null)
            {
                animator.SetBool("IsGrounded", true);
                animator.SetFloat("VelocityY", 0f);
            }

            yield return new WaitForSeconds(delayBeforeExitJump);

            if (playerSr != null)
            {
                playerSr.sortingOrder = 10;
            }

            if (mover != null)
            {
                mover.onJump?.Invoke();
            }

            Vector2 exitTargetPos = groundPos + exitJumpOffset;
            yield return PerformParabolicJump(playerTransform, animator, groundPos, exitTargetPos, exitArcHeight, exitJumpDuration);

            onLevelCompleted?.Invoke();
        }

        IEnumerator PerformParabolicJump(
            Transform target,
            Animator animator,
            Vector2 startPos,
            Vector2 endPos,
            float arcHeight,
            float duration)
        {
            if (animator != null)
            {
                animator.SetBool("IsGrounded", false);
                animator.SetBool("IsMoving", false);
                animator.SetFloat("VelocityY", 5f);
            }

            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / duration);

                Vector2 linearPos = Vector2.Lerp(startPos, endPos, t);
                float parabolaY = 4f * arcHeight * t * (1f - t);
                target.position = new Vector2(linearPos.x, linearPos.y + parabolaY);

                if (animator != null)
                {
                    float verticalTrend = (endPos.y - startPos.y) + 4f * arcHeight * (1f - 2f * t);
                    animator.SetFloat("VelocityY", verticalTrend);
                }

                yield return null;
            }

            target.position = endPos;
        }
    }
}
