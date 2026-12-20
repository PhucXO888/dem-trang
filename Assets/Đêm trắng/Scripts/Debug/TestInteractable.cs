using UnityEngine;

/// <summary>
/// Vật thể mẫu để kiểm tra Interaction System.
/// Gắn lên một Cube để test phím E.
/// Có thể xóa khi đã có NPC / công trình thật.
/// </summary>
public class TestInteractable : MonoBehaviour, IInteractable
{
    [Tooltip("Chuỗi gợi ý hiển thị khi An đứng gần.")]
    [SerializeField] private string prompt = "Nhấn E để tương tác";

    [Tooltip("Tắt để giả lập vật thể đang khóa (CanInteract = false).")]
    [SerializeField] private bool canInteract = true;

    private int _interactCount;

    public bool CanInteract => canInteract;

    public Vector3 InteractionPoint => transform.position;

    public string InteractionPrompt => prompt;

    public void Interact(GameObject interactor)
    {
        _interactCount++;
        Debug.Log($"[ĐÊM TRẮNG] Đã tương tác với {name} lần thứ {_interactCount} bởi {(interactor != null ? interactor.name : "null")}");
    }
}