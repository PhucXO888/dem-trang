using UnityEngine;

/// <summary>
/// In ra Console các sự kiện vòng đời game:
/// - Chuyển pha ngày/đêm
/// - Tạm dừng / tiếp tục (PauseChanged)
/// - Nhân vật An chết (PlayerDied)
/// Gắn lên một GameObject bất kỳ trong Scene.
/// </summary>
public class DebugPhaseLogger : MonoBehaviour
{
    private void OnEnable()
    {
        EventBus.PhaseChanged += HandlePhaseChanged;
        EventBus.PauseChanged += HandlePauseChanged;
        EventBus.PlayerDied += HandlePlayerDied;
    }

    private void OnDisable()
    {
        EventBus.PhaseChanged -= HandlePhaseChanged;
        EventBus.PauseChanged -= HandlePauseChanged;
        EventBus.PlayerDied -= HandlePlayerDied;
    }

    private void HandlePhaseChanged(GamePhase oldPhase, GamePhase newPhase, int day)
    {
        if (oldPhase == newPhase)
            Debug.Log($"[ĐÊM TRẮNG] Ngày {day}: BẮT ĐẦU pha {newPhase}");
        else
            Debug.Log($"[ĐÊM TRẮNG] Ngày {day}: {oldPhase} -> {newPhase}");
    }

    private void HandlePauseChanged(bool paused)
    {
        Debug.Log($"[ĐÊM TRẮNG] PauseChanged: {(paused ? "TẠM DỪNG" : "TIẾP TỤC")} (timeScale hiện tại = {Time.timeScale})");
    }

    private void HandlePlayerDied()
    {
        Debug.Log("[ĐÊM TRẮNG] PlayerDied: An đã chết — game tạm dừng chờ hồi sinh/tải lại.");
    }
}