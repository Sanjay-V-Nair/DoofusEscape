namespace DoofusEscape.InputSystem{    
    /// <summary>
    /// Generic interface for input providers
    /// </summary>
    public interface IInputProvider
    {
        /// <summary>
        /// Get the value of any action that returns a structured type (Vector2, float, etc.)
        /// </summary>
        /// <typeparam name="T">The value type (Vector2, Vector3, float, etc.)</typeparam>
        T GetActionValue<T>(string actionName) where T : struct;
        
        /// <summary>
        /// Check if a button/action was pressed this frame (down edge)
        /// </summary>
        bool GetActionTriggered(string actionName);
        
        /// <summary>
        /// Check if a button/action is currently being held
        /// </summary>
        bool GetActionHeld(string actionName);
        
        /// <summary>
        /// Check if a button/action was released this frame (up edge)
        /// </summary>
        bool GetActionReleased(string actionName);
        
        /// <summary>
        /// Enable input processing
        /// </summary>
        void Enable();
        
        /// <summary>
        /// Disable input processing
        /// </summary>
        void Disable();
    }
}