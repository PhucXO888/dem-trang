using UnityEngine;

/// <summary>
/// Lưu và khôi phục trạng thái nhân vật An (vị trí, hướng xoay, HP, Stamina).
/// Triển khai ISaveable để Save System gọi qua hợp đồng chung.
/// Gắn lên cùng GameObject với An.
/// </summary>
[RequireComponent(typeof(HealthSystem))]
[RequireComponent(typeof(StaminaSystem))]
public class PlayerSaveHandler : MonoBehaviour, ISaveable
{
    [Tooltip("Mã định danh duy nhất của An trong file save.")]
    [SerializeField] private string saveId = "Player_An";

    private HealthSystem _health;
    private StaminaSystem _stamina;
    private CharacterController _controller;

    public string SaveId => saveId;

    private void Awake()
    {
        _health = GetComponent<HealthSystem>();
        _stamina = GetComponent<StaminaSystem>();
        _controller = GetComponent<CharacterController>();
    }

    /// <summary>Chụp trạng thái hiện tại của An thành JSON.</summary>
    public string CaptureState()
    {
        PlayerSaveData data = new PlayerSaveData
        {
            posX = transform.position.x,
            posY = transform.position.y,
            posZ = transform.position.z,

            rotX = transform.rotation.x,
            rotY = transform.rotation.y,
            rotZ = transform.rotation.z,
            rotW = transform.rotation.w,

            currentHealth = _health.CurrentHealth,
            currentStamina = _stamina.CurrentStamina
        };

        return JsonUtility.ToJson(data);
    }

    /// <summary>Khôi phục vị trí, hướng xoay, HP và Stamina từ JSON.</summary>
    public void RestoreState(string stateJson)
    {
        if (string.IsNullOrEmpty(stateJson))
        {
            Debug.LogWarning($"[ĐÊM TRẮNG] PlayerSaveHandler ({saveId}): JSON rỗng, bỏ qua khôi phục.");
            return;
        }

        PlayerSaveData data;
        try
        {
            data = JsonUtility.FromJson<PlayerSaveData>(stateJson);
        }
        catch (System.Exception ex)
        {
            Debug.LogError($"[ĐÊM TRẮNG] PlayerSaveHandler ({saveId}): Lỗi đọc JSON: {ex.Message}");
            return;
        }

        if (data == null) return;

        // Tắt CharacterController trước khi đổi vị trí để tránh bị ghi đè
        if (_controller != null) _controller.enabled = false;

        transform.SetPositionAndRotation(
            new Vector3(data.posX, data.posY, data.posZ),
            new Quaternion(data.rotX, data.rotY, data.rotZ, data.rotW)
        );

        if (_controller != null) _controller.enabled = true;

        // Khôi phục HP (nếu HP lưu <= 0 thì hồi sinh tối thiểu 1 để tránh kẹt trạng thái chết)
        _health.Revive(Mathf.Max(1f, data.currentHealth));

        // Khôi phục Stamina
        _stamina.SetStamina(data.currentStamina);

        Debug.Log($"[ĐÊM TRẮNG] Đã khôi phục trạng thái {saveId}: HP={data.currentHealth:0.#}, Stamina={data.currentStamina:0.#}");
    }
}