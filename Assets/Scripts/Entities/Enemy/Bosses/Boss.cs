using UnityEngine;

namespace Veilya
{
    public abstract class Boss : Enemy
    {
        [SerializeField] protected float bossHealth = 200f;
        [SerializeField] protected float collisionDamage = 20f;

        protected override void Start()
        {
            base.Start();
            health = new Health(bossHealth);

        }

        protected virtual void OnTriggerEnter2D(Collider2D collision)
        {
            if (!collision.gameObject.CompareTag("Player"))
                return;

            IDamageable player = collision.gameObject.GetComponentInParent<IDamageable>();

            if (player != null)
            {
                player.GetDamage(collisionDamage);
                Debug.Log("Dealt damage to player");
            }
        }
    }
}
