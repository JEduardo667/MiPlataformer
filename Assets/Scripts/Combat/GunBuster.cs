using UnityEngine;
using UnityEngine.Events;

namespace platform.Combat
{

    [RequireComponent(typeof(LemonProjectilePool))]
    public class GunBuster : MonoBehaviour
    {
        [SerializeField] Transform firePoint; // Punto donde sale el limon
        [SerializeField] float fireCooldown = 0.12f; // Cooldown
        [SerializeField] int maxActiveShots = 3; // max de limones en pantalla

        [Header("Events")]
        public UnityEvent onShoot;

        LemonProjectilePool pool;
        float timeSinceLastFire = Mathf.Infinity;

        void Awake()
        {
            pool = GetComponent<LemonProjectilePool>();
        }

        void Update()
        {
            timeSinceLastFire += Time.deltaTime;
        }

        public bool Shoot(float facingDirection)
        {
            if (timeSinceLastFire < fireCooldown)
            {
                return false;
            }

            if (pool.GetActiveCount() >= maxActiveShots)
            {
                return false;
            }

            GameObject lemon = pool.RequestProjectile();
            Vector3 spawnPosition = firePoint.position;
            
            if (Mathf.Sign(facingDirection) != Mathf.Sign(transform.localScale.x))
            {
                Vector3 mirroredLocal = new Vector3(-firePoint.localPosition.x, firePoint.localPosition.y, firePoint.localPosition.z);
                spawnPosition = transform.TransformPoint(mirroredLocal);
            }
            lemon.transform.position = spawnPosition;
            

            if (lemon.TryGetComponent(out LemonProjectile projectile))
            {
                projectile.Fire(facingDirection);
            }

            timeSinceLastFire = 0f;
            onShoot?.Invoke();
            return true;
        }
    }
}