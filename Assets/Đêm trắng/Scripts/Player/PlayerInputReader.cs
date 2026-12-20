using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Đọc input của nhân vật An từ Input System mới.
/// Chỉ chịu trách nhiệm đọc input — KHÔNG di chuyển, KHÔNG xử lý physics.
/// </summary>
public class PlayerInputReader : MonoBehaviour
{
    private InputAction _moveAction;
    private InputAction _sprintAction;
    private InputAction _interactAction;

    public Vector2 MoveInput => _moveAction != null ? _moveAction.ReadValue<Vector2>() : Vector2.zero;

    public bool SprintHeld => _sprintAction != null && _sprintAction.IsPressed();

    /// <summary>
    /// True trong đúng frame phím E được nhấn xuống.
    /// Dùng WasPressedThisFrame() để tránh bị kích hoạt lặp khi giữ phím.
    /// </summary>
    public bool InteractPressed => _interactAction != null && _interactAction.WasPressedThisFrame();

    private void Awake()
    {
        _moveAction = new InputAction("Move", InputActionType.Value, expectedControlType: "Vector2");
        _moveAction.AddCompositeBinding("2DVector")
            .With("Up",    "<Keyboard>/w")
            .With("Down",  "<Keyboard>/s")
            .With("Left",  "<Keyboard>/a")
            .With("Right", "<Keyboard>/d");

        _sprintAction = new InputAction("Sprint", InputActionType.Button);
        _sprintAction.AddBinding("<Keyboard>/leftShift");
        _sprintAction.AddBinding("<Keyboard>/rightShift");

        _interactAction = new InputAction("Interact", InputActionType.Button);
        _interactAction.AddBinding("<Keyboard>/e");
    }

    private void OnEnable()
    {
        _moveAction?.Enable();
        _sprintAction?.Enable();
        _interactAction?.Enable();
    }

    private void OnDisable()
    {
        _moveAction?.Disable();
        _sprintAction?.Disable();
        _interactAction?.Disable();
    }

    private void OnDestroy()
    {
        _moveAction?.Dispose();
        _sprintAction?.Dispose();
        _interactAction?.Dispose();
    }
}