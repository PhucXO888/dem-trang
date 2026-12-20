using UnityEngine;

/// <summary>
/// Hợp đồng chung cho mọi đối tượng có thể tương tác bằng phím E:
/// NPC, vật phẩm, công trình, thiết bị nghiên cứu, cửa, rương...
/// Hệ thống PlayerInteraction chỉ làm việc qua interface này.
/// </summary>
public interface IInteractable
{
    /// <summary>
    /// Có thể tương tác ngay lúc này không (ví dụ: cửa đang khóa thì false).
    /// </summary>
    bool CanInteract { get; }

    /// <summary>
    /// Vị trí dùng để tính khoảng cách và đặt prompt UI (thường là tâm vật thể).
    /// </summary>
    Vector3 InteractionPoint { get; }

    /// <summary>
    /// Chuỗi gợi ý hiển thị trên UI (ví dụ: "Nhấn E để mở cửa").
    /// </summary>
    string InteractionPrompt { get; }

    /// <summary>
    /// Thực hiện tương tác. interactor là GameObject gọi tương tác (thường là An).
    /// </summary>
    void Interact(GameObject interactor);
}
