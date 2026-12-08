using UnityEngine;

namespace Veilya
{
    public class PlayerMovement : MonoBehaviour
    {
        [SerializeField] PlayerInput _input;

        [Header("PlayerMovement")]
        [SerializeField] float _moveSpeed = 5f;
        [SerializeField] float _sprintMultiplier = 1.5f;
        public int facingDirection { get; private set; } = 1;


        [Header("Ground Check")]
        [SerializeField] Transform _groundCheck;
        [SerializeField] LayerMask _groundMask;
        [SerializeField] float _groundCheckRadius = 0.2f;
        

      //  [SerializeField] Animator _animator;
        Vector3 _scale;
        Rigidbody2D _playerRB;
        public bool isGrounded { get; private set; }
        private float _moveMultiplier = 1f;

        void Start()
        {
            _playerRB = GetComponent<Rigidbody2D>();
            _scale = transform.localScale;
         //   _animator = GetComponent<Animator>();
        }

        void Update()
        {
            if (GameManager.GetInstance().currentGameState != GameManager.GameState.GamePlaying)
                return;

            GroundCheck();
            FlipPlayer();
            _moveMultiplier = _input.sprintHeld ? _sprintMultiplier : 1f;
        }

        void FixedUpdate()
        {
            if (GameManager.GetInstance().currentGameState != GameManager.GameState.GamePlaying)
                return;
            MovePlayer();
        }

        void GroundCheck()
        {
            isGrounded = Physics2D.OverlapCircle(_groundCheck.position, _groundCheckRadius, _groundMask);
        }

        void MovePlayer()
        {
            float horizontal = _input.horizontalInput;
            _playerRB.linearVelocity = new Vector2(horizontal * _moveSpeed * _moveMultiplier, _playerRB.linearVelocity.y);
        }

        void FlipPlayer()
        {
            float horizontal = _input.horizontalInput;
            if (horizontal > 0.01f)
            {
                FacingDirection(false);
            }
            else if (horizontal < -0.01f)
            {
                FacingDirection(true);
            }
        }

        void FacingDirection(bool facingLeft)
        {
            facingDirection = facingLeft ? -1 : 1;
            _scale.x = Mathf.Abs(_scale.x) * (facingLeft ? -1f : 1f);
            transform.localScale = _scale;
        }


        public void SetYVelocity(float value)
        {
            _playerRB.linearVelocity = new Vector2(_playerRB.linearVelocity.x, value);
        }

        public float GetForwardSpeed()
        {
            return _input.horizontalInput * _moveSpeed * _moveMultiplier;
        }
    }
}
