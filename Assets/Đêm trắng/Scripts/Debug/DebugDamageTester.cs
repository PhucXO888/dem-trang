using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Công cụ test nhanh HP khi chưa có hệ thống chiến đấu:
/// T = nhận 20 sát thương, Y = hồi 20 máu, R = hồi sinh.
/// Gắn lên Game manager hoặc DebugPhaseLogger.
/// </summary>
public class DebugDamageTester : MonoBehaviour
{
    [SerializeField] private HealthSystem health;

    private void Awake()
    {
        if (health == null)
            health = FindFirstObjectByType<HealthSystem>();
    }

    private void Update()
    {
        if (health == null || Keyboard.current == null) return;

        if (Keyboard.current.tKey.wasPressedThisFrame)
            health.TakeDamage(20f);

        if (Keyboard.current.yKey.wasPressedThisFrame)
            health.Heal(20f);

        if (Keyboard.current.rKey.wasPressedThisFrame)
            health.Revive();
    }
}