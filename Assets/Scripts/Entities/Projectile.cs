using UnityEngine;

namespace Veilya
{
    public class Projectile : MonoBehaviour
    {
        [SerializeField] float speed = 10f;
        [SerializeField] float damage = 10f;
        [SerializeField] Transform sprite;
        [SerializeField] float rotationOffset;


        string targetTag;
        int direction;

        public void SetProjectile(float _damage, float _speed, string _targetTag, int _direction)
        {
            damage = _damage;
            speed = _speed;
            targetTag = _targetTag;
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
            if (!collision.CompareTag(targetTag))
                return;

            IDamageable damageable = collision.GetComponentInParent<IDamageable>();

            if (damageable != null)
            {
                damageable.GetDamage(damage);
                Destroy(gameObject);    
            }
        }

    }
}
