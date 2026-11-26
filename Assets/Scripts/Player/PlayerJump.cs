using UnityEngine;

namespace Veilya
{
    public class PlayerJump : MonoBehaviour
    {
        [SerializeField] PlayerInput _input;

        [SerializeField] float _jumpVelocity = 10f;

      //  [SerializeField] Animator _animator;
        PlayerMovement _playerMovementBehaviour;

        void Start()
        {
            _playerMovementBehaviour = GetComponent<PlayerMovement>();
           // _animator = GetComponent<Animator>();

        }

        public void Update()
        {
            if (PlayerInput.Instance.jumpPressed && _playerMovementBehaviour.isGrounded)
            {
                _playerMovementBehaviour.SetYVelocity(_jumpVelocity);
            }

          //  if (_animator != null)
          //  {
               // _animator.SetBool("isGrounded", _playerMovementBehaviour.isGrounded);

           // }


        }
    }
}
