using System;
using UnityEngine;

public enum ResourceType
{
    Food,
    Materials,
    Medicine,
    Energy
}

public static class EventBus
{
    // ---------- Pha ngày/đêm ----------
    public static event Action<GamePhase, GamePhase, int> PhaseChanged;
    public static event Action<GamePhase, float> PhaseTimerTick;

    public static void RaisePhaseChanged(GamePhase oldPhase, GamePhase newPhase, int dayNumber)
        => PhaseChanged?.Invoke(oldPhase, newPhase, dayNumber);

    public static void RaisePhaseTimerTick(GamePhase phase, float remaining)
        => PhaseTimerTick?.Invoke(phase, remaining);

    // ---------- Chỉ số của An ----------
    public static event Action<float, float> HealthChanged;
    public static event Action<float, float> StaminaChanged;
    public static event Action<float, float> SanityChanged;
    public static event Action<float, float> EnergyChanged;

    public static void RaiseHealthChanged(float current, float max)  => HealthChanged?.Invoke(current, max);
    public static void RaiseStaminaChanged(float current, float max) => StaminaChanged?.Invoke(current, max);
    public static void RaiseSanityChanged(float current, float max)  => SanityChanged?.Invoke(current, max);
    public static void RaiseEnergyChanged(float current, float max)  => EnergyChanged?.Invoke(current, max);

    // ---------- Trạng thái chết ----------
    public static event Action PlayerDied;
    public static void RaisePlayerDied() => PlayerDied?.Invoke();

    // ---------- Tương tác ----------
    // isActive = true: hiện prompt với nội dung prompt; false: ẩn prompt.
    public static event Action<bool, string> InteractionPromptChanged;
    public static void RaiseInteractionPromptChanged(bool isActive, string prompt)
        => InteractionPromptChanged?.Invoke(isActive, prompt);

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
        InteractionPromptChanged = null;
        ResourceChanged = null;
        TrustChanged = null;
        PauseChanged = null;
    }
}