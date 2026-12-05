using UnityEngine;
using System;
// Good example of Encapsulation


namespace Veilya
{
    [DefaultExecutionOrder(-10)]
    public class Health
    {
        private float currentHealth;
        private float maxHealth;
        float healthRegenRate;

        public Action<float> OnHealthUpdate;

        //constructor ment for adding health to a new object

        public float GetHealth()
        {
            return currentHealth;
        }

        public Health(float _maxHealth, float _healthRegenRate, float _currentHealth = 100f)
        {

            currentHealth = _currentHealth;
            maxHealth = _maxHealth;
            healthRegenRate = _healthRegenRate;

            
            OnHealthUpdate?.Invoke(currentHealth); // broadcasts if your subscribed to this action, then here is current health
            Debug.Log("Health initialized:" + currentHealth);
        }

        public Health(float _maxHealth)
        {
            maxHealth = _maxHealth;
            currentHealth = _maxHealth;
        }

        public Health()
        {
            maxHealth = 100f;
            currentHealth = 100f;
        }
       

        public void AddHealth(float value)
        {
            currentHealth += value;
            currentHealth = Mathf.Clamp(currentHealth, 0f, maxHealth);
            currentHealth = Mathf.Round(currentHealth);
            OnHealthUpdate?.Invoke(currentHealth);
        }
        public void RemoveHealth(float value)
        {
            currentHealth = Mathf.Clamp(currentHealth - value, 0f, maxHealth);
            OnHealthUpdate?.Invoke(currentHealth);
        }

        public void RestoreHealth()
        {
            currentHealth = maxHealth;
            OnHealthUpdate?.Invoke(currentHealth);
        }
    }

}

