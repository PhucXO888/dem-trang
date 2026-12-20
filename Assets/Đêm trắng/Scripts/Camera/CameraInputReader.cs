using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Đọc input dành riêng cho Camera (hiện tại: zoom bằng con lăn chuột).
/// Tách khỏi CameraController để sau này có thể thay nguồn input
/// (bàn phím, UI button, gamepad) mà không sửa logic camera.
/// </summary>
public class CameraInputReader : MonoBehaviour
{
    private InputAction _scrollAction;

    /// <summary>
    /// Giá trị zoom input trong frame hiện tại:
    /// > 0 = cuộn lên (zoom in, lại gần), < 0 = cuộn xuống (zoom out, ra xa), 0 = không cuộn.
    /// Đã chuẩn hóa về [-1, 1] để không phụ thuộc độ nhạy con lăn chuột.
    /// </summary>
    public float ZoomDelta
    {
        get
        {
            if (_scrollAction == null) return 0f;

            Vector2 scroll = _scrollAction.ReadValue<Vector2>();
            if (scroll.y > 0.01f) return 1f;
            if (scroll.y < -0.01f) return -1f;
            return 0f;
        }
    }

    private void Awake()
    {
        // Action đọc giá trị cuộn chuột 2D
        _scrollAction = new InputAction("Scroll", InputActionType.Value, expectedControlType: "Vector2");
        _scrollAction.AddBinding("<Mouse>/scroll");
    }

    private void OnEnable()
    {
        _scrollAction?.Enable();
    }

    private void OnDisable()
    {
        _scrollAction?.Disable();
    }

    private void OnDestroy()
    {
        _scrollAction?.Dispose();
    }
}
