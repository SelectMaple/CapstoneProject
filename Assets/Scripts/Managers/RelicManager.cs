using UnityEngine;

namespace Veilya
{
    public class RelicManager : MonoBehaviour
    {
        [SerializeField] int totalRelic;
        public static RelicManager Instance { get; private set; }
        
        int relicCount;

        public int TotalRelic => totalRelic;
        public int RelicCount => relicCount;

        private void Awake()
        {
            Instance = this;
        }

        public void Collect()
        {
            relicCount++;

            Debug.Log("Relic obtained: " + relicCount);
        }
    }
}
