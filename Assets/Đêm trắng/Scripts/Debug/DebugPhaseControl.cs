using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Công cụ debug giúp chuyển pha khi đang ở màn hình chờ (Morning / Summary).
/// - Nhấn Space hoặc Enter để gọi GameStateMachine.Instance.AdvancePhase().
/// - Hiện nút bấm trên màn hình khi đang ở pha chờ.
/// Có thể xóa khi UI thật đã kết nối.
/// </summary>
public class DebugPhaseControl : MonoBehaviour
{
    private void Update()
    {
        if (GameStateMachine.Instance == null) return;
        if (!GameStateMachine.Instance.IsPausedScreen) return;
        if (GameStateMachine.Instance.IsPlayerDead) return;

        if (Keyboard.current == null) return;

        if (Keyboard.current.spaceKey.wasPressedThisFrame ||
            Keyboard.current.enterKey.wasPressedThisFrame)
        {
            GameStateMachine.Instance.AdvancePhase();
        }
    }

    private void OnGUI()
    {
        if (GameStateMachine.Instance == null) return;
        if (!GameStateMachine.Instance.IsPausedScreen) return;

        string label;
        if (GameStateMachine.Instance.CurrentPhase == GamePhase.Morning)
            label = "Bắt đầu ngày";
        else
            label = "Sang ngày mới";

        if (GameStateMachine.Instance.IsPlayerDead)
            label = "(An đã chết — tải checkpoint hoặc Revive)";

        GUI.enabled = !GameStateMachine.Instance.IsPlayerDead;

        if (GUI.Button(new Rect(Screen.width / 2f - 120f, Screen.height / 2f - 30f, 240f, 60f), label))
        {
            GameStateMachine.Instance.AdvancePhase();
        }

        GUI.enabled = true;
    }
}