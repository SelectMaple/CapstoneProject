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

        string targetTag = "Player";
        float timer = 0f;
        float setSpeed = 3f;

        protected override void Start()
        {
            base.Start();
            health = new Health(160f, 0f, 160f);
            weapon = new Weapon("Magic Attack", projectileSpeed, damage);
            setSpeed = speed;

        }

        protected override void Update()
        {
            if (target == null)
                return;

            float xDistance = Mathf.Abs(target.position.x - transform.position.x);
            float yDistance = Mathf.Abs(target.position.y - transform.position.y);

            if (xDistance > detectionRange || yDistance > detectionRange /2f)
            {
                speed = 0f;
                Move(Vector2.zero);
                timer = 0f;
                return;
            }

            int direction = target.position.x > transform.position.x ? -1 : 1;

            Vector3 scale = enemyDirection.localScale;
            scale.x = Mathf.Abs(scale.x) * direction;
            enemyDirection.localScale = scale;

            if (xDistance <= attackRange)
            {
                speed = 0f;
                Move(Vector2.zero);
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
            weapon.ShootProjectile(projectilePrefab, enemyShootPoint, direction, targetTag);
        }
    }
}
