using UnityEngine;
using UnityEngine.InputSystem;

namespace DoofusEscape.InputSystem{    
    /// <summary>
    /// Input Provider for Gamepad
    /// </summary>
    public class GamepadInputProvider : MonoBehaviour, IInputProvider
    {
        [Header("Input Action Asset")]
        [SerializeField] private InputActionAsset inputActions;
        
        [Header("Action Map Names")]
        [SerializeField] private string actionMapName = "Player";
        
        [Header("Gamepad Settings")]
        [SerializeField] private float deadzone = 0.1f;
        [SerializeField] private bool applyDeadzoneToAllAxis = true;
        
        private InputActionMap _playerActionMap;
        
        private void Awake()
        {
            InitializeInputActions();
        }
        
        private void InitializeInputActions()
        {
            if (inputActions == null)
            {
                Debug.LogError("Input Action Asset is not assigned!");
                return;
            }
            
            _playerActionMap = inputActions.FindActionMap(actionMapName);
            
            if (_playerActionMap == null)
            {
                Debug.LogError($"Action map '{actionMapName}' not found!");
                return;
            }
        }
        
        /// <summary>
        /// Generic method to get any type of input value with optional deadzone
        /// </summary>
        public T GetActionValue<T>(string actionName) where T : struct
        {
            var action = _playerActionMap?.FindAction(actionName);
            
            if (action == null)
            {
                Debug.LogWarning($"Action '{actionName}' not found in action map '{actionMapName}'");
                return default;
            }
            
            T value = action.ReadValue<T>();
            
            // Apply deadzone for Vector2 inputs (analog sticks)
            if (applyDeadzoneToAllAxis && value is Vector2 vector2Value)
            {
                if (vector2Value.magnitude < deadzone)
                {
                    return (T)(object)Vector2.zero;
                }
                return (T)(object)vector2Value;
            }
            
            // Apply deadzone for float inputs (triggers)
            if (applyDeadzoneToAllAxis && value is float floatValue)
            {
                if (Mathf.Abs(floatValue) < deadzone)
                {
                    return (T)(object)0f;
                }
                return (T)(object)floatValue;
            }
            
            return value;
        }
        
        public bool GetActionTriggered(string actionName)
        {
            var action = _playerActionMap?.FindAction(actionName);
            
            if (action == null)
            {
                Debug.LogWarning($"Action '{actionName}' not found in action map '{actionMapName}'");
                return false;
            }
            
            return action.WasPressedThisFrame();
        }
        
        public bool GetActionHeld(string actionName)
        {
            var action = _playerActionMap?.FindAction(actionName);
            
            if (action == null)
            {
                Debug.LogWarning($"Action '{actionName}' not found in action map '{actionMapName}'");
                return false;
            }
            
            return action.IsPressed();
        }
        
        public bool GetActionReleased(string actionName)
        {
            var action = _playerActionMap?.FindAction(actionName);
            
            if (action == null)
            {
                Debug.LogWarning($"Action '{actionName}' not found in action map '{actionMapName}'");
                return false;
            }
            
            return action.WasReleasedThisFrame();
        }
        
        public void Enable()
        {
            _playerActionMap?.Enable();
        }
        
        public void Disable()
        {
            _playerActionMap?.Disable();
        }
        
        private void OnEnable()
        {
            Enable();
        }
        
        private void OnDisable()
        {
            Disable();
        }
    }
}