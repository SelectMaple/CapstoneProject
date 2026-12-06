using UnityEngine;

namespace Veilya
{
    public class TextBoxTrigger : MonoBehaviour
    {
        [SerializeField] UIManager uiManager;
        [SerializeField] string title;
        [SerializeField] string desc;
        [SerializeField] string msg;

        bool hasTrigger;

        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (hasTrigger)
                return;

            PlayerController player = collision.GetComponentInChildren<PlayerController>();

            if (player == null)
                return;

            uiManager.ShowUpgradeNotifications(title, desc, msg);

            hasTrigger = true;
        }

    }
}
