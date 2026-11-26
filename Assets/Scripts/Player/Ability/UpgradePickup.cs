using UnityEngine;

namespace Veilya
{
    public class UpgradePickup : MonoBehaviour
    {
        [SerializeField] UpgradeType upgrade;
        UpgradeManager ugManager;

        void OnTriggerEnter2D(Collider2D collision)
        {
            ugManager = collision.GetComponent<UpgradeManager>();

            if (ugManager !=null)
            {
                ugManager.CollectUpgrade(upgrade);
                Destroy(gameObject);
            }
        }
    }
}
