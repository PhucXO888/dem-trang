using UnityEngine;

/// <summary>
/// In ra Console mỗi khi chuyển pha — dùng để kiểm tra Mốc Tuần 1.
/// Đây cũng là VÍ DỤ mẫu về cách subscribe EventBus cho cả nhóm.
/// Gắn lên một GameObject bất kỳ trong Scene.
/// </summary>
public class DebugPhaseLogger : MonoBehaviour
{
    private void OnEnable()
    {
        EventBus.PhaseChanged += HandlePhaseChanged;
    }

    private void OnDisable()
    {
        EventBus.PhaseChanged -= HandlePhaseChanged;
    }

    private void HandlePhaseChanged(GamePhase oldPhase, GamePhase newPhase, int day)
    {
        if (oldPhase == newPhase)
            Debug.Log($"[ĐÊM TRẮNG] Ngày {day}: BẮT ĐẦU pha {newPhase}");
        else
            Debug.Log($"[ĐÊM TRẮNG] Ngày {day}: {oldPhase} -> {newPhase}");
    }
}
