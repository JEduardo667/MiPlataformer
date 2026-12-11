using System.Collections;
using UnityEngine;

namespace platform.Core
{
    [RequireComponent(typeof(SpriteRenderer))]
    [RequireComponent(typeof(Health))]
    public class DamageFlash : MonoBehaviour
    {
        [SerializeField] Material whiteFlashMaterial;
        [SerializeField] float initialFlashDuration = 0.12f;
        [SerializeField] bool blinkDuringInvulnerability = true;
        [SerializeField] float blinkInterval = 0.08f;

        SpriteRenderer spriteRenderer;
        Health health;
        Material originalMaterial;
        Coroutine flashCoroutine;

        void Awake()
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
            health = GetComponent<Health>();
            originalMaterial = spriteRenderer.sharedMaterial;
        }

        void OnEnable()
        {
            if (health != null)
            {
                health.onDamageTaken.AddListener(TriggerFlash);
            }
        }

        void OnDisable()
        {
            if (health != null)
            {
                health.onDamageTaken.RemoveListener(TriggerFlash);
            }

            RestoreMaterial();
        }

        void TriggerFlash()
        {
            if (whiteFlashMaterial == null) return;

            if (flashCoroutine != null)
            {
                StopCoroutine(flashCoroutine);
            }

            flashCoroutine = StartCoroutine(FlashRoutine());
        }

        IEnumerator FlashRoutine()
        {
            spriteRenderer.material = whiteFlashMaterial;
            yield return new WaitForSeconds(initialFlashDuration);

            if (blinkDuringInvulnerability)
            {
                bool useWhite = false;
                while (health != null && health.IsInvulnerable() && !health.IsDead())
                {
                    spriteRenderer.material = useWhite ? whiteFlashMaterial : originalMaterial;
                    useWhite = !useWhite;
                    yield return new WaitForSeconds(blinkInterval);
                }
            }

            RestoreMaterial();
            flashCoroutine = null;
        }

        void RestoreMaterial()
        {
            if (spriteRenderer != null && originalMaterial != null)
            {
                spriteRenderer.material = originalMaterial;
            }
        }
    }
}
