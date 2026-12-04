using UnityEngine;
using System;

namespace Veilya
{
    public class Enemy : PlayableObjects
    {
        [SerializeField] protected float detectionRange = 3f;
        EnemyType enemyType;
        protected Transform target;

        protected virtual void Start()
        {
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
                return;
            transform.Translate(direction * speed * Time.deltaTime);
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

        public void SetEnemyType(EnemyType enemyType)
        {
            this.enemyType = enemyType;
        }
    }
}
