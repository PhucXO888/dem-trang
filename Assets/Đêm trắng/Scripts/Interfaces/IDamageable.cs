/// <summary>
/// Hợp đồng chung cho mọi thực thể có thể nhận sát thương (An, NPC, công trình...).
/// AI & Combat Programmer chỉ cần gọi TakeDamage qua interface này,
/// không phụ thuộc trực tiếp vào class HealthSystem.
/// </summary>
public interface IDamageable
{
    bool IsDead { get; }
    float CurrentHealth { get; }
    float MaxHealth { get; }

    /// <summary>Gây sát thương. Bỏ qua nếu đã chết hoặc amount <= 0.</summary>
    void TakeDamage(float amount);

    /// <summary>Hồi máu. Không có tác dụng nếu đã chết (dùng Revive để hồi sinh).</summary>
    void Heal(float amount);
}
