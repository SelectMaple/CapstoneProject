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
        [SerializeField] float spawnHeight = 2f;

        int directionFacing = 1;

        public void SetLightning(float _damage, int _directionFacing)
        {
            damage = _damage;
            directionFacing = _directionFacing;

            LightningStrike();
            
        }

        public void LightningStrike()
        {
            Vector2 strikeCenter = (Vector2)transform.position + Vector2.right * directionFacing * (lightningAOE.x / 2f);

            Collider2D[] hits = Physics2D.OverlapBoxAll(strikeCenter, lightningAOE, 0f, enemyLayer);

            HashSet<IDamageable> damagedEnemies = new HashSet<IDamageable>();

            foreach (Collider2D hit in hits)
            {
                IDamageable damageable = hit.GetComponentInParent<IDamageable>();

                if (damageable == null || damageable is SecondBoss || !damagedEnemies.Add(damageable))
                    continue;

                damageable.GetDamage(damage);

                Vector3 spawnPosition = new Vector3(hit.bounds.center.x, hit.bounds.max.y + spawnHeight, hit.bounds.center.z);

                if (lightningPrefab != null)
                {
                    GameObject lightning = Instantiate(lightningPrefab, spawnPosition, Quaternion.identity);
                    Destroy(lightning, duration);
                }

            }

            Destroy(gameObject);
        }
     
    }
}
