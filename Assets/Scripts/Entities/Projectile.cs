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

        string targetTag;
        int direction;

        void Awake()
        {
            Destroy(gameObject, timer);
        }

        public void SetProjectile( int _direction, string _targetTag)
        {
            direction = _direction;
            targetTag = _targetTag;

            Debug.Log("Projectile damage set to " + damage);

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
            if (collision.CompareTag("Ground") || collision.CompareTag("Wall"))
            {
                Destroy(gameObject);
                return;
            }

            if (!collision.CompareTag(targetTag) && !collision.CompareTag("Breakable Object")) 
                return;

            IDamageable damageable = collision.GetComponentInParent<IDamageable>();

            if (damageable == null)
                return;
            
            damageable.GetDamage(damage);
            Destroy(gameObject);    
            
        }

    }
}
