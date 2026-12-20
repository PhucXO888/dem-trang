using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Hiển thị / ẩn dòng gợi ý tương tác ("Nhấn E để...") trên HUD.
/// Lắng nghe EventBus.InteractionPromptChanged từ PlayerInteraction.
/// Gắn lên GameObject chứa Text hiển thị prompt (hoặc lên Canvas và kéo Text vào ô Prompt Text).
/// </summary>
public class InteractionPromptUI : MonoBehaviour
{
    [Tooltip("Đối tượng Text (hoặc Panel chứa Text) sẽ bật/tắt khi có prompt.")]
    [SerializeField] private GameObject promptRoot;

    [Tooltip("Thành phần Text để gán nội dung gợi ý (Legacy UI Text hoặc TextMeshProUGUI).")]
    [SerializeField] private Text promptText;

    private void OnEnable()
    {
        EventBus.InteractionPromptChanged += HandlePromptChanged;
    }

    private void OnDisable()
    {
        EventBus.InteractionPromptChanged -= HandlePromptChanged;
    }

    private void Start()
    {
        if (promptRoot != null)
            promptRoot.SetActive(false);
    }

    private void HandlePromptChanged(bool isActive, string prompt)
    {
        if (promptRoot == null) return;

        promptRoot.SetActive(isActive);

        if (isActive && promptText != null)
            promptText.text = prompt;
    }
}