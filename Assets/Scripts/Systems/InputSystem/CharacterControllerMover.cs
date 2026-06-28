using UnityEngine;


namespace DoofusEscape.InputSystem{    
    /// <summary>
    /// Concrete implementation of ICharacterMover using Unity's CharacterController
    /// Handles physics-based movement and jumping
    /// </summary>
    [System.Serializable]
    public class CharacterControllerMover : ICharacterMover {
        [Header("Movement Settings")]
        [SerializeField] private float moveSpeed = 5f;
        [SerializeField] private float rotationSpeed = 10f;
        [SerializeField] private float jumpForce = 5f;
        [SerializeField] private float gravity = -9.81f;
        
        [Header("Ground Check")]
        [SerializeField] private float groundCheckDistance = 0.2f;
        [SerializeField] private LayerMask groundLayer;
        
        private Transform _cameraTransform;
        private Transform _characterTransform;
        private CharacterController _controller;
        private Vector3 _velocity;
        private bool _isGrounded;
        
        public float MoveSpeed 
        { 
            get => moveSpeed; 
            set => moveSpeed = value; 
        }
        
        public float JumpForce 
        { 
            get => jumpForce; 
            set => jumpForce = value; 
        }
        
        public float Gravity 
        { 
            get => gravity; 
            set => gravity = value; 
        }
        
        public void Initialize(Transform characterTransform)
        {
            _characterTransform = characterTransform;
            _controller = characterTransform.GetComponent<CharacterController>();
            
            if (_controller == null)
            {
                Debug.LogError("CharacterController component not found on the character!");
            }
        }

        public void SetCamera(Transform cameraTransform){
            _cameraTransform = cameraTransform;
        }
        
        public void Move(Vector2 inputDirection, float deltaTime) {
            if (_controller == null) return;
            
            // Ground check
            Vector3 groundCheckPos = _characterTransform.position + 
                                    new Vector3(0, _controller.center.y - _controller.height/2 + 0.1f, 0);
            _isGrounded = Physics.CheckSphere(groundCheckPos, groundCheckDistance, groundLayer);
            
            if (_isGrounded && _velocity.y < 0)
            {
                _velocity.y = -2f;
            }
            
            // Calculate movement relative to camera
            Vector3 moveDirection;
            
            if (_cameraTransform != null)
            {
                // Get camera's forward and right (flatten Y to keep movement on ground plane)
                Vector3 cameraForward = _cameraTransform.forward;
                cameraForward.y = 0;
                cameraForward.Normalize();
                
                Vector3 cameraRight = _cameraTransform.right;
                cameraRight.y = 0;
                cameraRight.Normalize();
                
                // Calculate movement direction relative to camera
                moveDirection = cameraRight * inputDirection.x + cameraForward * inputDirection.y;
            }
            else
            {
                // Fallback to world space if no camera
                moveDirection = new Vector3(inputDirection.x, 0, inputDirection.y);
            }
            
            // Rotate character to face movement direction
            if (moveDirection.magnitude > 0.1f)
            {
                Quaternion targetRotation = Quaternion.LookRotation(moveDirection);
                _characterTransform.rotation = Quaternion.Slerp(
                    _characterTransform.rotation,
                    targetRotation,
                    rotationSpeed * deltaTime
                );
            }
            
            // Move the character
            _controller.Move(moveDirection * moveSpeed * deltaTime);
            
            // Apply gravity
            _velocity.y += gravity * deltaTime;
            _controller.Move(_velocity * deltaTime);
        }
        
        public void Jump()
        {
            if (_isGrounded)
            {
                _velocity.y = Mathf.Sqrt(jumpForce * -2f * gravity);
            }
        }
    }
}