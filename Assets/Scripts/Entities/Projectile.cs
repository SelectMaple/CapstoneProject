using UnityEngine;

namespace Veilya
{
    public class Projectile : MonoBehaviour
    {
        [SerializeField] float speed = 10f;
        [SerializeField] float damage = 10f;
        [SerializeField] Transform sprite;
        [SerializeField] float rotationOffset;
        [SerializeField] float timer = 2f;
        int direction;

        void Awake()
        {
            Destroy(gameObject, timer);
        }

        public void SetProjectile(float _damage, float _speed, int _direction)
        {
            damage = _damage;
            speed = _speed;
            direction = _direction;

            float angle = direction == 1 ? 0f : 180f;

            sprite.localRotation = Quaternion.Euler(0f, 0f, angle + rotationOffset);
        }

        void Update()
        {
            Move();
        }

        void Move()
        {
            transform.Translate(Vector2.right * direction * speed * Time.deltaTime, Space.World);
        }

        private void OnTriggerEnter2D(Collider2D collision)
        {
            IDamageable damageable = collision.GetComponentInParent<IDamageable>();

            if (damageable == null)
                return;
            
            damageable.GetDamage(damage);
            Destroy(gameObject);    
            
        }

    }
}
