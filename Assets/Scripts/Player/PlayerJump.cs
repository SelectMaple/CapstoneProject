using System;
using UnityEngine;

namespace Veilya
{
    public class PlayerJump : MonoBehaviour
    {
        [SerializeField] PlayerInput _input;
        [SerializeField] float _jumpVelocity = 10f;

      //  [SerializeField] Animator _animator;
        PlayerMovement _playerMovementBehaviour;
        UpgradeManager _upgradeManager;

        public bool CanDoubleJump => _upgradeManager != null && _upgradeManager.HasUpgrade(UpgradeType.DoubleJump) && !_hasDoubleJumped;
        public event Action OnDoubleJumpStateChanged;
        bool _hasDoubleJumped;

        void Start()
        {
            _playerMovementBehaviour = GetComponent<PlayerMovement>();
            _upgradeManager = GetComponentInChildren<UpgradeManager>();
           // _animator = GetComponent<Animator>();

        }

        public void Update()
        {
            if (_playerMovementBehaviour.isGrounded && _hasDoubleJumped)
            {
                _hasDoubleJumped = false;
                OnDoubleJumpStateChanged?.Invoke();
            }

            if (PlayerInput.Instance.jumpPressed)
            {
                Jump();
            }

          //  if (_animator != null)
          //  {
               // _animator.SetBool("isGrounded", _playerMovementBehaviour.isGrounded);

           // }


        }

        void Jump()
        {
            if (_playerMovementBehaviour.isGrounded)
            {
                _playerMovementBehaviour.SetYVelocity(_jumpVelocity);
            }
            else if (_upgradeManager != null && _upgradeManager.HasUpgrade(UpgradeType.DoubleJump) && !_hasDoubleJumped)
            {
                _playerMovementBehaviour.SetYVelocity(_jumpVelocity);
                _hasDoubleJumped = true;

                OnDoubleJumpStateChanged?.Invoke();
            }
        }
    }
}
