using UnityEngine;

namespace Veilya
{
    public abstract class PlayableObjects : MonoBehaviour, IDamageable
    {
        protected Health health = new Health();
        protected Weapon weapon;

        [SerializeField] protected float speed = 3f;

        public abstract void Move(Vector2 direction, Vector2 target);
        public virtual void Move(Vector2 direction) { }
        public virtual void Move(float speed) { }
        public virtual void Shoot() { }
        public virtual void Attack(float interval) { }
        public abstract void Die();
        public abstract void GetDamage(float damage);

    }
}
