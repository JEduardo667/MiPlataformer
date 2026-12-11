using UnityEngine;

namespace platform.Core
{
    public class HealthPickup : Pickup
    {
        [SerializeField] float healAmount = 25f;

        protected override void OnPickup(GameObject player)
        {
            if (player.TryGetComponent(out Health playerHealth))
            {
                playerHealth.Heal(healAmount);
            }
        }
    }
}
