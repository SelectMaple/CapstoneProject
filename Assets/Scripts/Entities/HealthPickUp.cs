using UnityEngine;

namespace Veilya
{
    public class HealthPickUp : MonoBehaviour
    {
        [SerializeField] float healthRegen = 20f;

        void OnTriggerEnter2D(Collider2D collision)
        {
            PlayerController player = collision.GetComponentInChildren<PlayerController>();

            if (player == null)
                return;

            float health = player.PlayerHealth.GetHealth();
            player.PlayerHealth.AddHealth(healthRegen);

            if (player.PlayerHealth.GetHealth() > healthRegen)
            {
                Destroy(gameObject);
            }
        }
    }
}
