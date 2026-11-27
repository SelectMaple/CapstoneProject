using UnityEngine;

namespace Veilya
{
    public class PlayerAttack : MonoBehaviour
    {
        [SerializeField] PlayerController pController;
        [SerializeField] PlayerMovement pMovement;
        [SerializeField] Lightning lightning;

        public PlayerMode currentMode { get; private set; } = PlayerMode.Fireball;
        public bool lightningModeUnlocked { get; private set;  }

        void Update()
        {
            if (PlayerInput.Instance.secondAttackPressed)
            {
                SwitchMode();
            }

            if (PlayerInput.Instance.attackPressed)
            {
                Attack();
            }
        }

        void SwitchMode()
        {
            if (!lightningModeUnlocked)
                return;

            currentMode = currentMode == PlayerMode.Fireball ? PlayerMode.Lightning : PlayerMode.Fireball;

        }

        void Attack()
        {
            switch (currentMode)
            {
                case PlayerMode.Fireball:pController.Shoot();
                    break;
                case PlayerMode.Lightning:lightning.Shoot(pMovement.facingDirection);
                    break;
            }
        }

        public void UnlockedLightningMode()
        {
            lightningModeUnlocked = true;

        }
        
    }

    public enum PlayerMode
    {
        Fireball,
        Lightning
    }

}

