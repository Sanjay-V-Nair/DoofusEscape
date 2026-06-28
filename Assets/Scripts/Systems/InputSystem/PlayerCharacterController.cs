using DoofusEscape.AnimatorSystem;
using UnityEngine;

namespace DoofusEscape.InputSystem{    
    /// <summary>
    /// Main character controller that orchestrates input handling and movement
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    public class PlayerCharacterController : MonoBehaviour
    {
        [Header("Dependencies")]
        [SerializeField] private InputActionProvider inputProvider;
        
        [Header("Movement Configuration")]
        [SerializeField] private CharacterControllerMover characterMover = new CharacterControllerMover();
        [SerializeField] private Transform cameraTransform;

        [Header("Animator Configuration")]
        [SerializeField] private Animator characterAnimator;
        
        [Header("Input Action Names")]
        [Tooltip("Name of the movement action in the Input Action Asset")]
        [SerializeField] private string moveActionName = "Move";
        
        [Tooltip("Name of the jump action in the Input Action Asset")]
        [SerializeField] private string jumpActionName = "Jump";
        
        // Optional: Add more action names as needed
        [Tooltip("Name of the sprint action (optional)")]
        [SerializeField] private string sprintActionName = "Sprint";
        
        [Tooltip("Name of the crouch action (optional)")]
        [SerializeField] private string crouchActionName = "Crouch";
        
        private IInputProvider _input;
        private ICharacterMover _mover;
        private string latestMoveTrigger = string.Empty;
        
        private void Awake(){
            Input.multiTouchEnabled = true;
            UnityEngine.InputSystem.EnhancedTouch.EnhancedTouchSupport.Enable();
            InitializeDependencies();
        }
        
        private void InitializeDependencies() {
            // Use dependency injection pattern
            // In the future, this could be done through a DI container
            _input = inputProvider;
            _mover = characterMover;
            
            if (_input == null) {
                Debug.LogError("Input Provider not assigned!");
            }
            
            if (_mover != null) {
                _mover.Initialize(transform);
                _mover.SetCamera(cameraTransform);
            }
        }
        
        private void FixedUpdate() {
            HandleMovement();
            HandleJump();
            // Easy to add more actions here without modifying the interface!
            // HandleSprint();
            // HandleCrouch();
            // HandleAttack();
        }
        
        private void HandleMovement() {
            if (_input == null || _mover == null) return;
            
            // Get movement input using generic method - returns Vector2
            Vector2 movementInput = _input.GetActionValue<Vector2>(moveActionName);

            var movementType = movementInput.magnitude >= 0.1f ? "walk" : "idle";
            if(movementType != latestMoveTrigger){
                if (!string.IsNullOrEmpty(latestMoveTrigger)) {
                    var prevTrigger = AnimatorHelper.Instance.Get<CharacterAnimatorSO>(latestMoveTrigger);
                    characterAnimator.ResetTrigger(prevTrigger);
                }
                var moveTrigger = AnimatorHelper.Instance.Get<CharacterAnimatorSO>(movementType); 
                characterAnimator.SetTrigger(moveTrigger);
                latestMoveTrigger = movementType;
            }

            _mover.Move(movementInput, Time.deltaTime);
        }
        
        private void HandleJump() {
            if (_input == null || _mover == null) return;
            
            // Check if jump was triggered this frame
            if (_input.GetActionTriggered(jumpActionName)) {
                _mover.Jump();
            }
        }
        
        // Example: Easy to add new actions without modifying IInputProvider
        private void HandleSprint() {
            if (_input == null) return;
            
            // Check if sprint is being held
            if (_input.GetActionHeld(sprintActionName)) {
                // Implement sprint logic
                Debug.Log("Sprinting!");
            }
        }
        
        private void HandleCrouch() {
            if (_input == null) return;
            
            // Check if crouch was pressed
            if (_input.GetActionTriggered(crouchActionName)) {
                // Implement crouch logic
                Debug.Log("Crouching!");
            }
            
            // Check if crouch was released
            if (_input.GetActionReleased(crouchActionName)) {
                // Implement stand up logic
                Debug.Log("Standing up!");
            }
        }
        
        /// <summary>
        /// Allows runtime switching of input provider (e.g., switching from keyboard to gamepad)
        /// </summary>
        public void SetInputProvider(IInputProvider newInputProvider) {
            if (_input != null) {
                _input.Disable();
            }
            
            _input = newInputProvider;
            
            if (_input != null) {
                _input.Enable();
            }
        }
        
        /// <summary>
        /// Allows runtime switching of movement strategy
        /// </summary>
        public void SetMovementStrategy(ICharacterMover newMover) {
            _mover = newMover;
            _mover?.Initialize(transform);
        }
    }
}