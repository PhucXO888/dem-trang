using UnityEngine;

/// <summary>
/// Máy trạng thái vòng lặp ngày/đêm — "cột sống" của game.
/// Tự động pause Time.timeScale ở pha chờ người chơi (Morning / Summary)
/// và khi nhân vật An chết. Phát EventBus.PauseChanged để UI/Audio bắt sự kiện.
/// Gắn lên GameObject rỗng tên "Game manager" trong Scene.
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

    /// <summary>True khi An đã chết và game đang tạm dừng chờ hồi sinh/tải lại.</summary>
    public bool IsPlayerDead { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;

        // Giữ GameManager xuyên scene: MainMenu -> Village -> Ending
        DontDestroyOnLoad(gameObject);
    }

    private void OnEnable()
    {
        EventBus.PlayerDied += HandlePlayerDied;
        EventBus.HealthChanged += HandleHealthChanged;
    }

    private void OnDisable()
    {
        EventBus.PlayerDied -= HandlePlayerDied;
        EventBus.HealthChanged -= HandleHealthChanged;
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
        IsPlayerDead = false;
        EnterPhase(GamePhase.Morning);
    }

    /// <summary>
    /// Chuyển sang pha kế tiếp. Chỉ cho phép khi đang ở pha chờ người chơi
    /// (PhaseTimeRemaining == 0) và An chưa chết.
    /// </summary>
    public void AdvancePhase()
    {
        if (!Started) return;
        if (IsPlayerDead) return;
        if (PhaseTimeRemaining > 0f) return;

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

        ApplyTimeScaleForCurrentState();
        EventBus.RaisePhaseChanged(old, next, CurrentDay);
    }

    /// <summary>
    /// Đồng bộ Time.timeScale và phát EventBus.PauseChanged theo trạng thái hiện tại:
    /// pause nếu đang ở Morning/Summary hoặc An đã chết.
    /// </summary>
    private void ApplyTimeScaleForCurrentState()
    {
        bool shouldPause = IsPausedScreen || IsPlayerDead;
        Time.timeScale = shouldPause ? 0f : 1f;
        EventBus.RaisePauseChanged(shouldPause);
    }

    private void HandlePlayerDied()
    {
        if (IsPlayerDead) return;

        IsPlayerDead = true;
        ApplyTimeScaleForCurrentState();
    }

    private void HandleHealthChanged(float current, float max)
    {
        // Nếu An vừa được hồi sinh (HP > 0) thì tự mở khóa game
        if (IsPlayerDead && current > 0f)
        {
            IsPlayerDead = false;
            ApplyTimeScaleForCurrentState();
        }
    }

    private void Update()
    {
        if (!Started) return;
        if (IsPlayerDead) return;
        if (PhaseTimeRemaining <= 0f) return; // pha chờ người chơi -> không đếm

        PhaseTimeRemaining -= Time.deltaTime;
        if (PhaseTimeRemaining < 0f) PhaseTimeRemaining = 0f;

        EventBus.RaisePhaseTimerTick(CurrentPhase, PhaseTimeRemaining);

        if (PhaseTimeRemaining <= 0f)
            AdvancePhase();
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
            // Tránh kẹt Editor/Game ở trạng thái pause khi Scene/Manager bị hủy
            Time.timeScale = 1f;
        }
    }
}