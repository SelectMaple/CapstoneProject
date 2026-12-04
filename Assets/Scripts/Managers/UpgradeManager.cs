using System.Collections.Generic;
using UnityEngine;
using System;

namespace Veilya
{
    public class UpgradeManager : MonoBehaviour
    {
        List<UpgradeType> collectedUpgrade = new List<UpgradeType>();
        public event Action<UpgradeType> OnUpgradeCollected;

        public bool HasUpgrade(UpgradeType upgrade)
        {
            return collectedUpgrade.Contains(upgrade);
        }

        public void CollectUpgrade(UpgradeType upgrade)
        {
            if (!collectedUpgrade.Contains(upgrade))
            {
                collectedUpgrade.Add(upgrade);
                Debug.Log("You have unlocked " + upgrade);

                OnUpgradeCollected?.Invoke(upgrade);
            }
        }
    }
}
