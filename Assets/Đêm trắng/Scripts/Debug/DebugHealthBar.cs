using UnityEngine;

/// <summary>
/// Thanh máu debug vẽ bằng OnGUI, nằm ngay dưới thanh Stamina.
/// </summary>
public class DebugHealthBar : MonoBehaviour
{
    [SerializeField] private HealthSystem health;

    private void Awake()
    {
        if (health == null)
            health = FindFirstObjectByType<HealthSystem>();
    }

    private void OnGUI()
    {
        if (health == null) return;

        float ratio = health.MaxHealth > 0f
            ? health.CurrentHealth / health.MaxHealth
            : 0f;

        // Vị trí Y = 54 để nằm dưới thanh Stamina (Y = 20, cao 26)
        Rect bg = new Rect(20, 54, 260, 26);
        GUI.color = new Color(0f, 0f, 0f, 0.6f);
        GUI.DrawTexture(bg, Texture2D.whiteTexture);

        Rect bar = new Rect(22, 56, 256 * ratio, 22);
        GUI.color = health.IsDead
            ? new Color(0.5f, 0.5f, 0.5f, 1f)   // xám khi đã chết
            : new Color(0.85f, 0.2f, 0.2f, 1f); // đỏ khi còn sống
        GUI.DrawTexture(bar, Texture2D.whiteTexture);

        GUI.color = Color.white;
        string label = $"Health: {health.CurrentHealth:F0}/{health.MaxHealth:F0}";
        if (health.IsDead) label += "  [ĐÃ CHẾT - Nhấn R để hồi sinh]";
        GUI.Label(new Rect(24, 58, 260, 22), label);
    }
}