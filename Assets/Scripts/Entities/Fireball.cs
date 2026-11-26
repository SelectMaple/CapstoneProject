using TMPro;
using UnityEngine;

namespace Veilya
{
    public class Fireball : MonoBehaviour
    {
        [SerializeField] float speed;
        [SerializeField] float damage;
        [SerializeField] SpriteRenderer fireballSprite;

        string targetTag;
        int directionFacing = 1;

        public void SetFireball(float _damage, string _targetTag, float _speed = 10, int _directionFacing = 1)
        {
            this.damage = _damage;
            this.speed = _speed;
            this.targetTag = _targetTag;
            this.directionFacing = _directionFacing;

            fireballSprite.flipX = directionFacing > 0;
        }

        void Start()
        {
            Destroy(gameObject, 5f);

        }

        void Update()
        {
            Move();
        }

        void Move()
        {
            transform.Translate(Vector2.right * directionFacing * speed * Time.deltaTime, Space.World);
        }
        
        void Damage (IDamageable damageable)
        {
            if (damageable != null)
            {
                damageable.GetDamage(damage);
                Destroy(gameObject);
            }
            else { }
        }

        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (!collision.gameObject.CompareTag(targetTag))
                return;

            IDamageable damageable = collision.GetComponent<IDamageable>();
            Damage(damageable);
        }

    }
}
