using UnityEngine;

/// <summary>
/// Quản lý thể lực (Stamina) của nhân vật An.
/// Hỗ trợ cả luồng điều khiển cũ (Tick) và luồng hiện tại
/// (NotifySprintHeld + DrainForSprint + IsSprintLocked) để tương thích với
/// PlayerController, DebugStaminaBar và PlayerSaveHandler.
/// </summary>
public class StaminaSystem : MonoBehaviour
{
    [Header("Giá trị cơ bản")]
    [Tooltip("Thể lực tối đa.")]
    [Min(1f)]
    [SerializeField] private float maxStamina = 100f;

    [Header("Tiêu hao khi chạy nhanh")]
    [Tooltip("Lượng Stamina tiêu hao mỗi giây khi đang chạy nhanh (Shift).")]
    [Min(0f)]
    [SerializeField] private float sprintCostPerSecond = 15f;

    [Header("Hồi phục")]
    [Tooltip("Lượng Stamina hồi mỗi giây khi không chạy.")]
    [Min(0f)]
    [SerializeField] private float regenPerSecond = 20f;

    [Tooltip("Thời gian chờ (giây) sau khi ngừng chạy trước khi bắt đầu hồi Stamina.")]
    [Min(0f)]
    [SerializeField] private float regenDelay = 1f;

    [Header("Cơ chế kiệt sức")]
    [Tooltip("Khi Stamina về 0, phải hồi tới ngưỡng này mới được chạy tiếp.")]
    [Min(0f)]
    [SerializeField] private float exhaustedRecoveryThreshold = 15f;

    // Trạng thái runtime
    private float _currentStamina;
    private float _regenDelayTimer;
    private bool _isSprintLocked;
    private bool _isSprintHeld;

    /// <summary>Stamina hiện tại.</summary>
    public float CurrentStamina => _currentStamina;

    /// <summary>Stamina tối đa.</summary>
    public float MaxStamina => maxStamina;

    /// <summary>Tỷ lệ Stamina hiện tại trong khoảng 0..1 (tiện cho UI progress bar).</summary>
    public float NormalizedStamina => maxStamina > 0f ? Mathf.Clamp01(_currentStamina / maxStamina) : 0f;

    /// <summary>True nếu đang bị khóa chạy nhanh do kiệt sức.</summary>
    public bool IsSprintLocked => _isSprintLocked;

    /// <summary>Tương thích với code cũ: kiểm tra có thể chạy nhanh hay không.</summary>
    public bool CanSprint => !_isSprintLocked && _currentStamina > 0f;

    /// <summary>Tương thích với code cũ: trạng thái kiệt sức.</summary>
    public bool IsExhausted => _isSprintLocked;

    private void Awake()
    {
        _currentStamina = maxStamina;
        _regenDelayTimer = 0f;
        _isSprintLocked = false;
        _isSprintHeld = false;
    }

    private void Start()
    {
        RaiseStaminaChanged();
    }

    private void Update()
    {
        // Hồi phục Stamina theo thời gian khi không giữ chạy nhanh
        if (_isSprintHeld) return;

        if (_regenDelayTimer > 0f)
        {
            _regenDelayTimer -= Time.deltaTime;
            return;
        }

        if (_currentStamina < maxStamina)
        {
            float before = _currentStamina;
            _currentStamina = Mathf.Min(maxStamina, _currentStamina + regenPerSecond * Time.deltaTime);

            if (_isSprintLocked && _currentStamina >= exhaustedRecoveryThreshold)
                _isSprintLocked = false;

            if (!Mathf.Approximately(before, _currentStamina))
                RaiseStaminaChanged();
        }
    }

    /// <summary>
    /// Được PlayerController gọi mỗi frame để báo trạng thái giữ phím chạy nhanh (Shift).
    /// </summary>
    public void NotifySprintHeld(bool sprintHeld = true)
    {
        // Khi vừa nhả phím Shift thì bắt đầu tính thời gian chờ hồi Stamina
        if (_isSprintHeld && !sprintHeld)
        {
            _regenDelayTimer = regenDelay;
        }

        _isSprintHeld = sprintHeld;
    }

    /// <summary>
    /// Trừ Stamina khi đang chạy nhanh.
    /// Trả về true nếu vẫn còn Stamina để tiếp tục chạy, false nếu đã cạn/khóa.
    /// </summary>
    public bool DrainForSprint(float deltaTime = -1f)
    {
        if (deltaTime < 0f) deltaTime = Time.deltaTime;
        if (deltaTime <= 0f) return CanSprint;
        if (_isSprintLocked) return false;

        _regenDelayTimer = regenDelay;
        ConsumeInternal(sprintCostPerSecond * deltaTime);

        return CanSprint;
    }

    /// <summary>
    /// Tương thích với phiên bản trước: cập nhật tiêu hao/hồi phục theo frame.
    /// </summary>
    public void Tick(float deltaTime, bool isSprinting)
    {
        if (deltaTime <= 0f) return;

        if (isSprinting)
        {
            _isSprintHeld = true;
            DrainForSprint(deltaTime);
        }
        else
        {
            if (_isSprintHeld)
            {
                _isSprintHeld = false;
                _regenDelayTimer = regenDelay;
            }
        }
    }

    private void ConsumeInternal(float amount)
    {
        if (amount <= 0f) return;

        float before = _currentStamina;
        _currentStamina = Mathf.Max(0f, _currentStamina - amount);

        if (_currentStamina <= 0f)
        {
            _currentStamina = 0f;
            _isSprintLocked = true;
        }

        if (!Mathf.Approximately(before, _currentStamina))
            RaiseStaminaChanged();
    }

    // ==================== API CÔNG KHAI ====================

    /// <summary>Gán trực tiếp Stamina (dùng cho Save System / Checkpoint).</summary>
    public void SetStamina(float value)
    {
        _currentStamina = Mathf.Clamp(value, 0f, maxStamina);
        _isSprintLocked = _currentStamina <= 0f;
        _regenDelayTimer = 0f;
        RaiseStaminaChanged();
    }

    /// <summary>Hồi thêm Stamina (vật phẩm, trạm nghỉ...).</summary>
    public void RestoreStamina(float amount)
    {
        if (amount <= 0f) return;

        float before = _currentStamina;
        _currentStamina = Mathf.Min(maxStamina, _currentStamina + amount);

        if (_isSprintLocked && _currentStamina >= exhaustedRecoveryThreshold)
            _isSprintLocked = false;

        if (!Mathf.Approximately(before, _currentStamina))
            RaiseStaminaChanged();
    }

    /// <summary>Hồi đầy Stamina ngay lập tức.</summary>
    public void RestoreFull()
    {
        SetStamina(maxStamina);
    }

    /// <summary>Tiêu hao Stamina thủ công.</summary>
    public bool TryConsume(float amount)
    {
        if (amount <= 0f) return true;
        if (_currentStamina < amount) return false;

        ConsumeInternal(amount);
        return true;
    }

    private void RaiseStaminaChanged()
    {
        EventBus.RaiseStaminaChanged(_currentStamina, maxStamina);
    }

    private void OnValidate()
    {
        if (maxStamina < 1f) maxStamina = 1f;
        if (sprintCostPerSecond < 0f) sprintCostPerSecond = 0f;
        if (regenPerSecond < 0f) regenPerSecond = 0f;
        if (regenDelay < 0f) regenDelay = 0f;
        if (exhaustedRecoveryThreshold < 0f) exhaustedRecoveryThreshold = 0f;
        if (exhaustedRecoveryThreshold > maxStamina) exhaustedRecoveryThreshold = maxStamina;
    }
}