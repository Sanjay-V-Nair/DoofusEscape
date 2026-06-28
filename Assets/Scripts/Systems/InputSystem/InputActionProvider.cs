using UnityEngine;
using UnityEngine.InputSystem;

namespace DoofusEscape.InputSystem {    
    /// <summary>
    /// Handles any input type through a generic interface
    /// Class to inherit for making any input provider
    /// </summary>
    public class InputActionProvider : MonoBehaviour, IInputProvider
    {
        [Header("Input Action Asset")]
        [SerializeField] private InputActionAsset inputActions;
        
        [Header("Action Map Names")]
        [SerializeField] private string actionMapName = "Player";
        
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
        /// Generic method to get any type of input value (Vector2, Vector3, float, etc.)
        /// </summary>
        public T GetActionValue<T>(string actionName) where T : struct
        {
            var action = _playerActionMap?.FindAction(actionName);
            
            if (action == null)
            {
                Debug.LogWarning($"Action '{actionName}' not found in action map '{actionMapName}'");
                return default;
            }
            
            return action.ReadValue<T>();
        }
        
        /// <summary>
        /// Check if an action was triggered this frame (button pressed)
        /// </summary>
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
        
        /// <summary>
        /// Check if an action is currently being held
        /// </summary>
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
        
        /// <summary>
        /// Check if an action was released this frame (button released)
        /// </summary>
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