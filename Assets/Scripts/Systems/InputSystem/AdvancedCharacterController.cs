using UnityEngine;

namespace DoofusEscape.InputSystem{    
    /// <summary>
    /// Example of an extended character controller demonstrating how easy it is
    /// to add new actions without modifying the IInputProvider interface
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    public class AdvancedCharacterController : MonoBehaviour
    {
        [Header("Dependencies")]
        [SerializeField] private InputActionProvider inputProvider;
        
        [Header("Movement Configuration")]
        [SerializeField] private CharacterControllerMover characterMover = new CharacterControllerMover();
        
        [Header("Advanced Features")]
        [SerializeField] private float sprintMultiplier = 1.5f;
        [SerializeField] private float crouchSpeedMultiplier = 0.5f;
        [SerializeField] private float crouchHeight = 1f;
        [SerializeField] private float normalHeight = 2f;
        
        private IInputProvider _input;
        private ICharacterMover _mover;
        private CharacterController _controller;
        
        private bool _isCrouching = false;
        private bool _isSprinting = false;
        
        private void Awake()
        {
            _input = inputProvider;
            _mover = characterMover;
            _controller = GetComponent<CharacterController>();
            
            _mover?.Initialize(transform);
        }
        
        private void Update()
        {
            HandleMovement();
            HandleJump();
            HandleSprint();
            HandleCrouch();
            HandleInteraction();
            HandleCombat();
            // Add as many actions as you want - no interface changes needed!
        }
        
        private void HandleMovement()
        {
            if (_input == null || _mover == null) return;
            
            // Get movement as Vector2
            Vector2 movementInput = _input.GetActionValue<Vector2>(InputActions.MOVE);
            
            // Apply sprint/crouch modifiers
            float speedModifier = 1f;
            if (_isSprinting) speedModifier = sprintMultiplier;
            if (_isCrouching) speedModifier = crouchSpeedMultiplier;
            
            // You could modify the mover's speed here or create a modified input
            _mover.Move(movementInput, Time.deltaTime);
        }
        
        private void HandleJump()
        {
            if (_input == null || _mover == null) return;
            
            // Can't jump while crouching
            if (_isCrouching) return;
            
            if (_input.GetActionTriggered(InputActions.JUMP))
            {
                _mover.Jump();
            }
        }
        
        private void HandleSprint()
        {
            if (_input == null) return;
            
            // Sprint while button is held
            _isSprinting = _input.GetActionHeld(InputActions.SPRINT) && !_isCrouching;
            
            if (_isSprinting)
            {
                // Could trigger sprint animation, particle effects, etc.
                Debug.Log("Sprinting!");
            }
        }
        
        private void HandleCrouch()
        {
            if (_input == null) return;
            
            // Toggle crouch on button press
            if (_input.GetActionTriggered(InputActions.CROUCH))
            {
                _isCrouching = !_isCrouching;
                
                // Adjust character controller height
                if (_controller != null)
                {
                    _controller.height = _isCrouching ? crouchHeight : normalHeight;
                }
                
                Debug.Log(_isCrouching ? "Crouching" : "Standing");
            }
        }
        
        private void HandleInteraction()
        {
            if (_input == null) return;
            
            // Interact with objects
            if (_input.GetActionTriggered(InputActions.INTERACT))
            {
                // Raycast or trigger interaction
                Debug.Log("Interacting with object");
                // PerformInteraction();
            }
            
            // Pickup items
            if (_input.GetActionTriggered(InputActions.PICKUP))
            {
                Debug.Log("Picking up item");
                // PickupItem();
            }
            
            // Drop items
            if (_input.GetActionTriggered(InputActions.DROP))
            {
                Debug.Log("Dropping item");
                // DropItem();
            }
        }
        
        private void HandleCombat()
        {
            if (_input == null) return;
            
            // Attack
            if (_input.GetActionTriggered(InputActions.ATTACK))
            {
                Debug.Log("Attacking!");
                // PerformAttack();
            }
            
            // Heavy attack
            if (_input.GetActionTriggered(InputActions.HEAVY_ATTACK))
            {
                Debug.Log("Heavy Attack!");
                // PerformHeavyAttack();
            }
            
            // Block (held)
            if (_input.GetActionHeld(InputActions.BLOCK))
            {
                Debug.Log("Blocking!");
                // EnableBlock();
            }
            else if (_input.GetActionReleased(InputActions.BLOCK))
            {
                Debug.Log("Stopped blocking");
                // DisableBlock();
            }
            
            // Aim (for ranged weapons)
            float aimValue = _input.GetActionValue<float>(InputActions.AIM);
            if (aimValue > 0.1f)
            {
                Debug.Log($"Aiming: {aimValue}");
                // EnableAiming();
            }
        }
        
        // Example: Camera control with mouse delta or right stick
        private void HandleCamera()
        {
            if (_input == null) return;
            
            // Get camera look input as Vector2 (mouse delta or right stick)
            Vector2 lookInput = _input.GetActionValue<Vector2>(InputActions.LOOK);
            
            if (lookInput != Vector2.zero)
            {
                // Apply camera rotation
                // RotateCamera(lookInput);
            }
            
            // Camera zoom (could be float from mouse wheel or trigger)
            float zoomInput = _input.GetActionValue<float>(InputActions.CAMERA_ZOOM);
            if (Mathf.Abs(zoomInput) > 0.01f)
            {
                // Adjust camera zoom
                Debug.Log($"Zoom: {zoomInput}");
            }
        }
        
        // Example: UI/Menu handling
        private void HandleUI()
        {
            if (_input == null) return;
            
            if (_input.GetActionTriggered(InputActions.PAUSE))
            {
                Debug.Log("Pausing game");
                // TogglePauseMenu();
            }
            
            if (_input.GetActionTriggered(InputActions.INVENTORY))
            {
                Debug.Log("Opening inventory");
                // ToggleInventory();
            }
            
            if (_input.GetActionTriggered(InputActions.MAP))
            {
                Debug.Log("Opening map");
                // ToggleMap();
            }
        }
    }
}