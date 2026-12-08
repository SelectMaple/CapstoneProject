using UnityEngine;

namespace Veilya
{
    public class BossRoomManager : MonoBehaviour
    {
        [SerializeField] GameObject bossPrefab;
        [SerializeField] Transform spawnPoint;
        [SerializeField] GameObject[] doorBarriers;

        [SerializeField] UIManager uiManager;
        [SerializeField] string bossDestroyedTitle;
        [SerializeField] string bossDestroyedDesc;
        [SerializeField] string bossDestroyedMsg;

        [SerializeField] Transform[] bossMovePositions;

        GameObject spawnedBoss;
        bool bossSpawned = false;
        bool bossDestroyed = false;

        private void Start  ()
        {
            foreach (GameObject doors in doorBarriers)
            {
                doors.SetActive(false);
            }
            
        }

        private void Update()
        {
            if (!bossSpawned || bossDestroyed)
                return;

            if (spawnedBoss == null)
            {
                BossDestroyed();
            }
        }

        public void SpawnBoss()
        {
            if (bossSpawned || bossDestroyed)
                return;

            bossSpawned = true;

            spawnedBoss = Instantiate(bossPrefab, spawnPoint.position, spawnPoint.rotation);

            ThirdBoss thirdBoss = spawnedBoss.GetComponent<ThirdBoss>();

            if (thirdBoss != null)
            {
                thirdBoss.SetMovePosition(bossMovePositions);
            }

            foreach (GameObject doors in doorBarriers)
            {
                doors.SetActive(true);
            }

            Debug.Log("Boss has spawned. Destroy it to proceed");
        }


        void BossDestroyed()
        {
            bossDestroyed = true;

            foreach (GameObject doors in doorBarriers)
            {
                doors.SetActive(false);
            }

            uiManager.ShowBossDestroyedNotification(bossDestroyedTitle, bossDestroyedDesc, bossDestroyedMsg);
            Debug.Log("Boss destroyed! You may proceed.");

        }

    }
}
