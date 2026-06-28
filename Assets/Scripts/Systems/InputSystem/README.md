# Modular Character Controller System (Generic Input Approach)

A Unity character controller implementation following SOLID principles and design patterns for maximum modularity and maintainability. **Now with a fully generic input system - add any action without modifying the interface!**

## Architecture Overview

### SOLID Principles Implementation

1. **Single Responsibility Principle (SRP)**
   - `IInputProvider`: Only handles generic input reading
   - `ICharacterMover`: Only handles movement logic
   - `PlayerCharacterController`: Only coordinates between input and movement

2. **Open/Closed Principle (OCP)**
   - System is open for extension (add unlimited actions) but closed for modification
   - **NEW**: Add any input action without changing the `IInputProvider` interface!

3. **Liskov Substitution Principle (LSP)**
   - Any `IInputProvider` implementation can replace another
   - Any `ICharacterMover` implementation can replace another

4. **Interface Segregation Principle (ISP)**
   - Focused interfaces with only necessary methods
   - No client is forced to depend on methods it doesn't use

5. **Dependency Inversion Principle (DIP)**
   - High-level `PlayerCharacterController` depends on abstractions (`IInputProvider`, `ICharacterMover`)
   - Not dependent on concrete implementations

### Design Patterns Used

- **Strategy Pattern**: Different movement and input strategies can be swapped at runtime
- **Dependency Injection**: Dependencies are injected through serialized fields
- **Interface-Based Design**: All core functionality accessed through interfaces
- **Generic Programming**: Type-safe input reading for any value type

## What's New: Generic Input Approach

### The Problem We Solved

✅ **New Interface** (Add unlimited actions without changes):
```csharp
public interface IInputProvider
{
    T GetActionValue<T>(string actionName) where T : struct;
    bool GetActionTriggered(string actionName);
    bool GetActionHeld(string actionName);
    bool GetActionReleased(string actionName);
}
```

### Benefits

✅ **Unlimited Actions**: Add jump, sprint, crouch, attack, reload, etc. without interface changes
✅ **Type-Safe**: Generic method supports Vector2, Vector3, float, Quaternion, etc.
✅ **Flexible**: Handle buttons, axes, and composite inputs uniformly
✅ **Clean**: No code modification needed when adding new actions
✅ **Maintainable**: Use `InputActions` constants to avoid string typos

## File Structure

```
├── IInputProvider.cs                  # Generic interface for input providers
├── ICharacterMover.cs                 # Interface for movement strategies
├── InputActionProvider.cs             # Keyboard/Mouse input implementation
├── GamepadInputProvider.cs            # Gamepad/Joystick input implementation
├── CharacterControllerMover.cs        # CharacterController-based movement
├── PlayerCharacterController.cs       # Main orchestrator component
├── InputActions.cs                    # Constants for action names (NEW!)
├── AdvancedCharacterController.cs     # Example with multiple actions (NEW!)
└── README.md                          # This file
```

## Setup Instructions

### 1. Create Input Actions Asset

1. Right-click in Project window → Create → Input Actions
2. Name it "PlayerInputActions"
3. Create an Action Map called "Player"
4. Add these actions (you can add as many as you want!):
   
   **Basic Actions:**
   - **Move** (Value, Vector2)
     - Add binding: WASD (Keyboard) as 2D Vector Composite
       - Up: W, Down: S, Left: A, Right: D
   - **Jump** (Button)
     - Add binding: Space (Keyboard)
   
   **Advanced Actions (Optional):**
   - **Sprint** (Button) → Left Shift
   - **Crouch** (Button) → C or Left Ctrl
   - **Attack** (Button) → Left Mouse Button
   - **Interact** (Button) → E
   - **Look** (Value, Vector2) → Mouse Delta or Right Stick
   - **Aim** (Value, float) → Right Mouse Button

5. For gamepad support, add bindings:
   - **Move**: Left Stick [Gamepad]
   - **Look**: Right Stick [Gamepad]
   - **Jump**: South Button [Gamepad]
   - **Sprint**: Left Stick Press [Gamepad]
   - etc.

6. Save the asset

### 2. Setup Character GameObject

1. Create a Capsule GameObject (or your character model)
2. Add `CharacterController` component
3. Add `InputActionProvider` component
4. Add `PlayerCharacterController` component (or `AdvancedCharacterController` for more examples)

### 3. Configure Components

**InputActionProvider:**
- Assign your Input Actions asset to "Input Actions" field
- Action Map Name: "Player"
- That's it! No need to configure individual action names

**PlayerCharacterController:**
- Assign the `InputActionProvider` component to "Input Provider" field
- Configure action names (or use defaults):
  - Move Action Name: "Move"
  - Jump Action Name: "Jump"
  - Sprint Action Name: "Sprint" (optional)
  - Crouch Action Name: "Crouch" (optional)
- Configure movement settings in Character Mover section

### 4. Setup Ground Layer

1. Create a new Layer called "Ground"
2. Assign this layer to your ground objects
3. In `PlayerCharacterController`, set Ground Layer to "Ground"

## Usage Examples

### Basic Movement and Jump

```csharp
void Update()
{
    // Get movement as Vector2
    Vector2 movement = _input.GetActionValue<Vector2>("Move");
    _mover.Move(movement, Time.deltaTime);
    
    // Check if jump button was pressed this frame
    if (_input.GetActionTriggered("Jump"))
    {
        _mover.Jump();
    }
}
```

### Using Action Constants (Recommended)

```csharp
// Use constants instead of strings to avoid typos
void Update()
{
    Vector2 movement = _input.GetActionValue<Vector2>(InputActions.MOVE);
    
    if (_input.GetActionTriggered(InputActions.JUMP))
        Jump();
    
    if (_input.GetActionHeld(InputActions.SPRINT))
        Sprint();
    
    if (_input.GetActionTriggered(InputActions.ATTACK))
        Attack();
}
```

### Different Input Types

```csharp
// Vector2 - Movement, Camera Look
Vector2 moveInput = _input.GetActionValue<Vector2>(InputActions.MOVE);
Vector2 lookInput = _input.GetActionValue<Vector2>(InputActions.LOOK);

// Float - Analog triggers, zoom
float aimValue = _input.GetActionValue<float>(InputActions.AIM);
float zoomValue = _input.GetActionValue<float>(InputActions.CAMERA_ZOOM);

// Vector3 - 3D movement (if needed)
Vector3 move3D = _input.GetActionValue<Vector3>("Move3D");

// Button States
bool jumpPressed = _input.GetActionTriggered(InputActions.JUMP);    // This frame
bool sprintHeld = _input.GetActionHeld(InputActions.SPRINT);         // Continuous
bool crouchReleased = _input.GetActionReleased(InputActions.CROUCH); // Released
```

### Adding New Actions (So Easy!)

1. Add action to Input Actions Asset
2. Add constant to `InputActions.cs`:
   ```csharp
   public const string RELOAD = "Reload";
   ```
3. Use it immediately:
   ```csharp
   if (_input.GetActionTriggered(InputActions.RELOAD))
       Reload();
   ```

**No interface changes needed!** ✨

### Switching Input at Runtime

```csharp
// Switch from keyboard to gamepad
GamepadInputProvider gamepadInput = gameObject.AddComponent<GamepadInputProvider>();
playerController.SetInputProvider(gamepadInput);
```

### Creating Custom Input Provider

```csharp
public class CustomInputProvider : MonoBehaviour, IInputProvider
{
    public T GetActionValue<T>(string actionName) where T : struct
    {
        // Your custom input logic
        if (actionName == "Move" && typeof(T) == typeof(Vector2))
        {
            return (T)(object)new Vector2(customX, customY);
        }
        return default;
    }
    
    public bool GetActionTriggered(string actionName)
    {
        // Your custom trigger detection
        return customCondition;
    }
    
    public bool GetActionHeld(string actionName) { /* ... */ }
    public bool GetActionReleased(string actionName) { /* ... */ }
    public void Enable() { /* ... */ }
    public void Disable() { /* ... */ }
}
```

## Rebinding Support

Unity Input System provides **built-in rebinding** that works perfectly with our generic approach:

```csharp
public void RebindKey(string actionName, int bindingIndex)
{
    var action = inputActions.FindAction(actionName);
    action.Disable();
    
    action.PerformInteractiveRebinding(bindingIndex)
        .OnComplete(operation =>
        {
            action.Enable();
            operation.Dispose();
            
            // Save rebinding
            string rebinds = inputActions.SaveBindingOverridesAsJson();
            PlayerPrefs.SetString("InputRebinds", rebinds);
        })
        .Start();
}
```

**No code changes needed** - the generic interface automatically works with rebinding!

## Key Benefits

✅ **Unlimited actions**: Add any action without modifying interfaces
✅ **Type-safe**: Generic methods with compile-time type checking
✅ **Easy keybinding changes**: Just modify the Input Actions asset
✅ **Easy device switching**: Swap input provider component
✅ **Built-in rebinding**: Unity Input System handles it automatically
✅ **Testable**: Interfaces allow for easy unit testing with mocks
✅ **Maintainable**: Clear separation of concerns
✅ **Reusable**: Components can be reused across different projects

## Advanced Example

See `AdvancedCharacterController.cs` for a complete example showing:
- Movement with sprint/crouch modifiers
- Combat actions (attack, block, aim)
- Interaction system (pickup, drop, use)
- UI controls (pause, inventory, map)
- Camera controls (look, zoom)

All without modifying `IInputProvider`! 🎉

## Input System Package

Make sure you have the Input System package installed:
1. Window → Package Manager
2. Find "Input System"
3. Click Install
4. When prompted, allow Unity to restart

## Notes

- The system uses Unity's new Input System (not the legacy Input Manager)
- CharacterController component is required on the character GameObject
- Use `InputActions` constants instead of strings to avoid typos
- The generic approach supports any struct type (Vector2, Vector3, float, Quaternion, etc.)
- All serializable fields are exposed in the Inspector for easy tweaking