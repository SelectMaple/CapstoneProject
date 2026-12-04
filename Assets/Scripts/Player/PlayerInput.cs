    using UnityEngine;
    using UnityEngine.InputSystem;

    namespace Veilya
    {
        [DefaultExecutionOrder(-100)]
        public class PlayerInput : MonoBehaviour
        {
            public static PlayerInput Instance { get; private set; }

            public float horizontalInput { get; private set; }
            public float verticalInput { get; private set; }
            public float mouseX { get; private set; }
            public float mouseY { get; private set; }

            public bool sprintHeld { get; private set; }
            public bool jumpPressed { get; private set; }
            public bool attackPressed { get; private set; }
            public bool elementSwitchPressed { get; private set; }
            public bool shieldPressed { get; private set; }


            // - Pause Game Button
            public bool escPressed { get; private set; }

            [Header("InputActions")]
            [SerializeField] InputActionReference moveAction;
            [SerializeField] InputActionReference lookAction;
            [SerializeField] InputActionReference sprintAction;
            [SerializeField] InputActionReference jumpAction;
            [SerializeField] InputActionReference attackAction;
            [SerializeField] InputActionReference elementSwitchAction;
            [SerializeField] InputActionReference shieldAction;

            [SerializeField] InputActionReference escAction;



            bool clear;


            void Awake()
            {
                // - SINGLETON PATTERN - set the singleton static reference if it has not been set yet
                if (Instance == null)
                {
                    Instance = this;
                }

                // - SINGLETON PATTERN - destroy any other copies of our singleton class reference
                else if (Instance != null)
                {
                    Destroy(this.gameObject);
                }
            }

            void OnEnable()
            {
                moveAction.action.Enable();
                lookAction.action.Enable();
                sprintAction.action.Enable();
                jumpAction.action.Enable();
                attackAction.action.Enable();
                elementSwitchAction.action.Enable();
                shieldAction.action.Enable();

                escAction.action.Enable();
            }

            void OnDisable()
            {
                moveAction.action.Disable();
                lookAction.action.Disable();
                sprintAction.action.Disable();
                jumpAction.action.Disable();
                attackAction.action.Disable();
                elementSwitchAction.action.Disable();
                shieldAction.action.Disable();

                escAction.action.Disable();
            }

            void Update()
            {
                ClearInputs();
                ProcessInputs();
            }

            void LateUpdate()
            {
                clear = true;
            }

            void ProcessInputs()
            {
                // - Order of operations: escPressed is above the GameState to avoid esc button not being returned
                // - Pausing game button
                escPressed |= escAction.action.WasPressedThisFrame();

                // if (GameManager.instance.currentGameState != GameManager.GameState.GamePlaying) return;

                Vector2 move = moveAction.action.ReadValue<Vector2>();
                Vector2 look = lookAction.action.ReadValue<Vector2>();

                horizontalInput = move.x;
                verticalInput = move.y;

                mouseX = look.x;
                mouseY = look.y;

                sprintHeld = sprintAction.action.IsPressed();

                jumpPressed = jumpAction.action.WasPressedThisFrame();

                attackPressed |= attackAction.action.WasPressedThisFrame();
                elementSwitchPressed |= elementSwitchAction.action.WasPressedThisFrame();
                shieldPressed |= shieldAction.action.WasPressedThisFrame();
            }



            void ClearInputs()
            {
                if (!clear)
                    return;

                horizontalInput = 0;
                verticalInput = 0;
                mouseX = 0;
                mouseY = 0;

                sprintHeld = false;
                jumpPressed = false;

                attackPressed = false;
                elementSwitchPressed = false;
                shieldPressed = false;
                
                escPressed = false;

                clear = false;
            }
        }
    }
