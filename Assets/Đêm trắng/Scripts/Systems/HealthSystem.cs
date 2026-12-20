using UnityEngine;

/// <summary>
/// Quản lý máu (HP) cho một thực thể (An, NPC, công trình...).
/// Triển khai IDamageable để AI & Combat gọi sát thương.
/// Phát EventBus.HealthChanged mỗi khi HP thay đổi và EventBus.PlayerDied khi chết.
/// </summary>
public class HealthSystem : MonoBehaviour, IDamageable
{
    [Header("Máu")]
    [Tooltip("Máu tối đa.")]
    [Min(1f)][SerializeField] private float maxHealth = 100f;

    [Tooltip("Máu hiện tại. Có thể xem trong Inspector khi Play.")]
    [SerializeField] private float currentHealth = 100f;

    public bool IsDead => currentHealth <= 0f;
    public float CurrentHealth => currentHealth;
    public float MaxHealth => maxHealth;

    private void Awake()
    {
        if (maxHealth < 1f) maxHealth = 100f;
        currentHealth = Mathf.Clamp(currentHealth, 0f, maxHealth);
    }

    private void Start()
    {
        EventBus.RaiseHealthChanged(currentHealth, maxHealth);
    }

    /// <summary>Gây sát thương. Bỏ qua nếu đã chết hoặc amount <= 0.</summary>
    public void TakeDamage(float amount)
    {
        if (IsDead || amount <= 0f) return;

        float newValue = Mathf.Max(0f, currentHealth - amount);
        ApplyValue(newValue);

        if (IsDead)
            EventBus.RaisePlayerDied();
    }

    /// <summary>Hồi máu. Không có tác dụng nếu đã chết.</summary>
    public void Heal(float amount)
    {
        if (IsDead || amount <= 0f) return;

        float newValue = Mathf.Min(maxHealth, currentHealth + amount);
        ApplyValue(newValue);
    }

    /// <summary>Hồi sinh (dùng cho checkpoint / Save System).</summary>
    public void Revive(float healthAmount = -1f)
    {
        float value = healthAmount < 0f ? maxHealth : Mathf.Clamp(healthAmount, 1f, maxHealth);
        ApplyValue(value);
    }

    /// <summary>Đặt trực tiếp HP (dùng cho Save System).</summary>
    public void SetCurrent(float value)
    {
        ApplyValue(Mathf.Clamp(value, 0f, maxHealth));
    }

    private void ApplyValue(float newValue)
    {
        newValue = Mathf.Clamp(newValue, 0f, maxHealth);
        if (Mathf.Approximately(newValue, currentHealth)) return;

        currentHealth = newValue;
        EventBus.RaiseHealthChanged(currentHealth, maxHealth);
    }

    private void OnValidate()
    {
        if (maxHealth < 1f) maxHealth = 1f;
        currentHealth = Mathf.Clamp(currentHealth, 0f, maxHealth);
    }
}