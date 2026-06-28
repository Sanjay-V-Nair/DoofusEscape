namespace DoofusEscape.InputSystem{    
    /// <summary>
    /// Centralized constants for all input action names
    /// Usage: _input.GetActionValue<Vector2>(InputActions.MOVE);
    /// </summary>
    public static class InputActions{
        // Core Movement Actions
        public const string MOVE = "Move";
        public const string LOOK = "Look";
        public const string JUMP = "Jump";
        
        // Advanced Movement
        public const string SPRINT = "Sprint";
        public const string CROUCH = "Crouch";
        public const string SLIDE = "Slide";
        public const string DASH = "Dash";
        
        // Combat Actions
        public const string ATTACK = "Attack";
        public const string HEAVY_ATTACK = "HeavyAttack";
        public const string BLOCK = "Block";
        public const string PARRY = "Parry";
        
        // Interaction
        public const string INTERACT = "Interact";
        public const string USE = "Use";
        public const string PICKUP = "Pickup";
        public const string DROP = "Drop";
        
        // UI/Menu
        public const string PAUSE = "Pause";
        public const string INVENTORY = "Inventory";
        public const string MAP = "Map";
        
        // Vehicle/Mounted Controls (if needed)
        public const string ACCELERATE = "Accelerate";
        public const string BRAKE = "Brake";
        public const string STEER = "Steer";
        
        // Weapon/Tool Actions
        public const string RELOAD = "Reload";
        public const string AIM = "Aim";
        public const string SWITCH_WEAPON = "SwitchWeapon";
        
        // Camera Controls
        public const string CAMERA_ZOOM = "CameraZoom";
        public const string TOGGLE_CAMERA = "ToggleCamera";
        
        // Additional Actions - Add as needed
        // Simply add new constants here when you add actions to your Input Action Asset
    }
}