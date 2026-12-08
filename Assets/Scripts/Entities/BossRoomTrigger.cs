using UnityEngine;

namespace Veilya
{
    public class BossRoomTrigger : MonoBehaviour
    {
        [SerializeField] BossRoomManager bossRoomManager;
        [SerializeField] GameManager gameManager;
        [SerializeField] bool endGameTrigger;
 
        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (!collision.CompareTag("Player"))
                return;

            if (endGameTrigger)
            {
                GameManager.GetInstance().ChangeState(GameManager.GameState.GameEnd);
                return;
            }

            bossRoomManager.SpawnBoss();
        }
    }
}
