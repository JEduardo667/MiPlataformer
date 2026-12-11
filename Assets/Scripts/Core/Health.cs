using System;
using UnityEngine;
using UnityEngine.Events;

namespace platform.Core
{
    public class Health : MonoBehaviour
    {
        [SerializeField] float maxHealth = 100f;
        [SerializeField] float invulnerabilityDuration = 1.0f;

        float currentHealth;
        float lastDamageTime;

        public UnityEvent onDamageTaken;
        public UnityEvent onHeal;
        public UnityEvent onDie;
        public event Action<Vector2> OnDamageSourceReceived;

        void Awake()
        {
            currentHealth = maxHealth;
            lastDamageTime = -invulnerabilityDuration;
        }

        public void TakeDamage(float damage)
        {
            TakeDamage(damage, transform.position);
        }

        public void TakeDamage(float damage, Vector2 damageSourcePosition)
        {
            if (currentHealth <= 0) return;
            if (IsInvulnerable()) return;

            currentHealth = Mathf.Max(currentHealth - damage, 0f);
            lastDamageTime = Time.time;

            onDamageTaken?.Invoke();
            OnDamageSourceReceived?.Invoke(damageSourcePosition);
            print($"{name} - Current Health = {currentHealth}");
            
            if (currentHealth == 0)
            {
                onDie?.Invoke();
            }
        }

        public bool IsInvulnerable()
        {
            return Time.time < lastDamageTime + invulnerabilityDuration;
        }

        public float GetInvulnerabilityDuration()
        {
            return invulnerabilityDuration;
        }

        public void Heal(float addedHealth)
        {
            if (currentHealth <= 0) return;

            currentHealth = Mathf.Min(currentHealth + addedHealth, maxHealth);
            onHeal?.Invoke();
            print($"{name} - Current Health = {currentHealth}");
        }

        public float GetHealthPercentage()
        {
            return currentHealth / maxHealth;
        }

        public bool IsDead()
        {
            return currentHealth <= 0;
        }
    }
}