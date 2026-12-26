using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Script test nhanh Save/Load trực tiếp trong Editor:
/// - F5: Chụp trạng thái An và lưu vào bộ nhớ tạm, in JSON ra Console.
/// - F9: Khôi phục An từ JSON đã chụp gần nhất.
/// Có thể xóa khi đã có Save System thật.
/// </summary>
public class DebugSaveTester : MonoBehaviour
{
    [Tooltip("Kéo GameObject An (có PlayerSaveHandler) vào đây.")]
    [SerializeField] private PlayerSaveHandler targetSaveHandler;

    private string _cachedJson;

    private void Update()
    {
        if (targetSaveHandler == null) return;
        if (Keyboard.current == null) return;

        if (Keyboard.current.f5Key.wasPressedThisFrame)
        {
            _cachedJson = targetSaveHandler.CaptureState();
            Debug.Log($"[ĐÊM TRẮNG] [F5 - LƯU] {targetSaveHandler.SaveId}\n{_cachedJson}");
        }

        if (Keyboard.current.f9Key.wasPressedThisFrame)
        {
            if (string.IsNullOrEmpty(_cachedJson))
            {
                Debug.LogWarning("[ĐÊM TRẮNG] [F9] Chưa có dữ liệu lưu. Nhấn F5 trước.");
                return;
            }

            targetSaveHandler.RestoreState(_cachedJson);
        }
    }
}