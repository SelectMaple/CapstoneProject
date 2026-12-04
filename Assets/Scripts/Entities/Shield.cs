using UnityEngine;
using System;

namespace Veilya
{
    public class Shield : MonoBehaviour
    {
        [SerializeField] int maxDurability = 5;
        [SerializeField] float cooldownDuration = 10f;
        [SerializeField] SpriteRenderer shieldRenderer;

        public bool IsActive { get; private set; }
        public bool IsOnCooldown => cooldownTimer > 0;

        public int hitRemaining => IsOnCooldown ? 0 : IsActive ? hitDurability : maxDurability;
        public event Action OnShieldStateChanged;
  
        int hitDurability;
        float cooldownTimer;

        void Awake()
        {
            hitDurability = maxDurability;

            if(shieldRenderer != null)
                shieldRenderer.enabled = false;
        }

        void Update()
        {
            if (cooldownTimer > 0)
            {
                cooldownTimer -= Time.deltaTime;

                if (cooldownTimer <= 0)
                {
                    cooldownTimer = 0;
                    Debug.Log("Shield is recharged!");

                    OnShieldStateChanged?.Invoke();
                }
            }
        }

        public void ShieldActivate()
        {
            if (IsActive || cooldownTimer > 0)
                return;

            hitDurability = maxDurability;
            IsActive = true;

            OnShieldStateChanged?.Invoke();

            if (shieldRenderer != null)
            {
                shieldRenderer.enabled = true;
                Debug.Log("Shield activated");
            }

        }

        public void ShieldHit()
        {
            if (!IsActive)
                return;

            hitDurability--;

            Debug.Log("Shield durability: " + hitDurability);

            if (hitDurability <= 0)
            {
                BreakShield();
                return;
            }
                

            OnShieldStateChanged?.Invoke();

        }

        void BreakShield()
        {
            IsActive = false;
            cooldownTimer = cooldownDuration;

            if (shieldRenderer != null)
                shieldRenderer.enabled = false;

            OnShieldStateChanged?.Invoke();

            Debug.Log("Shield broken! Wait for it to recharge");
        }
    }
}
