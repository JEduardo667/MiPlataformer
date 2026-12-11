using UnityEngine;
using platform.Core;

namespace platform.Combat
{
    public class LemonProjectile : MonoBehaviour
    {
        [SerializeField] float speedLemon = 15f;
        [SerializeField] float damageLemon = 10f;
        [SerializeField] float maxLifetime = 1.5f;
        [SerializeField] float viewportMargin = 0.05f;
        [SerializeField] string targetTag = "Enemy";
        [SerializeField] string wallLayerName = "Ground";

        [Header("Hit Visual")]
        [SerializeField] Sprite hitSprite;
        [SerializeField] float hitEffectDuration = 0.12f;

        Rigidbody2D rb;
        SpriteRenderer spriteRenderer;
        Collider2D collider;
        Camera mainCamera;
        Sprite defaultSprite;

        float timeAlive;
        float hitTimer;
        bool isShowingHit;

        void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            spriteRenderer = GetComponent<SpriteRenderer>();
            collider = GetComponent<Collider2D>();
            mainCamera = Camera.main;

            if (spriteRenderer != null)
            {
                defaultSprite = spriteRenderer.sprite;
            }
        }

        void OnEnable()
        {
            timeAlive = 0f;
            hitTimer = 0f;
            isShowingHit = false;

            if (spriteRenderer != null && defaultSprite != null)
            {
                spriteRenderer.sprite = defaultSprite;
            }

            if (collider != null)
            {
                collider.enabled = true;
            }
        }

        void Update()
        {
            if (isShowingHit)
            {
                hitTimer += Time.deltaTime;
                if (hitTimer >= hitEffectDuration)
                {
                    gameObject.SetActive(false);
                }
                return;
            }

            timeAlive += Time.deltaTime;
            if (timeAlive >= maxLifetime || IsOutOfCameraView())
            {
                gameObject.SetActive(false);
            }
        }

        public void Fire(float directionX)
        {
            float sign = Mathf.Sign(directionX);
            transform.localScale = new Vector3(
                sign * Mathf.Abs(transform.localScale.x),
                transform.localScale.y,
                transform.localScale.z
            );

            rb.linearVelocity = new Vector2(sign * speedLemon, 0f);
        }

        bool IsOutOfCameraView()
        {
            if (mainCamera == null)
            {
                mainCamera = Camera.main;
                if (mainCamera == null) return false;
            }

            Vector3 viewportPos = mainCamera.WorldToViewportPoint(transform.position);
            return viewportPos.x < -viewportMargin || viewportPos.x > 1f + viewportMargin
                || viewportPos.y < -viewportMargin || viewportPos.y > 1f + viewportMargin;
        }

        void OnTriggerEnter2D(Collider2D other)
        {
            if (isShowingHit) return;

            if (other.CompareTag(targetTag))
            {
                if (other.TryGetComponent(out Health health))
                {
                    health.TakeDamage(damageLemon, transform.position);
                    TriggerHitAndDeactivate();
                }
            }
            else if (other.gameObject.layer == LayerMask.NameToLayer(wallLayerName))
            {
                gameObject.SetActive(false);
            }
        }

        void TriggerHitAndDeactivate()
        {
            if (hitSprite != null && spriteRenderer != null)
            {
                isShowingHit = true;
                hitTimer = 0f;
                rb.linearVelocity = Vector2.zero;
                spriteRenderer.sprite = hitSprite;

                if (collider != null)
                {
                    collider.enabled = false;
                }
            }
            else
            {
                gameObject.SetActive(false);
            }
        }
    }
}
