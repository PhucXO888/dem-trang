using System;
using UnityEngine;

/// <summary>
/// Loại tài nguyên dùng chung toàn game (để UI, kinh tế, AI cùng hiểu).
/// Gameplay Design V2.0: 4 loại chính thức.
/// </summary>
public enum ResourceType
{
    Food,        // Lương thực
    Materials,   // Vật liệu xây dựng / sửa chữa
    Medicine,    // Thuốc men
    Energy       // Năng lượng điện
}

/// <summary>
/// Trung tâm sự kiện. Mọi hệ thống giao tiếp qua đây, KHÔNG gọi thẳng vào nhau.
/// Mỗi người: subscribe trong OnEnable, unsubscribe trong OnDisable.
/// </summary>
public static class EventBus
{
    // ---------- Pha ngày/đêm ----------
    public static event Action<GamePhase, GamePhase, int> PhaseChanged;
    public static event Action<GamePhase, float> PhaseTimerTick;

    public static void RaisePhaseChanged(GamePhase oldPhase, GamePhase newPhase, int dayNumber)
        => PhaseChanged?.Invoke(oldPhase, newPhase, dayNumber);

    public static void RaisePhaseTimerTick(GamePhase phase, float remaining)
        => PhaseTimerTick?.Invoke(phase, remaining);

    // ---------- Chỉ số của An (Vital Signs) ----------
    // LƯU Ý: EnergyChanged là chỉ số NĂNG LƯỢNG CỦA NHÂN VẬT AN.
    // KHÁC hoàn toàn với ResourceType.Energy (năng lượng điện của colony).
    public static event Action<float, float> HealthChanged;
    public static event Action<float, float> StaminaChanged;
    public static event Action<float, float> SanityChanged;
    public static event Action<float, float> EnergyChanged;

    public static void RaiseHealthChanged(float current, float max) => HealthChanged?.Invoke(current, max);
    public static void RaiseStaminaChanged(float current, float max) => StaminaChanged?.Invoke(current, max);
    public static void RaiseSanityChanged(float current, float max) => SanityChanged?.Invoke(current, max);
    public static void RaiseEnergyChanged(float current, float max) => EnergyChanged?.Invoke(current, max);

    // ---------- Sinh tử nhân vật ----------
    public static event Action PlayerDied;
    public static void RaisePlayerDied() => PlayerDied?.Invoke();

    // ---------- Tài nguyên colony ----------
    public static event Action<ResourceType, int, int> ResourceChanged;
    public static void RaiseResourceChanged(ResourceType type, int current, int max)
        => ResourceChanged?.Invoke(type, current, max);

    // ---------- Niềm tin ----------
    public static event Action<int> TrustChanged;
    public static void RaiseTrustChanged(int trust) => TrustChanged?.Invoke(trust);

    // ---------- Tạm dừng ----------
    public static event Action<bool> PauseChanged;
    public static void RaisePauseChanged(bool paused) => PauseChanged?.Invoke(paused);

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        PhaseChanged = null;
        PhaseTimerTick = null;
        HealthChanged = null;
        StaminaChanged = null;
        SanityChanged = null;
        EnergyChanged = null;
        PlayerDied = null;
        ResourceChanged = null;
        TrustChanged = null;
        PauseChanged = null;
    }
}