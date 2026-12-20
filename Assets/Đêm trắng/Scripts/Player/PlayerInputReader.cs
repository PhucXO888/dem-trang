using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Đọc input của nhân vật An từ Input System mới.
/// Chỉ chịu trách nhiệm đọc input — KHÔNG di chuyển, KHÔNG xử lý physics.
/// PlayerController sẽ đọc dữ liệu từ đây qua property.
/// </summary>
public class PlayerInputReader : MonoBehaviour
{
    // Các action được tạo động trong code — không cần file .inputactions
    private InputAction _moveAction;
    private InputAction _sprintAction;

    /// <summary>
    /// Vector đầu vào: X = trái/phải (A/D), Y = xuống/lên (S/W).
    /// Giá trị trong [-1, 1] cho mỗi trục.
    /// </summary>
    public Vector2 MoveInput => _moveAction != null ? _moveAction.ReadValue<Vector2>() : Vector2.zero;

    /// <summary>
    /// True khi phím Shift đang được giữ.
    /// </summary>
    public bool SprintHeld => _sprintAction != null && _sprintAction.IsPressed();

    private void Awake()
    {
        // Action "Move" — composite WASD tạo thành Vector2 (W = Up, S = Down, A = Left, D = Right)
        _moveAction = new InputAction("Move", InputActionType.Value, expectedControlType: "Vector2");
        _moveAction.AddCompositeBinding("2DVector")
            .With("Up", "<Keyboard>/w")
            .With("Down", "<Keyboard>/s")
            .With("Left", "<Keyboard>/a")
            .With("Right", "<Keyboard>/d");

        // Action "Sprint" — phím Shift trái hoặc phải
        _sprintAction = new InputAction("Sprint", InputActionType.Button);
        _sprintAction.AddBinding("<Keyboard>/leftShift");
        _sprintAction.AddBinding("<Keyboard>/rightShift");
    }

    private void OnEnable()
    {
        _moveAction?.Enable();
        _sprintAction?.Enable();
    }

    private void OnDisable()
    {
        _moveAction?.Disable();
        _sprintAction?.Disable();
    }

    private void OnDestroy()
    {
        // Dispose để giải phóng native memory của Input System
        _moveAction?.Dispose();
        _sprintAction?.Dispose();
    }
}