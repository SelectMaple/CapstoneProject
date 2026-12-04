using UnityEngine;

namespace Veilya
{
    public class BossSpawnTrigger : MonoBehaviour
    {
        [SerializeField] GameObject bossPrefab;
        [SerializeField] Transform spawnPoint;

        bool bossSpawned = false;

        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (bossSpawned)
                return;

            if (!collision.CompareTag("Player"))
                return;

            SpawnBoss();
        }

        void SpawnBoss()
        {
            bossSpawned = true;

            Instantiate(bossPrefab, spawnPoint.position, Quaternion.Euler(0f, 0f, 90f));
            Debug.Log(bossPrefab + " has spawned");

        }
    }
}
