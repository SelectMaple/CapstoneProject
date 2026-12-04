using UnityEngine;

namespace Veilya
{
    public class UpgradePickup : MonoBehaviour
    {
        [SerializeField] UpgradeType upgrade;

        void OnTriggerEnter2D(Collider2D collision)
        {
            UpgradeManager ugManager = collision.GetComponentInChildren<UpgradeManager>();

            if (ugManager !=null)
            {
                ugManager.CollectUpgrade(upgrade);
                Destroy(gameObject);
            }
        }
    }
}
