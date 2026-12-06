using UnityEngine;
using System;

namespace Veilya
{
    public class Enemy : PlayableObjects
    {
        [SerializeField] protected float detectionRange = 3f;
        protected Transform target;
        protected Rigidbody2D enemyRB;

        protected virtual void Start()
        {
            enemyRB = GetComponent<Rigidbody2D>();

            try
            {
                target = GameObject.FindGameObjectWithTag("Player").transform;
            }
            catch (NullReferenceException e)
            {
                Debug.Log("Enemy could not find target player " + e);
                Destroy(gameObject);
            }
        }

        protected virtual void Update()
        {
            if (target == null)
                return;

            float distance = Vector2.Distance(transform.position, target.position);

            if(distance <= detectionRange)
            {
                Vector2 direction = new Vector2(target.position.x - transform.position.x, 0f).normalized;
                Move(direction);
            }

        }

        public override void Move(Vector2 direction, Vector2 target)
        {
            
        }

        public override void Move(float speed)
        {
            transform.Translate(Vector2.right * speed * Time.deltaTime);
        }

        public override void Move(Vector2 direction)
        {
            if (speed <= 0f)
            {
                enemyRB.linearVelocity = new Vector2(0f, enemyRB.linearVelocity.y);
                return;
            }
               

            enemyRB.linearVelocity = new Vector2(direction.x * speed, enemyRB.linearVelocity.y);
        }

        public override void Shoot()
        {
            
        }

        public override void GetDamage(float damage)
        {
            Debug.Log("Damage received" + damage);
            Debug.Log("Health before" + health.GetHealth());

            health.RemoveHealth(damage);

            Debug.Log("Health after" + health.GetHealth());
            if (health.GetHealth() <= 0)
                Die();
        }

        public override void Attack(float interval)
        {
            Mathf.Round(interval);
        }

        public override void Die()
        {
            GameManager.GetInstance().NotifyDeath(this);
            Destroy(gameObject);
        }

    }
}
