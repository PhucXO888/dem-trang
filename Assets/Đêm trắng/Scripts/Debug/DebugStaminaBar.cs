using UnityEngine;

/// <summary>
/// Thanh thể lực debug — vẽ trực tiếp lên màn hình bằng OnGUI.
/// Chỉ dùng để test trong giai đoạn đầu, UI thật sẽ làm ở Giai đoạn 6.
/// Gắn lên GameObject "An" hoặc "Game manager".
/// </summary>
public class DebugStaminaBar : MonoBehaviour
{
    [SerializeField] private StaminaSystem stamina;

    private void Awake()
    {
        if (stamina == null)
            stamina = FindFirstObjectByType<StaminaSystem>();
    }

    private void OnGUI()
    {
        if (stamina == null) return;

        float ratio = stamina.MaxStamina > 0f
            ? stamina.CurrentStamina / stamina.MaxStamina
            : 0f;

        // Khung nền
        Rect bg = new Rect(20, 20, 260, 26);
        GUI.color = new Color(0f, 0f, 0f, 0.6f);
        GUI.DrawTexture(bg, Texture2D.whiteTexture);

        // Phần thanh hiện tại
        Rect bar = new Rect(22, 22, 256 * ratio, 22);
        GUI.color = stamina.IsSprintLocked
            ? new Color(0.9f, 0.2f, 0.2f, 1f)   // đỏ khi bị khóa sprint
            : new Color(0.2f, 0.8f, 0.3f, 1f);  // xanh khi bình thường
        GUI.DrawTexture(bar, Texture2D.whiteTexture);

        // Chữ
        GUI.color = Color.white;
        string label = $"Stamina: {stamina.CurrentStamina:F0}/{stamina.MaxStamina:F0}";
        if (stamina.IsSprintLocked) label += "  [KHÓA - thả Shift]";
        GUI.Label(new Rect(24, 24, 260, 22), label);
    }
}
