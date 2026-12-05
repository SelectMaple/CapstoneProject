using UnityEngine;

namespace Veilya
{
    public class BossRoomTrigger : MonoBehaviour
    {
        [SerializeField] BossRoomManager bossRoomManager;

        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (!collision.CompareTag("Player"))
                return;

            bossRoomManager.SpawnBoss();
        }
    }
}
