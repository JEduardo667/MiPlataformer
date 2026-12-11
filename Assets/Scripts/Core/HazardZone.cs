using UnityEngine;

namespace platform.Core
{
    public class HazardZone : MonoBehaviour
    {
        [SerializeField] float damage = 9999f;
        [SerializeField] string targetTag = "Player";

        void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag(targetTag) && other.TryGetComponent(out Health health))
            {
                health.TakeDamage(damage);
            }
        }
    }
}
