using UnityEngine;

namespace Veilya
{
    public class CoinCollectible : MonoBehaviour
    {
        private void OnTriggerEnter2D(Collider2D collision)
        {
            PlayerController player = collision.GetComponentInChildren<PlayerController>();

            if (player == null)
                return;

            RelicManager.Instance.Collect();

            Destroy(gameObject);
        }
    }
}
