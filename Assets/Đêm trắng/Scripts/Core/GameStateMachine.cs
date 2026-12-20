using UnityEngine;

/// <summary>
/// Máy trạng thái vòng lặp ngày/đêm — "cột sống" của game.
/// Gắn lên GameObject rỗng tên "GameManager" trong Scene.
/// Người 1 (Gameplay Lead) sở hữu file này.
/// </summary>
public class GameStateMachine : MonoBehaviour
{
    public static GameStateMachine Instance { get; private set; }

    [Header("Thời lượng mỗi pha (giây). Để 0 = chờ người chơi bấm nút.")]
    [Tooltip("Sáng — Lập kế hoạch. 0 = chờ bấm 'Bắt đầu ngày'.")]
    [Min(0f)] public float morningDuration = 0f;

    [Tooltip("Ban ngày — Thực hiện.")]
    [Min(0f)] public float dayDuration = 180f;

    [Tooltip("Chiều tối — Chuẩn bị.")]
    [Min(0f)] public float duskDuration = 60f;

    [Tooltip("Ban đêm — Phòng thủ.")]
    [Min(0f)] public float nightDuration = 180f;

    [Tooltip("Sáng hôm sau — Tổng kết. 0 = chờ bấm 'Sang ngày mới'.")]
    [Min(0f)] public float summaryDuration = 0f;

    [Header("Tự chạy khi bấm Play (để test nhanh). Tắt khi đã có Intro.")]
    public bool autoStart = true;

    public GamePhase CurrentPhase { get; private set; } = GamePhase.Morning;
    public float PhaseTimeRemaining { get; private set; }
    public int CurrentDay { get; private set; } = 1;
    public bool Started { get; private set; }

    /// <summary>True khi đang ở màn hình tạm dừng (Lập kế hoạch / Tổng kết).</summary>
    public bool IsPausedScreen => CurrentPhase == GamePhase.Morning || CurrentPhase == GamePhase.Summary;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    private void Start()
    {
        if (autoStart) StartGame();
    }

    /// <summary>Bắt đầu ngày 1. Gọi từ Intro/Scene chính (hoặc autoStart).</summary>
    public void StartGame()
    {
        Started = true;
        CurrentDay = 1;
        EnterPhase(GamePhase.Morning);
    }

    /// <summary>Chuyển sang pha kế tiếp. Dùng cho màn hình chờ người chơi bấm nút.</summary>
    public void AdvancePhase()
    {
        if (!Started) return;

        if (CurrentPhase == GamePhase.Summary) CurrentDay++;

        EnterPhase(NextPhase(CurrentPhase));
    }

    private static GamePhase NextPhase(GamePhase p)
    {
        switch (p)
        {
            case GamePhase.Morning: return GamePhase.Day;
            case GamePhase.Day:     return GamePhase.Dusk;
            case GamePhase.Dusk:    return GamePhase.Night;
            case GamePhase.Night:   return GamePhase.Summary;
            default:                return GamePhase.Morning;
        }
    }

    private float DurationOf(GamePhase p)
    {
        switch (p)
        {
            case GamePhase.Morning: return morningDuration;
            case GamePhase.Day:     return dayDuration;
            case GamePhase.Dusk:    return duskDuration;
            case GamePhase.Night:   return nightDuration;
            case GamePhase.Summary: return summaryDuration;
            default:                return 0f;
        }
    }

    private void EnterPhase(GamePhase next)
    {
        var old = CurrentPhase;
        CurrentPhase = next;
        PhaseTimeRemaining = DurationOf(next);

        EventBus.RaisePhaseChanged(old, next, CurrentDay);
    }

    private void Update()
    {
        if (!Started) return;
        if (PhaseTimeRemaining <= 0f) return; // pha chờ người chơi -> không đếm

        PhaseTimeRemaining -= Time.deltaTime;
        if (PhaseTimeRemaining < 0f) PhaseTimeRemaining = 0f;

        EventBus.RaisePhaseTimerTick(CurrentPhase, PhaseTimeRemaining);

        if (PhaseTimeRemaining <= 0f)
            AdvancePhase();
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }
}
