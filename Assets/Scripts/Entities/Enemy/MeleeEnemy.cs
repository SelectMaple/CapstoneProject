using UnityEngine;

namespace Veilya
{
    public class MeleeEnemy : Enemy
    {
        [SerializeField] float attackRange = 0.5f;
        [SerializeField] float attackTime = 1f;

        Weapon meleeWeapon = new Weapon("Melee", 10f, 0f);

        float timer = 0f;
        float setSpeed = 3f;

        protected override void Start()
        {
            base.Start();
            health = new Health(100f, 0f, 100f);
            setSpeed = speed;
            weapon = meleeWeapon;   
        }

        protected override void Update()
        {
            base.Update();

            if (target == null)
                return;

            if (Vector2.Distance(transform.position, target.position) < attackRange)
            {
                speed = 0f;
                Attack(attackTime);
            }
            else
            {
                speed = setSpeed;
            }
        }

        public override void Attack(float interval)
        {
            timer += Time.deltaTime;

            if (timer >= interval)
            {
                Debug.Log("Enemy is attempting to attack");

                IDamageable damageable = target.GetComponentInParent<IDamageable>();

                if (damageable != null)
                {
                    Debug.Log("Player found, applying damage");
                    damageable?.GetDamage(weapon.GetDamage());
                }

                timer = 0f;
            }
        }

        public void SetMeleeEnemy(float _attackRange, float _attackTime)
        {
            attackRange = _attackRange;
            attackTime = _attackTime;
        }
    }
}
