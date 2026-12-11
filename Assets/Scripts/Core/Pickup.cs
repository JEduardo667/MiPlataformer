using UnityEngine;

namespace platform.Core
{
    public abstract class Pickup : MonoBehaviour
    {
        [SerializeField] float rotationSpeed = 0f;
        [SerializeField] bool destroyOnPickup = true;

        void Update()
        {
            if (rotationSpeed != 0f)
            {
                transform.Rotate(0f, rotationSpeed * Time.deltaTime, 0f);
            }
        }

        void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
            {
                OnPickup(other.gameObject);

                if (destroyOnPickup)
                {
                    Destroy(gameObject);
                }
            }
        }

        protected abstract void OnPickup(GameObject player);
    }
}
