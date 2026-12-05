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

        public void RespawnCheckpoint()
        {
            player.PlayerRespawn(currentCheckpoint.transform.position);
        }
    }
}
