using System;
using System.Collections.Generic;
using UnityEngine;

namespace Veilya
{
    public class Lightning : MonoBehaviour
    {
        [SerializeField] float damage = 20f;
        [SerializeField] float duration = 0.4f;
        [SerializeField] Vector2 lightningAOE = new Vector2(4f, 2f);
        [SerializeField] LayerMask enemyLayer;
        [SerializeField] GameObject lightningPrefab;

        public void Shoot(int facingDirection)
        {
            Vector2 aoeCenter = (Vector2)transform.position + Vector2.right * facingDirection * (lightningAOE.x / 2f);

            Collider2D[] hits = Physics2D.OverlapBoxAll(aoeCenter, lightningAOE, 0f, enemyLayer);

            HashSet<IDamageable> damagedEnemies = new HashSet<IDamageable>();

            foreach (Collider2D hit in hits)
            {
                IDamageable damageable = hit.GetComponentInParent<IDamageable>();

                if (damageable != null && damagedEnemies.Add(damageable))
                {
                    damageable.GetDamage(damage);

                    Vector3 spawnPosition = hit.bounds.center + Vector3.up * 2f;

                    Instantiate(lightningPrefab, spawnPosition, Quaternion.identity);
                }
            }

            Destroy(gameObject, duration);
        }



       
    }
}
