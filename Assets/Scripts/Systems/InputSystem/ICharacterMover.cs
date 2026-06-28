using UnityEngine;

namespace DoofusEscape.InputSystem{
    /// <summary>
    /// Interface for character movement strategies
    /// Allows different movement implementations (e.g., CharacterController, Rigidbody, etc.)
    /// </summary>
    public interface ICharacterMover {
        void Move(Vector2 inputDirection, float deltaTime);
        void Jump();
        void Initialize(Transform characterTransform);
        void SetCamera(Transform cameraTransform);
    }
}