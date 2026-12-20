using UnityEngine;

/// <summary>
/// Quản lý thể lực (Stamina) của một thực thể (An, NPC, lính...).
/// - Tiêu hao khi gọi DrainForSprint() mỗi frame đang chạy.
/// - Tự động hồi phục sau một khoảng chờ (regenDelay).
/// - Khi kiệt sức: khóa sprint, phải hồi đủ ngưỡng VÀ thả phím Shift mới chạy tiếp.
/// - Phát EventBus.StaminaChanged mỗi khi giá trị thay đổi.
/// </summary>
public class StaminaSystem : MonoBehaviour
{
    [Header("Giá trị")]
    [Tooltip("Thể lực tối đa.")]
    [Min(1f)][SerializeField] private float maxStamina = 100f;

    [Tooltip("Thể lực hiện tại. Chỉ nên xem trong Inspector khi Play; code khác đọc qua CurrentStamina.")]
    [SerializeField] private float currentStamina = 100f;

    [Header("Tiêu hao khi chạy")]
    [Tooltip("Lượng thể lực tiêu hao mỗi giây khi đang chạy nhanh.")]
    [Min(0f)][SerializeField] private float drainRate = 18f;

    [Header("Hồi phục")]
    [Tooltip("Lượng thể lực hồi mỗi giây khi không chạy.")]
    [Min(0f)][SerializeField] private float regenRate = 15f;

    [Tooltip("Thời gian chờ (giây) sau khi ngừng chạy trước khi bắt đầu hồi phục.")]
    [Min(0f)][SerializeField] private float regenDelay = 1f;

    [Header("Chống kiệt sức liên tục")]
    [Tooltip("Sau khi kiệt sức, phải hồi tới ngưỡng này VÀ thả Shift mới được chạy tiếp.")]
    [Min(0f)][SerializeField] private float minStaminaToStartSprint = 10f;

    private float _regenDelayTimer;
    private bool _sprintLocked;

    public float CurrentStamina => currentStamina;
    public float MaxStamina => maxStamina;
    public bool CanSprint => !_sprintLocked && currentStamina > 0f;
    public bool IsSprintLocked => _sprintLocked;

    private void Awake()
    {
        if (maxStamina < 1f) maxStamina = 100f;
        currentStamina = Mathf.Clamp(currentStamina, 0f, maxStamina);
    }

    private void Start()
    {
        EventBus.RaiseStaminaChanged(currentStamina, maxStamina);
    }

    private void Update()
    {
        if (_regenDelayTimer > 0f)
        {
            _regenDelayTimer -= Time.deltaTime;
            return;
        }

        if (currentStamina >= maxStamina) return;
        if (regenRate <= 0f) return;

        float newValue = Mathf.Min(maxStamina, currentStamina + regenRate * Time.deltaTime);
        ApplyValue(newValue);
    }

    /// <summary>
    /// Gọi mỗi frame khi nhân vật đang chạy nhanh.
    /// </summary>
    public void DrainForSprint(float deltaTime)
    {
        if (drainRate <= 0f || currentStamina <= 0f) return;

        _regenDelayTimer = regenDelay;

        float newValue = Mathf.Max(0f, currentStamina - drainRate * deltaTime);
        ApplyValue(newValue);

        if (currentStamina <= 0f)
            _sprintLocked = true;
    }

    /// <summary>
    /// Gọi mỗi frame từ PlayerController để báo phím Shift có đang được giữ không.
    /// Nếu đang bị khóa sprint và người chơi ĐÃ THẢ Shift (isHeld == false) 
    /// và stamina đã hồi đủ ngưỡng -> mở khóa sprint.
    /// </summary>
    public void NotifySprintHeld(bool isHeld)
    {
        if (!_sprintLocked) return;

        // Chỉ mở khóa khi: (1) stamina đủ ngưỡng, (2) người chơi đã thả Shift
        if (!isHeld && currentStamina >= minStaminaToStartSprint)
            _sprintLocked = false;
    }

    public bool Consume(float amount)
    {
        if (amount <= 0f) return true;

        bool enough = currentStamina >= amount;
        _regenDelayTimer = regenDelay;

        float newValue = Mathf.Max(0f, currentStamina - amount);
        ApplyValue(newValue);

        if (currentStamina <= 0f)
            _sprintLocked = true;

        return enough;
    }

    public void Restore(float amount)
    {
        if (amount <= 0f) return;
        ApplyValue(Mathf.Min(maxStamina, currentStamina + amount));
    }

    public void SetCurrent(float value)
    {
        ApplyValue(Mathf.Clamp(value, 0f, maxStamina));
    }

    private void ApplyValue(float newValue)
    {
        newValue = Mathf.Clamp(newValue, 0f, maxStamina);
        if (Mathf.Approximately(newValue, currentStamina)) return;

        currentStamina = newValue;
        EventBus.RaiseStaminaChanged(currentStamina, maxStamina);
    }

    private void OnValidate()
    {
        if (maxStamina < 1f) maxStamina = 1f;
        if (minStaminaToStartSprint < 0f) minStaminaToStartSprint = 0f;
        if (minStaminaToStartSprint > maxStamina) minStaminaToStartSprint = maxStamina;
        currentStamina = Mathf.Clamp(currentStamina, 0f, maxStamina);
    }
}