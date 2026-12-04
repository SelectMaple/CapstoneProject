using UnityEngine;

namespace Veilya
{
    public class BreakableObject : MonoBehaviour, IDamageable
    {
        [SerializeField] float health = 40f;

        public void GetDamage(float damage)
        {
            health -= damage;

            if(health <= 0)
            {
                Destroy(gameObject);
            }
        }
    }
}
