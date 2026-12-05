using UnityEngine;

namespace Veilya
{
    public class Checkpoint : MonoBehaviour
    {
        [SerializeField] GameObject checkpointPrefab;
        [SerializeField] Color activeState = Color.mediumPurple;
        [SerializeField] Color inactiveState = Color.gray;
        SpriteRenderer checkpointRenderer;
        bool isActive;
            
        void Awake()
        {
            checkpointRenderer = checkpointPrefab.GetComponent<SpriteRenderer>();
        }
        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (!collision.CompareTag("Player") || isActive)
                return;

            FindAnyObjectByType<RespawnManager>().SavedCheckpoint(this);         
        }

        public void ActivateCheckpoint(bool activated)
        {
            isActive = activated;
            checkpointRenderer.color = activated ? activeState : inactiveState;
        }

    }
}
