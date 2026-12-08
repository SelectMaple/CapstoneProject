using UnityEngine;

namespace Veilya
{
    public class RespawnManager : MonoBehaviour
    {
        [SerializeField] PlayerController player;
        Checkpoint currentCheckpoint;

        public void SavedCheckpoint(Checkpoint checkpoint)
        {
            if (currentCheckpoint == checkpoint)
                return;

            if( currentCheckpoint != null)
            {
                currentCheckpoint.ActivateCheckpoint(false);
            }

            currentCheckpoint = checkpoint;
            currentCheckpoint.ActivateCheckpoint(true);

            Debug.Log("Checkpoint! You will respawn here if you fail");
        }

        public bool RespawnCheckpoint()
        {
            if (currentCheckpoint == null)
            {
                Debug.Log("No checkpoints activated, please proceed to restart");
                return false;
            }

            player.PlayerRespawn(currentCheckpoint.transform.position);
            return true;
        }
    }
}
