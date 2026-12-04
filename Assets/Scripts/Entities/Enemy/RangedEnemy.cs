using UnityEngine;

namespace Veilya
{
    public class RangedEnemy : Enemy
    {
        [SerializeField] Projectile projectilePrefab;
        [SerializeField] Transform enemyShootPoint;
        [SerializeField] float damage = 10f;
        [SerializeField] float projectileSpeed = 5f;
        [SerializeField] float attackInterval = 2f;
        [SerializeField] float attackRange = 7f;
        [SerializeField] Transform enemyDirection;

        float timer = 0f;
        float setSpeed = 3f;

        protected override void Start()
        {
            base.Start();
            health = new Health(100f, 0f, 100f);
            weapon = new Weapon("Magic Attack", projectileSpeed, damage);
            setSpeed = speed;

        }

        protected override void Update()
        {
            if (target == null)
                return;

            float distance = Mathf.Abs(target.position.x - transform.position.x);

            if (distance > detectionRange)
            {
                speed = 0f;
                timer = 0f;
                return;
            }

            int direction = target.position.x > transform.position.x ? -1 : 1;

            Vector3 scale = enemyDirection.localScale;
            scale.x = Mathf.Abs(scale.x) * direction;
            enemyDirection.localScale = scale;

            if (distance <= attackRange)
            {
                speed = 0f;
                Attack(attackInterval);
            }
            else
            {
                speed = setSpeed;
                Vector2 moveDirection = new Vector2(target.position.x - transform.position.x, 0f).normalized;
                Move(moveDirection);
            }
        }

        public override void Attack(float interval)
        {
            timer += Time.deltaTime;

            if (timer >= interval)
            { 
                Shoot();
                timer = 0f;
            }
        }

        public override void Shoot()
        {
            int direction = target.position.x > transform.position.x ? 1 : -1;
            weapon.ShootProjectile(projectilePrefab, enemyShootPoint, "Player", direction);
        }
    }
}
