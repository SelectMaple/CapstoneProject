using UnityEngine;
using System.Collections;
using System.Collections.Generic;

namespace Veilya
{
    public class SecondBoss : Boss
    {
        [SerializeField] Projectile largeProjectilePrefab;
        [SerializeField] Projectile smallProjectilePrefab;
        [SerializeField] float smallProjectileInterval = 1f;

        [SerializeField] Transform[] smallShootPoints;
        [SerializeField] Transform largeShootPoint;

        [SerializeField] float damage = 30f;
        [SerializeField] float projecileSpeed = 2f;
        [SerializeField] float attackInterval = 3f;


        string targetTag = "Player";
        float timer = 0f;
        bool attacked = false;

        protected override void Start()
        {
            base.Start();
            weapon = new Weapon("Second Boss Weapon", projecileSpeed, damage);
        }

        protected override void Update()
        {
            if (target == null)
                return;

            float distance = Mathf.Abs(target.position.x - transform.position.x);

            if (distance > detectionRange)
            {
                timer = 0f;
                attacked = false;
            }

            else if (!attacked)
            {
                Shoot();
                attacked = true;
            }
            else
            {
                Attack(attackInterval);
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
            int randomAttack = Random.Range(0, 2);

            if (randomAttack == 0)
            {
                weapon.ShootProjectile(largeProjectilePrefab, largeShootPoint, -1, targetTag);
            }
            else
            {
                StartCoroutine(SmallProjectileShoot());
            }
            Debug.Log("Boss is shooting");
                
            
        }

        IEnumerator SmallProjectileShoot()
        {
            List<Transform> availableShootPoints = new List<Transform>(smallShootPoints);

            while (availableShootPoints.Count > 0)
            {
                int randomIndex = Random.Range(0, availableShootPoints.Count);

                Transform shootPoint = availableShootPoints[randomIndex];

                weapon.ShootProjectile(smallProjectilePrefab, shootPoint, -1, targetTag);

                availableShootPoints.RemoveAt(randomIndex);

                yield return new WaitForSeconds(smallProjectileInterval);
            }
            
        }
    }
}
